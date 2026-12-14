using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.DTO.Reports;

public sealed class OrderHistoryReportRow
{
    public string OrderCode { get; set; } = string.Empty;

    public string CustomerName { get; set; } = string.Empty;

    public OrderStatus? PreviousStatus { get; set; }

    public string PreviousStatusText => PreviousStatus.HasValue
        ? GetStatusText(PreviousStatus.Value)
        : "Mới tạo";

    public OrderStatus NewStatus { get; set; }

    public string NewStatusText => GetStatusText(NewStatus);

    public DateTime ChangedAt { get; set; }

    public string? Note { get; set; }

    private static string GetStatusText(OrderStatus status) => status switch
    {
        OrderStatus.Pending => "Chờ xử lý",
        OrderStatus.Confirmed => "Đã xác nhận",
        OrderStatus.InTransit => "Đang giao",
        OrderStatus.Delivered => "Đã giao",
        OrderStatus.Cancelled => "Đã hủy",
        _ => status.ToString()
    };
}
