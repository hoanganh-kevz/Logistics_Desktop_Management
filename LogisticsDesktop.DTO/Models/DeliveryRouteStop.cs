namespace LogisticsDesktop.DTO.Models;

/// <summary>Một điểm giao hàng trong tuyến, có thứ tự và kết quả riêng.</summary>
public sealed class DeliveryRouteStop
{
    public int Id { get; set; }

    public int RouteId { get; set; }

    public int OrderId { get; set; }

    public string OrderCode { get; set; } = string.Empty;

    public string CustomerName { get; set; } = string.Empty;

    public string RecipientName { get; set; } = string.Empty;

    public string RecipientPhone { get; set; } = string.Empty;

    public string DeliveryAddress { get; set; } = string.Empty;

    public int SequenceNumber { get; set; }

    public DeliveryStopStatus Status { get; set; }

    public DateTime? StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public string StartedBy { get; set; } = string.Empty;

    public string CompletedBy { get; set; } = string.Empty;

    public string Note { get; set; } = string.Empty;

    public string StatusName => Status switch
    {
        DeliveryStopStatus.Pending => "Chờ giao",
        DeliveryStopStatus.InProgress => "Đang giao",
        DeliveryStopStatus.Delivered => "Đã giao",
        DeliveryStopStatus.Failed => "Giao thất bại",
        DeliveryStopStatus.Cancelled => "Đã hủy tuyến",
        _ => Status.ToString()
    };
}

public enum DeliveryStopStatus
{
    Pending,
    InProgress,
    Delivered,
    Failed,
    Cancelled
}
