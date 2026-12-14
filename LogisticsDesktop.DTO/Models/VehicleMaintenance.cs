namespace LogisticsDesktop.DTO.Models;

/// <summary>Một lần bảo dưỡng hoặc sửa chữa phương tiện.</summary>
public sealed class VehicleMaintenance
{
    public int Id { get; set; }

    public int VehicleId { get; set; }

    public string VehicleCode { get; set; } = string.Empty;

    public string LicensePlate { get; set; } = string.Empty;

    public VehicleMaintenanceType Type { get; set; }

    public string Description { get; set; } = string.Empty;

    public DateTime ServiceDate { get; set; } = DateTime.Today;

    public decimal OdometerKm { get; set; }

    public decimal Cost { get; set; }

    public DateTime? NextServiceDate { get; set; }

    public VehicleMaintenanceStatus Status { get; set; } = VehicleMaintenanceStatus.Scheduled;

    public string RecordedBy { get; set; } = string.Empty;

    public DateTime? CompletedAt { get; set; }

    public string Note { get; set; } = string.Empty;

    public string TypeName => Type switch
    {
        VehicleMaintenanceType.Periodic => "Bảo dưỡng định kỳ",
        VehicleMaintenanceType.Repair => "Sửa chữa",
        VehicleMaintenanceType.Inspection => "Kiểm định",
        VehicleMaintenanceType.Tires => "Lốp xe",
        VehicleMaintenanceType.Other => "Khác",
        _ => Type.ToString()
    };

    public string StatusName => Status == VehicleMaintenanceStatus.Scheduled ? "Đang lên lịch" : "Đã hoàn tất";
}

public enum VehicleMaintenanceType
{
    Periodic,
    Repair,
    Inspection,
    Tires,
    Other
}

public enum VehicleMaintenanceStatus
{
    Scheduled,
    Completed
}
