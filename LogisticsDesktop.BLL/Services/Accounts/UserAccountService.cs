using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Services;

public sealed partial class UserAccountService : IUserAccountService
{
    private const int PasswordIterations = 310_000;
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int FailedAttemptLimit = 5;
    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);
    private static readonly byte[] DummySalt =
    {
        0x26, 0xA9, 0x23, 0x6B, 0x7C, 0xC9, 0x2E, 0xAC,
        0xD8, 0x08, 0x32, 0xC6, 0x85, 0xE1, 0x1E, 0x54
    };

    private readonly IUserAccountRepository _repository;

    public UserAccountService(IUserAccountRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>Kiểm tra hệ thống chưa có tài khoản để mở bước thiết lập đầu tiên.</summary>
    public bool RequiresInitialAdministrator() => _repository.Count() == 0;

    /// <summary>Tạo tài khoản quản trị viên đầu tiên khi bảng tài khoản còn trống.</summary>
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
        catch (System.Data.SqlClient.SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new ValidationException("Tên đăng nhập này đã tồn tại.", ex);
        }
    }

    /// <summary>Xác thực tài khoản và cập nhật trạng thái đăng nhập.</summary>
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

    /// <summary>Lấy danh sách tài khoản cho người có quyền quản trị.</summary>
    public IReadOnlyList<UserAccount> GetAccounts(UserAccount requester)
    {
        EnsureAdministrator(requester);
        return _repository.GetAll();
    }

    /// <summary>Tạo tài khoản với vai trò và mật khẩu tạm.</summary>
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

    /// <summary>Kích hoạt hoặc vô hiệu hóa tài khoản.</summary>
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

    /// <summary>Đặt lại mật khẩu tạm cho tài khoản.</summary>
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

}
