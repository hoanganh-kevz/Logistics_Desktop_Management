namespace LogisticsDesktop.DTO.Models;

/// <summary>Phương tiện thuộc đội xe logistics.</summary>
public sealed class Vehicle
{
    public int Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string LicensePlate { get; set; } = string.Empty;

    public VehicleType Type { get; set; } = VehicleType.Van;

    public string MakeModel { get; set; } = string.Empty;

    public decimal CapacityKg { get; set; }

    public decimal OdometerKm { get; set; }

    public VehicleStatus Status { get; set; } = VehicleStatus.Available;

    public string Notes { get; set; } = string.Empty;

    public string CurrentDriverName { get; set; } = string.Empty;

    public string TypeName => Type switch
    {
        VehicleType.Motorcycle => "Xe máy",
        VehicleType.Van => "Xe van",
        VehicleType.Truck => "Xe tải",
        VehicleType.ContainerTruck => "Xe đầu kéo / container",
        VehicleType.Other => "Khác",
        _ => Type.ToString()
    };

    public string StatusName => !string.IsNullOrWhiteSpace(CurrentDriverName)
        ? "Đang có tài xế"
        : Status switch
        {
            VehicleStatus.Available => "Sẵn sàng",
            VehicleStatus.Maintenance => "Đang bảo trì",
            VehicleStatus.Inactive => "Ngừng hoạt động",
            _ => Status.ToString()
        };
}

public enum VehicleType
{
    Motorcycle,
    Van,
    Truck,
    ContainerTruck,
    Other
}

public enum VehicleStatus
{
    Available,
    Maintenance,
    Inactive
}
