namespace LogisticsDesktop.DTO.Models;

/// <summary>
/// Dữ liệu tài khoản an toàn để chuyển giữa BLL và GUI. Không chứa password/hash.
/// </summary>
public sealed class UserAccount
{
    public int Id { get; set; }

    public string Username { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public UserRole Role { get; set; }

    public int? DriverId { get; set; }

    public bool IsActive { get; set; } = true;

    public bool MustChangePassword { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? LastLoginAt { get; set; }
}

public enum UserRole
{
    Administrator,
    Dispatcher,
    Driver,
    WarehouseStaff
}
