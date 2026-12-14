using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.DTO.Reports;

public sealed class OrderStatusReportRow
{
    public OrderStatus Status { get; set; }

    public string StatusText => Status switch
    {
        OrderStatus.Pending => "Chờ xử lý",
        OrderStatus.Confirmed => "Đã xác nhận",
        OrderStatus.InTransit => "Đang giao",
        OrderStatus.Delivered => "Đã giao",
        OrderStatus.Cancelled => "Đã hủy",
        _ => Status.ToString()
    };

    public int OrderCount { get; set; }

    public decimal TotalShippingFee { get; set; }
}
