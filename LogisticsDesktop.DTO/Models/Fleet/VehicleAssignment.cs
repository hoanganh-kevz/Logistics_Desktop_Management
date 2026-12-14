namespace LogisticsDesktop.DTO.Models;

/// <summary>Lịch sử phân công tài xế sử dụng một phương tiện.</summary>
public sealed class VehicleAssignment
{
    public int Id { get; set; }

    public int VehicleId { get; set; }

    public string VehicleCode { get; set; } = string.Empty;

    public string LicensePlate { get; set; } = string.Empty;

    public int DriverId { get; set; }

    public string DriverName { get; set; } = string.Empty;

    public decimal CapacityKg { get; set; }

    public VehicleStatus VehicleStatus { get; set; } = VehicleStatus.Available;

    public bool IsDriverActive { get; set; }

    public DateTime AssignedAt { get; set; }

    public string AssignedBy { get; set; } = string.Empty;

    public string AssignmentNote { get; set; } = string.Empty;

    public DateTime? ReleasedAt { get; set; }

    public string ReleasedBy { get; set; } = string.Empty;

    public string ReleaseNote { get; set; } = string.Empty;

    public string DisplayName => $"{VehicleCode} · {LicensePlate} · {DriverName} · tải {CapacityKg:N0} kg";

    public bool IsActive => ReleasedAt is null;

    public bool CanDispatch => IsActive && IsDriverActive && VehicleStatus == VehicleStatus.Available;

    public string AssignmentStatus => IsActive ? "Đang hiệu lực" : "Đã thu hồi";
}
