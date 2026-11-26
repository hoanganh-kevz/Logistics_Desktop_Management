using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmOrderHistory : Form
{
    public FrmOrderHistory()
    {
        InitializeComponent();
    }

    public FrmOrderHistory(string orderCode, IReadOnlyList<OrderStatusHistory> history)
        : this()
    {
        lblOrderCode.Text = $"Mã vận đơn: {orderCode}";

        var rows = history.Select(item => new HistoryRow(
            item.PreviousStatus.HasValue
                ? ToVietnameseStatus(item.PreviousStatus.Value)
                : "Đơn hàng mới",
            ToVietnameseStatus(item.NewStatus),
            DateTime.SpecifyKind(item.ChangedAt, DateTimeKind.Utc).ToLocalTime(),
            item.Note ?? string.Empty)).ToList();

        dgvHistory.DataSource = rows;
        lblEmpty.Visible = rows.Count == 0;
    }

    private static string ToVietnameseStatus(OrderStatus status) => status switch
    {
        OrderStatus.Pending => "Chờ xử lý",
        OrderStatus.Confirmed => "Đã xác nhận",
        OrderStatus.InTransit => "Đang giao",
        OrderStatus.Delivered => "Đã giao",
        OrderStatus.Cancelled => "Đã hủy",
        _ => status.ToString()
    };

    private sealed record HistoryRow(
        string PreviousStatus,
        string NewStatus,
        DateTime ChangedAt,
        string Note);
}
