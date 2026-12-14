namespace LogisticsDesktop.DTO.Models;

public enum OrderStatus
{
    Pending,
    Confirmed,
    InTransit,
    Delivered,
    Cancelled
}

public class Order
{
    public int Id { get; set; }

    public string OrderCode { get; set; } = string.Empty;

    public int CustomerId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public int? DriverId { get; set; }

    public string DriverName { get; set; } = string.Empty;

    public DateTime OrderDate { get; set; }

    public string PickupAddress { get; set; } = string.Empty;

    public string DeliveryAddress { get; set; } = string.Empty;

    public string RecipientName { get; set; } = string.Empty;

    public string RecipientPhone { get; set; } = string.Empty;

    public decimal? WeightKg { get; set; }

    public decimal ShippingFee { get; set; }

    public ShippingServiceType ServiceType { get; set; } = ShippingServiceType.Standard;

    public List<Package> Packages { get; set; } = [];

    public List<OrderDetail> Details { get; set; } = [];

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    /// <summary>Trạng thái thanh toán phí vận chuyển gần nhất của đơn hàng.</summary>
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;
}
