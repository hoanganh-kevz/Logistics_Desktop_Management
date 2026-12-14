namespace LogisticsDesktop.DTO.Models;

/// <summary>Tuyến giao hàng được lập cho một tài xế và xe đã phân công.</summary>
public sealed class DeliveryRoute
{
    public int Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public int AssignmentId { get; set; }

    public int DriverId { get; set; }

    public string DriverName { get; set; } = string.Empty;

    public int VehicleId { get; set; }

    public string VehicleCode { get; set; } = string.Empty;

    public string LicensePlate { get; set; } = string.Empty;

    public DateTime RouteDate { get; set; }

    public DateTime PlannedStart { get; set; }

    public DateTime? ActualStart { get; set; }

    public DateTime? CompletedAt { get; set; }

    public DateTime? CancelledAt { get; set; }

    public DeliveryRouteStatus Status { get; set; }

    public string CreatedBy { get; set; } = string.Empty;

    public string StartedBy { get; set; } = string.Empty;

    public string CompletedBy { get; set; } = string.Empty;

    public string CancelledBy { get; set; } = string.Empty;

    public string CancellationNote { get; set; } = string.Empty;

    public string Notes { get; set; } = string.Empty;

    public int StopCount { get; set; }

    public int DeliveredCount { get; set; }

    public string StatusName => Status switch
    {
        DeliveryRouteStatus.Planned => "Đã lên kế hoạch",
        DeliveryRouteStatus.InProgress => "Đang thực hiện",
        DeliveryRouteStatus.Completed => "Hoàn tất",
        DeliveryRouteStatus.Cancelled => "Đã hủy",
        _ => Status.ToString()
    };
}

public enum DeliveryRouteStatus
{
    Planned,
    InProgress,
    Completed,
    Cancelled
}
