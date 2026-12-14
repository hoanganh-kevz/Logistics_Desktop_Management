using LogisticsDesktop.DTO.Reports;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmLogisticsReports
{
    private void ConfigureGrid()
    {
        dgvReport.AutoGenerateColumns = true;
        dgvReport.ReadOnly = true;
        dgvReport.AllowUserToAddRows = false;
        dgvReport.AllowUserToDeleteRows = false;
        dgvReport.MultiSelect = false;
        dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvReport.RowHeadersVisible = false;

        cboReportType.DisplayMember = nameof(ReportOption.Label);
        cboReportType.ValueMember = nameof(ReportOption.Value);
        cboReportType.DataSource = new[]
        {
            new ReportOption(ReportKind.CustomerActivity, "Đơn hàng theo khách hàng"),
            new ReportOption(ReportKind.DriverWorkload, "Khối lượng công việc theo tài xế"),
            new ReportOption(ReportKind.OrderStatus, "Đơn hàng theo trạng thái"),
            new ReportOption(ReportKind.OrderHistory, "Lịch sử thay đổi trạng thái đơn"),
            new ReportOption(ReportKind.UnpaidShipping, "Đơn hàng còn phí vận chuyển chưa thu")
        };
    }

    private void ConfigureReportColumns(ReportKind reportKind)
    {
        lblKeyword.Text = "Từ khóa:";
        txtKeyword.Enabled = true;
        foreach (DataGridViewColumn column in dgvReport.Columns)
        {
            column.Visible = true;
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            column.DefaultCellStyle.Format = string.Empty;
        }

        switch (reportKind)
        {
            case ReportKind.CustomerActivity:
                SetColumn(nameof(CustomerActivityReportRow.CustomerId), "Mã KH", visible: false);
                SetColumn(nameof(CustomerActivityReportRow.CustomerName), "Khách hàng");
                SetColumn(nameof(CustomerActivityReportRow.Phone), "Số điện thoại");
                SetColumn(nameof(CustomerActivityReportRow.TotalOrders), "Tổng đơn", "N0");
                SetColumn(nameof(CustomerActivityReportRow.DeliveredOrders), "Đã giao", "N0");
                SetColumn(nameof(CustomerActivityReportRow.CancelledOrders), "Đã hủy", "N0");
                SetColumn(nameof(CustomerActivityReportRow.TotalShippingFee), "Tổng phí vận chuyển (VNĐ)", "N0");
                SetColumn(nameof(CustomerActivityReportRow.LastOrderDate), "Đơn gần nhất", "dd/MM/yyyy HH:mm");
                lblKeyword.Text = "Khách hàng:";
                lblSummary.Text = $"Số khách hàng: {dgvReport.Rows.Count:N0}";
                break;
            case ReportKind.DriverWorkload:
                SetColumn(nameof(DriverWorkloadReportRow.DriverId), "Mã tài xế", visible: false);
                SetColumn(nameof(DriverWorkloadReportRow.DriverName), "Tài xế");
                SetColumn(nameof(DriverWorkloadReportRow.PhoneNumber), "Số điện thoại");
                SetColumn(nameof(DriverWorkloadReportRow.AssignedOrders), "Đơn được giao", "N0");
                SetColumn(nameof(DriverWorkloadReportRow.InProgressOrders), "Đơn đang xử lý", "N0");
                SetColumn(nameof(DriverWorkloadReportRow.DeliveredOrders), "Đơn đã giao", "N0");
                SetColumn(nameof(DriverWorkloadReportRow.CancelledOrders), "Đơn đã hủy", "N0");
                lblKeyword.Text = "Tài xế:";
                lblSummary.Text = $"Số tài xế: {dgvReport.Rows.Count:N0}";
                break;
            case ReportKind.OrderStatus:
                SetColumn(nameof(OrderStatusReportRow.Status), "Trạng thái", visible: false);
                SetColumn(nameof(OrderStatusReportRow.StatusText), "Trạng thái đơn");
                SetColumn(nameof(OrderStatusReportRow.OrderCount), "Số đơn", "N0");
                SetColumn(nameof(OrderStatusReportRow.TotalShippingFee), "Tổng phí vận chuyển (VNĐ)", "N0");
                lblKeyword.Text = "";
                txtKeyword.Enabled = false;
                lblSummary.Text = $"Số nhóm trạng thái: {dgvReport.Rows.Count:N0}";
                break;
            case ReportKind.OrderHistory:
                SetColumn(nameof(OrderHistoryReportRow.OrderCode), "Mã vận đơn");
                SetColumn(nameof(OrderHistoryReportRow.CustomerName), "Khách hàng");
                SetColumn(nameof(OrderHistoryReportRow.PreviousStatus), "Trạng thái trước", visible: false);
                SetColumn(nameof(OrderHistoryReportRow.PreviousStatusText), "Trạng thái trước");
                SetColumn(nameof(OrderHistoryReportRow.NewStatus), "Trạng thái mới", visible: false);
                SetColumn(nameof(OrderHistoryReportRow.NewStatusText), "Trạng thái mới");
                SetColumn(nameof(OrderHistoryReportRow.ChangedAt), "Thời điểm", "dd/MM/yyyy HH:mm");
                SetColumn(nameof(OrderHistoryReportRow.Note), "Ghi chú");
                lblKeyword.Text = "Đơn/khách:";
                lblSummary.Text = $"Số lần đổi trạng thái: {dgvReport.Rows.Count:N0}";
                break;
            case ReportKind.UnpaidShipping:
                SetColumn(nameof(UnpaidShippingReportRow.OrderId), "Mã đơn nội bộ", visible: false);
                SetColumn(nameof(UnpaidShippingReportRow.OrderCode), "Mã vận đơn");
                SetColumn(nameof(UnpaidShippingReportRow.CustomerName), "Khách hàng");
                SetColumn(nameof(UnpaidShippingReportRow.OrderDate), "Ngày đặt", "dd/MM/yyyy HH:mm");
                SetColumn(nameof(UnpaidShippingReportRow.ShippingFee), "Phí cần thu (VNĐ)", "N0");
                SetColumn(nameof(UnpaidShippingReportRow.PaymentStatus), "Trạng thái thanh toán", visible: false);
                SetColumn(nameof(UnpaidShippingReportRow.PaymentStatusText), "Trạng thái thanh toán");
                lblKeyword.Text = "Đơn/khách:";
                var total = (dgvReport.DataSource as IEnumerable<UnpaidShippingReportRow>)?
                    .Sum(row => row.ShippingFee) ?? 0m;
                lblSummary.Text = $"Số đơn còn phí: {dgvReport.Rows.Count:N0}    Tổng phí cần thu: {total:N0} VNĐ";
                break;
        }
    }

    private void UpdateSummary(ReportKind reportKind)
    {
        if (reportKind != ReportKind.UnpaidShipping)
        {
            lblSummary.Text = reportKind switch
            {
                ReportKind.CustomerActivity => $"Số khách hàng: {dgvReport.Rows.Count:N0}",
                ReportKind.DriverWorkload => $"Số tài xế: {dgvReport.Rows.Count:N0}",
                ReportKind.OrderStatus => $"Số nhóm trạng thái: {dgvReport.Rows.Count:N0}",
                ReportKind.OrderHistory => $"Số lần đổi trạng thái: {dgvReport.Rows.Count:N0}",
                _ => string.Empty
            };
        }
    }

    private void SetColumn(string propertyName, string title, string? format = null, bool visible = true)
    {
        if (!dgvReport.Columns.Contains(propertyName))
        {
            return;
        }

        if (dgvReport.Columns[propertyName] is not DataGridViewColumn column)
        {
            return;
        }

        column.HeaderText = title;
        column.Visible = visible;
        column.DefaultCellStyle.Format = format ?? string.Empty;
        column.MinimumWidth = 80;
    }

}
