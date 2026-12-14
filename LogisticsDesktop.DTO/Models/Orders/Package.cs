namespace LogisticsDesktop.DTO.Models;

/// <summary>Một kiện hàng thuộc đơn vận chuyển; kích thước tính bằng centimet.</summary>
public sealed class Package
{
    private const decimal VolumetricDivisor = 5_000m;

    public int Id { get; set; }

    public int OrderId { get; set; }

    public string Description { get; set; } = string.Empty;

    public decimal ActualWeightKg { get; set; }

    public decimal LengthCm { get; set; }

    public decimal WidthCm { get; set; }

    public decimal HeightCm { get; set; }

    public bool IsFragile { get; set; }

    public decimal DeclaredValue { get; set; }

    public string ItemCategory { get; set; } = "Hàng hóa";

    public string HandlingInstructions { get; set; } = string.Empty;

    public PackageStatus Status { get; set; } = PackageStatus.Created;

    public DateTime CreatedAt { get; set; }

    public decimal VolumeWeightKg => LengthCm * WidthCm * HeightCm / VolumetricDivisor;

    public decimal ChargeableWeightKg => Math.Max(ActualWeightKg, VolumeWeightKg);

    public decimal PhysicalVolumeM3 => LengthCm * WidthCm * HeightCm / 1_000_000m;

    public string Dimensions => $"{LengthCm:0.###} × {WidthCm:0.###} × {HeightCm:0.###} cm";

    public string StatusName => Status switch
    {
        PackageStatus.Created => "Mới tạo",
        PackageStatus.WaitingPickup => "Chờ lấy hàng",
        PackageStatus.PickedUp => "Đã lấy hàng",
        PackageStatus.InWarehouse => "Đang ở kho",
        PackageStatus.Sorting => "Đang phân loại",
        PackageStatus.OutForDelivery => "Đang giao đến khách",
        PackageStatus.InTransit => "Đang vận chuyển",
        PackageStatus.Delivered => "Đã giao",
        PackageStatus.DeliveryFailed => "Giao thất bại",
        PackageStatus.Returning => "Đang hoàn hàng",
        PackageStatus.Returned => "Đã hoàn hàng",
        PackageStatus.Lost => "Thất lạc",
        PackageStatus.Damaged => "Hư hỏng",
        _ => Status.ToString()
    };
}

public enum PackageStatus
{
    Created,
    WaitingPickup,
    PickedUp,
    InWarehouse,
    Sorting,
    OutForDelivery,
    InTransit,
    Delivered,
    DeliveryFailed,
    Returning,
    Returned,
    Lost,
    Damaged
}
