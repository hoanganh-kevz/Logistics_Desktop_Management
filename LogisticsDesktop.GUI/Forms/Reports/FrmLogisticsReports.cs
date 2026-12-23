using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.GUI.Helpers;
using LogisticsDesktop.BLL.Services;
using LogisticsDesktop.DTO.Models;
using LogisticsDesktop.DTO.Reports;
using System.ComponentModel;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmLogisticsReports : Form
{
    private IReportService? _reportService;
    private IReadOnlyList<ReportPrintRow> _currentPrintRows = Array.Empty<ReportPrintRow>();
    private ReportKind? _currentReportKind;

    public FrmLogisticsReports()
    {
        InitializeComponent();
        TextBoxCueBanner.Set(txtKeyword, "Nhập từ khóa tìm kiếm");
        ConfigureGrid();
    }

    public FrmLogisticsReports(IReportService reportService)
        : this()
    {
        _reportService = reportService ?? throw new ArgumentNullException(nameof(reportService));
    }

    private bool IsDesignTime => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    /// <summary>Nạp dữ liệu ban đầu cho màn hình báo cáo hoạt động.</summary>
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

    /// <summary>Tải dữ liệu báo cáo theo khoảng ngày đã chọn.</summary>
    private void btnLoad_Click(object? sender, EventArgs e) => LoadReport();

    /// <summary>Mở dữ liệu đã tải trong trình xem và in RDLC.</summary>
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
            GetReportResourceName(reportKind),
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

    /// <summary>Xuất dữ liệu báo cáo ra CSV.</summary>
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
            var visibleColumns = dgvReport.Columns
                .Cast<DataGridViewColumn>()
                .Where(column => column.Visible)
                .OrderBy(column => column.DisplayIndex)
                .ToList();

            var headers = visibleColumns.Select(column => column.HeaderText).ToArray();
            var rows = dgvReport.Rows.Cast<DataGridViewRow>()
                .Where(row => !row.IsNewRow)
                .Select(row => (IReadOnlyList<string>)visibleColumns
                    .Select(column => row.Cells[column.Index].FormattedValue?.ToString() ?? string.Empty)
                    .ToArray())
                .ToArray();
            ReportCsvExporter.Save(dialog.FileName, headers, rows);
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

    private enum ReportKind
    {
        CustomerActivity,
        DriverWorkload,
        OrderStatus,
        OrderHistory,
    }

    private sealed record ReportOption(ReportKind Value, string Label);
}
