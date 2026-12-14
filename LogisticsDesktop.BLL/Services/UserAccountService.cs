using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Services;

public sealed class UserAccountService : IUserAccountService
{
    private const int PasswordIterations = 310_000;
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int FailedAttemptLimit = 5;
    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);
    private static readonly byte[] DummySalt = Convert.FromHexString("26A9236B7CC92EACD80832C685E11E54");

    private readonly IUserAccountRepository _repository;

    public UserAccountService(IUserAccountRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public bool RequiresInitialAdministrator() => _repository.Count() == 0;

    public UserAccount CreateInitialAdministrator(string username, string displayName, string password)
    {
        ValidateIdentity(username, displayName);
        ValidatePassword(password);
        var (salt, hash) = CreatePasswordHash(password);
        var administrator = new UserAccount
        {
            Username = username.Trim(),
            DisplayName = displayName.Trim(),
            Role = UserRole.Administrator,
            IsActive = true,
            MustChangePassword = false
        };

        try
        {
            return _repository.AddInitialAdministrator(administrator, hash, salt, PasswordIterations);
        }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new ValidationException("Tên đăng nhập này đã tồn tại.", ex);
        }
    }

    public AuthenticationResult Authenticate(string username, string password)
    {
        var normalizedUsername = username?.Trim() ?? string.Empty;
        var suppliedPassword = password ?? string.Empty;
        var record = normalizedUsername.Length == 0
            ? null
            : _repository.GetCredentialByUsername(normalizedUsername);

        if (record is null)
        {
            _ = HashPassword(suppliedPassword, DummySalt, PasswordIterations);
            return new AuthenticationResult(AuthenticationStatus.InvalidCredentials);
        }

        var now = DateTime.UtcNow;
        if (record.LockedUntil is DateTime lockedUntil && lockedUntil > now)
        {
            return new AuthenticationResult(AuthenticationStatus.AccountLocked);
        }

        if (!VerifyPassword(suppliedPassword, record.PasswordSalt, record.PasswordIterations, record.PasswordHash))
        {
            var failedCount = record.LockedUntil is not null ? 1 : record.FailedLoginCount + 1;
            DateTime? newLockout = failedCount >= FailedAttemptLimit ? now.Add(LockoutDuration) : null;
            _repository.UpdateLoginState(record.Account.Id, failedCount, newLockout, null);
            return new AuthenticationResult(AuthenticationStatus.InvalidCredentials);
        }

        if (!record.Account.IsActive)
        {
            return new AuthenticationResult(AuthenticationStatus.AccountInactive);
        }

        _repository.UpdateLoginState(record.Account.Id, 0, null, now);
        record.Account.LastLoginAt = now;
        return new AuthenticationResult(AuthenticationStatus.Succeeded, record.Account);
    }

    public IReadOnlyList<UserAccount> GetAccounts(UserAccount requester)
    {
        EnsureAdministrator(requester);
        return _repository.GetAll();
    }

    public UserAccount CreateAccount(
        UserAccount requester,
        string username,
        string displayName,
        string temporaryPassword,
        UserRole role,
        int? driverId = null)
    {
        EnsureAdministrator(requester);
        ValidateIdentity(username, displayName);
        ValidatePassword(temporaryPassword);
        ValidateRoleAndDriver(role, driverId);
        return CreateAccountRecord(username, displayName, temporaryPassword, role, driverId, mustChangePassword: true);
    }

    public void SetAccountActive(UserAccount requester, int targetUserId, bool isActive)
    {
        EnsureAdministrator(requester);
        if (targetUserId <= 0)
        {
            throw new ValidationException("Mã tài khoản không hợp lệ.");
        }

        if (targetUserId == requester.Id && !isActive)
        {
            throw new ValidationException("Bạn không thể tự khóa tài khoản đang sử dụng.");
        }

        var accounts = _repository.GetAll();
        var target = accounts.FirstOrDefault(account => account.Id == targetUserId)
            ?? throw new KeyNotFoundException("Không tìm thấy tài khoản.");

        if (!isActive && target.Role == UserRole.Administrator &&
            accounts.Count(account => account.Role == UserRole.Administrator && account.IsActive) <= 1)
        {
            throw new ValidationException("Hệ thống phải còn ít nhất một quản trị viên đang hoạt động.");
        }

        _repository.SetActive(targetUserId, isActive);
    }

    public void ResetPassword(UserAccount requester, int targetUserId, string temporaryPassword)
    {
        EnsureAdministrator(requester);
        ValidatePassword(temporaryPassword);
        var target = _repository.GetCredentialById(targetUserId)
            ?? throw new KeyNotFoundException("Không tìm thấy tài khoản cần đặt lại mật khẩu.");

        if (target.Account.Id == requester.Id)
        {
            throw new ValidationException("Hãy dùng chức năng đổi mật khẩu cho tài khoản của chính bạn.");
        }

        var (salt, hash) = CreatePasswordHash(temporaryPassword);
        _repository.UpdatePassword(targetUserId, hash, salt, PasswordIterations, mustChangePassword: true);
    }

    public void ChangePassword(int userId, string currentPassword, string newPassword)
    {
        if (userId <= 0)
        {
            throw new ValidationException("Tài khoản không hợp lệ.");
        }

        ValidatePassword(newPassword);
        var record = _repository.GetCredentialById(userId)
            ?? throw new KeyNotFoundException("Không tìm thấy tài khoản.");

        if (!record.Account.IsActive)
        {
            throw new ValidationException("Tài khoản đã bị vô hiệu hóa.");
        }

        if (!VerifyPassword(currentPassword ?? string.Empty, record.PasswordSalt, record.PasswordIterations, record.PasswordHash))
        {
            throw new ValidationException("Mật khẩu hiện tại không chính xác.");
        }

        if (VerifyPassword(newPassword, record.PasswordSalt, record.PasswordIterations, record.PasswordHash))
        {
            throw new ValidationException("Mật khẩu mới phải khác mật khẩu hiện tại.");
        }

        var (salt, hash) = CreatePasswordHash(newPassword);
        _repository.UpdatePassword(userId, hash, salt, PasswordIterations, mustChangePassword: false);
    }

    private UserAccount CreateAccountRecord(
        string username,
        string displayName,
        string password,
        UserRole role,
        int? driverId,
        bool mustChangePassword)
    {
        ValidateRoleAndDriver(role, driverId);
        var (salt, hash) = CreatePasswordHash(password);
        var account = new UserAccount
        {
            Username = username.Trim(),
            DisplayName = displayName.Trim(),
            Role = role,
            DriverId = driverId,
            IsActive = true,
            MustChangePassword = mustChangePassword
        };

        try
        {
            return _repository.Add(account, hash, salt, PasswordIterations);
        }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new ValidationException("Tên đăng nhập hoặc tài xế này đã được gán cho một tài khoản.", ex);
        }
    }

    private void EnsureAdministrator(UserAccount? requester)
    {
        var currentAccount = requester is null
            ? null
            : _repository.GetAll().FirstOrDefault(account => account.Id == requester.Id);

        if (currentAccount is null || !currentAccount.IsActive || currentAccount.Role != UserRole.Administrator)
        {
            throw new UnauthorizedAccessException("Chỉ quản trị viên đang hoạt động mới được thực hiện thao tác này.");
        }
    }

    private static void ValidateIdentity(string username, string displayName)
    {
        var normalizedUsername = username?.Trim() ?? string.Empty;
        if (normalizedUsername.Length is < 4 or > 50 ||
            !Regex.IsMatch(normalizedUsername, "^[\\p{L}\\p{N}._-]+$", RegexOptions.CultureInvariant))
        {
            throw new ValidationException("Tên đăng nhập phải dài 4–50 ký tự và chỉ gồm chữ, số, dấu chấm, gạch dưới hoặc gạch ngang.");
        }

        if (string.IsNullOrWhiteSpace(displayName) || displayName.Trim().Length > 100)
        {
            throw new ValidationException("Tên hiển thị là bắt buộc và tối đa 100 ký tự.");
        }
    }

    private static void ValidatePassword(string password)
    {
        if (password is null || password.Length < 10 || password.Length > 128 ||
            !password.Any(char.IsLetter) || !password.Any(char.IsDigit))
        {
            throw new ValidationException("Mật khẩu cần từ 10 đến 128 ký tự, có ít nhất một chữ cái và một chữ số.");
        }
    }

    private static void ValidateRoleAndDriver(UserRole role, int? driverId)
    {
        if (!Enum.IsDefined(role))
        {
            throw new ValidationException("Vai trò tài khoản không hợp lệ.");
        }

        if (role == UserRole.Driver && driverId is not > 0)
        {
            throw new ValidationException("Tài khoản tài xế phải được liên kết với một tài xế.");
        }

        if (role != UserRole.Driver && driverId is not null)
        {
            throw new ValidationException("Chỉ tài khoản tài xế mới được liên kết với hồ sơ tài xế.");
        }
    }

    private static (byte[] Salt, byte[] Hash) CreatePasswordHash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        return (salt, HashPassword(password, salt, PasswordIterations));
    }

    private static byte[] HashPassword(string password, byte[] salt, int iterations) =>
        Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, HashSize);

    private static bool VerifyPassword(string password, byte[] salt, int iterations, byte[] expectedHash)
    {
        if (iterations is < 100_000 or > 1_000_000 || salt.Length != SaltSize || expectedHash.Length != HashSize)
        {
            return false;
        }

        var actualHash = HashPassword(password, salt, iterations);
        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }
}
