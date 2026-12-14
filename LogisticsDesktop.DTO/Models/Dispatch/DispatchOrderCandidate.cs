namespace LogisticsDesktop.DTO.Models;

/// <summary>Đơn có thể được đưa vào một tuyến giao mới.</summary>
public sealed class DispatchOrderCandidate
{
    public int Id { get; set; }

    public string OrderCode { get; set; } = string.Empty;

    public string CustomerName { get; set; } = string.Empty;

    public string RecipientName { get; set; } = string.Empty;

    public string RecipientPhone { get; set; } = string.Empty;

    public string DeliveryAddress { get; set; } = string.Empty;

    public decimal? WeightKg { get; set; }

    public OrderStatus Status { get; set; }

    public int? DriverId { get; set; }

    public string DriverName { get; set; } = string.Empty;

    public string StatusName => Status switch
    {
        OrderStatus.Pending => "Chờ xác nhận",
        OrderStatus.Confirmed => "Đã xác nhận",
        OrderStatus.InTransit => "Đang giao",
        OrderStatus.Delivered => "Đã giao",
        OrderStatus.Cancelled => "Đã hủy",
        _ => Status.ToString()
    };
}
