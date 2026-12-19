using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Services;

public sealed partial class UserAccountService
{
    /// <summary>Đổi mật khẩu sau khi xác nhận mật khẩu hiện tại.</summary>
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
        catch (System.Data.SqlClient.SqlException ex) when (ex.Number is 2601 or 2627)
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
        if (!Enum.IsDefined(typeof(UserRole), role))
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
        var salt = new byte[SaltSize];
        using (var randomNumberGenerator = RandomNumberGenerator.Create())
        {
            randomNumberGenerator.GetBytes(salt);
        }

        return (salt, HashPassword(password, salt, PasswordIterations));
    }

    private static byte[] HashPassword(string password, byte[] salt, int iterations)
    {
        using var passwordDeriver = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
        return passwordDeriver.GetBytes(HashSize);
    }

    private static bool VerifyPassword(string password, byte[] salt, int iterations, byte[] expectedHash)
    {
        if (iterations is < 100_000 or > 1_000_000 || salt.Length != SaltSize || expectedHash.Length != HashSize)
        {
            return false;
        }

        var actualHash = HashPassword(password, salt, iterations);
        return AreEqualInFixedTime(actualHash, expectedHash);
    }

    private static bool AreEqualInFixedTime(byte[] actualHash, byte[] expectedHash)
    {
        var difference = actualHash.Length ^ expectedHash.Length;
        for (var index = 0; index < actualHash.Length; index++)
        {
            difference |= actualHash[index] ^ expectedHash[index];
        }

        return difference == 0;
    }
}
