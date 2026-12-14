namespace LogisticsDesktop.DTO.Reports;

public sealed class CustomerActivityReportRow
{
    public int CustomerId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public int TotalOrders { get; set; }

    public int DeliveredOrders { get; set; }

    public int CancelledOrders { get; set; }

    public decimal TotalShippingFee { get; set; }

    public DateTime? LastOrderDate { get; set; }
}
