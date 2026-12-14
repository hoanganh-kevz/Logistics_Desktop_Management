using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.DAL.Models;

/// <summary>
/// Bản ghi nội bộ DAL chứa thông tin xác thực; tuyệt đối không chuyển lên GUI.
/// </summary>
public sealed class UserCredentialRecord
{
    public UserAccount Account { get; init; } = new();

    public byte[] PasswordHash { get; init; } = [];

    public byte[] PasswordSalt { get; init; } = [];

    public int PasswordIterations { get; init; }

    public int FailedLoginCount { get; init; }

    public DateTime? LockedUntil { get; init; }
}
