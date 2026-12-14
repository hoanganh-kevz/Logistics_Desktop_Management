using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Models;
using LogisticsDesktop.DTO.Reports;
using System.ComponentModel;
using System.Text;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmLogisticsReports : Form
{
    private IReportService? _reportService;
    private IReadOnlyList<ReportPrintRow> _currentPrintRows = Array.Empty<ReportPrintRow>();
    private ReportKind? _currentReportKind;

    public FrmLogisticsReports()
    {
        InitializeComponent();
        ConfigureGrid();
    }

    public FrmLogisticsReports(IReportService reportService)
        : this()
    {
        _reportService = reportService ?? throw new ArgumentNullException(nameof(reportService));
    }

    private bool IsDesignTime => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void FrmLogisticsReports_Load(object? sender, EventArgs e)
    {
        if (IsDesignTime)
        {
            return;
        }

        dtpFrom.Value = DateTime.Today.AddDays(-30);
        dtpThrough.Value = DateTime.Today;
        if (_reportService is null)
        {
            btnLoad.Enabled = false;
            btnExport.Enabled = false;
            lblSummary.Text = "Không có dịch vụ báo cáo.";
            return;
        }

        LoadReport();
    }

    private void btnLoad_Click(object? sender, EventArgs e) => LoadReport();

    private void btnViewRdlc_Click(object? sender, EventArgs e)
    {
        if (_currentReportKind is not ReportKind reportKind
            || cboReportType.SelectedItem is not ReportOption option
            || option.Value != reportKind
            || _currentPrintRows.Count == 0)
        {
            return;
        }

        using var form = new FrmRdlcReportViewer(
            _currentPrintRows,
            option.Label,
            GetReportHeaders(reportKind),
            dtpFrom.Value.Date,
            dtpThrough.Value.Date);
        form.ShowDialog(this);
    }

    private void txtKeyword_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
        {
            return;
        }

        e.SuppressKeyPress = true;
        LoadReport();
    }

    private void btnExport_Click(object? sender, EventArgs e)
    {
        if (dgvReport.Columns.Count == 0 || dgvReport.Rows.Count == 0)
        {
            return;
        }

        using var dialog = new SaveFileDialog
        {
            AddExtension = true,
            DefaultExt = "csv",
            FileName = $"BaoCaoLogistics-{DateTime.Now:yyyyMMdd-HHmm}.csv",
            Filter = "Tệp CSV (*.csv)|*.csv",
            Title = "Xuất báo cáo"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            var csv = new StringBuilder();
            var visibleColumns = dgvReport.Columns
                .Cast<DataGridViewColumn>()
                .Where(column => column.Visible)
                .OrderBy(column => column.DisplayIndex)
                .ToList();

            csv.AppendLine(string.Join(",", visibleColumns.Select(column => EscapeCsv(column.HeaderText))));
            foreach (DataGridViewRow row in dgvReport.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                csv.AppendLine(string.Join(",", visibleColumns.Select(column =>
                    EscapeCsv(row.Cells[column.Index].FormattedValue?.ToString() ?? string.Empty))));
            }

            File.WriteAllText(dialog.FileName, csv.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            MessageBox.Show(this, "Đã xuất báo cáo thành công.", "Xuất báo cáo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, $"Không thể xuất báo cáo.\n\nChi tiết: {exception.Message}",
                "Lỗi xuất báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadReport()
    {
        if (_reportService is null || cboReportType.SelectedItem is not ReportOption option)
        {
            return;
        }

        if (dtpFrom.Value.Date > dtpThrough.Value.Date)
        {
            MessageBox.Show(this, "Ngày bắt đầu không được lớn hơn ngày kết thúc.",
                "Bộ lọc không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            dtpFrom.Focus();
            return;
        }

        _currentReportKind = null;
        _currentPrintRows = Array.Empty<ReportPrintRow>();
        btnViewRdlc.Enabled = false;

        try
        {
            dgvReport.DataSource = option.Value switch
            {
                ReportKind.CustomerActivity => _reportService.GetCustomerActivity(
                    dtpFrom.Value.Date, dtpThrough.Value.Date, txtKeyword.Text),
                ReportKind.DriverWorkload => _reportService.GetDriverWorkload(
                    dtpFrom.Value.Date, dtpThrough.Value.Date, txtKeyword.Text),
                ReportKind.OrderStatus => _reportService.GetOrderStatusSummary(
                    dtpFrom.Value.Date, dtpThrough.Value.Date),
                ReportKind.OrderHistory => _reportService.GetOrderStatusHistory(
                    dtpFrom.Value.Date, dtpThrough.Value.Date, txtKeyword.Text),
                ReportKind.UnpaidShipping => _reportService.GetUnpaidShippingFees(
                    dtpFrom.Value.Date, dtpThrough.Value.Date, txtKeyword.Text),
                _ => throw new InvalidOperationException("Loại báo cáo không hợp lệ.")
            };

            _currentReportKind = option.Value;
            _currentPrintRows = CreatePrintRows(option.Value, dgvReport.DataSource);
            ConfigureReportColumns(option.Value);
            UpdateSummary(option.Value);
            btnExport.Enabled = dgvReport.Rows.Count > 0;
            btnViewRdlc.Enabled = _currentPrintRows.Count > 0;
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, $"Không thể tải báo cáo.\n\nChi tiết: {exception.Message}",
                "Lỗi tải báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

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

    private static string EscapeCsv(string value) => $"\"{value.Replace("\"", "\"\"", StringComparison.Ordinal)}\"";

    private enum ReportKind
    {
        CustomerActivity,
        DriverWorkload,
        OrderStatus,
        OrderHistory,
        UnpaidShipping
    }

    private sealed record ReportOption(ReportKind Value, string Label);
}
