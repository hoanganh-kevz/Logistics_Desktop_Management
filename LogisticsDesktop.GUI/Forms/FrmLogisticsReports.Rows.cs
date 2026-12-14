using LogisticsDesktop.DTO.Reports;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmLogisticsReports
{
    private static IReadOnlyList<ReportPrintRow> CreatePrintRows(ReportKind reportKind, object? dataSource)
    {
        return reportKind switch
        {
            ReportKind.CustomerActivity when dataSource is IEnumerable<CustomerActivityReportRow> rows =>
                rows.Select(row => new ReportPrintRow(
                    row.CustomerName,
                    row.Phone,
                    row.TotalOrders.ToString("N0"),
                    row.DeliveredOrders.ToString("N0"),
                    row.CancelledOrders.ToString("N0"),
                    row.TotalShippingFee.ToString("N0"),
                    row.LastOrderDate?.ToString("dd/MM/yyyy HH:mm") ?? string.Empty)).ToList(),
            ReportKind.DriverWorkload when dataSource is IEnumerable<DriverWorkloadReportRow> rows =>
                rows.Select(row => new ReportPrintRow(
                    row.DriverName,
                    row.PhoneNumber,
                    row.AssignedOrders.ToString("N0"),
                    row.InProgressOrders.ToString("N0"),
                    row.DeliveredOrders.ToString("N0"),
                    row.CancelledOrders.ToString("N0"),
                    string.Empty)).ToList(),
            ReportKind.OrderStatus when dataSource is IEnumerable<OrderStatusReportRow> rows =>
                rows.Select(row => new ReportPrintRow(
                    row.StatusText,
                    row.OrderCount.ToString("N0"),
                    row.TotalShippingFee.ToString("N0"),
                    string.Empty,
                    string.Empty,
                    string.Empty,
                    string.Empty)).ToList(),
            ReportKind.OrderHistory when dataSource is IEnumerable<OrderHistoryReportRow> rows =>
                rows.Select(row => new ReportPrintRow(
                    row.OrderCode,
                    row.CustomerName,
                    row.PreviousStatusText,
                    row.NewStatusText,
                    row.ChangedAt.ToString("dd/MM/yyyy HH:mm"),
                    row.Note ?? string.Empty,
                    string.Empty)).ToList(),
            ReportKind.UnpaidShipping when dataSource is IEnumerable<UnpaidShippingReportRow> rows =>
                rows.Select(row => new ReportPrintRow(
                    row.OrderCode,
                    row.CustomerName,
                    row.OrderDate.ToString("dd/MM/yyyy HH:mm"),
                    row.ShippingFee.ToString("N0"),
                    row.PaymentStatusText,
                    string.Empty,
                    string.Empty)).ToList(),
            _ => Array.Empty<ReportPrintRow>()
        };
    }

    private static IReadOnlyList<string> GetReportHeaders(ReportKind reportKind) => reportKind switch
    {
        ReportKind.CustomerActivity => new[]
        {
            "Khách hàng", "Số điện thoại", "Tổng đơn", "Đã giao", "Đã hủy",
            "Tổng phí vận chuyển (VNĐ)", "Đơn gần nhất"
        },
        ReportKind.DriverWorkload => new[]
        {
            "Tài xế", "Số điện thoại", "Đơn được giao", "Đơn đang xử lý", "Đơn đã giao", "Đơn đã hủy", ""
        },
        ReportKind.OrderStatus => new[]
        {
            "Trạng thái đơn", "Số đơn", "Tổng phí vận chuyển (VNĐ)", "", "", "", ""
        },
        ReportKind.OrderHistory => new[]
        {
            "Mã vận đơn", "Khách hàng", "Trạng thái trước", "Trạng thái mới", "Thời điểm", "Ghi chú", ""
        },
        ReportKind.UnpaidShipping => new[]
        {
            "Mã vận đơn", "Khách hàng", "Ngày đặt", "Phí cần thu (VNĐ)", "Trạng thái thanh toán", "", ""
        },
        _ => Array.Empty<string>()
    };

}
