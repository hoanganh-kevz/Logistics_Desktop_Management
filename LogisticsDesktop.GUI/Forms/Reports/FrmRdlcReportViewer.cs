using LogisticsDesktop.DTO.Reports;
using Microsoft.Reporting.WinForms;
using System.ComponentModel;
using System.Data;
using System.Reflection;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmRdlcReportViewer : Form
{
    private readonly IReadOnlyList<ReportPrintRow>? _rows;
    private readonly string? _reportTitle;
    private readonly string? _reportResourceName;
    private readonly IReadOnlyList<string>? _headers;
    private readonly DateTime _fromDate;
    private readonly DateTime _throughDate;
    private ReportViewer? _reportViewer;
    private DataSet? _reportDataSet;

    public FrmRdlcReportViewer()
    {
        InitializeComponent();
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            dgvDesignerPreview.Rows.Add("Mẫu dữ liệu", "Đơn hàng", "Khách hàng", "Đã giao", "14/12/2026", "12.000", "Ghi chú");
        }
    }

    public FrmRdlcReportViewer(
        IReadOnlyList<ReportPrintRow> rows,
        string reportTitle,
        string reportResourceName,
        IReadOnlyList<string> headers,
        DateTime fromDate,
        DateTime throughDate)
        : this()
    {
        _rows = rows ?? throw new ArgumentNullException(nameof(rows));
        _reportTitle = reportTitle ?? throw new ArgumentNullException(nameof(reportTitle));
        _reportResourceName = reportResourceName ?? throw new ArgumentNullException(nameof(reportResourceName));
        _headers = headers ?? throw new ArgumentNullException(nameof(headers));
        _fromDate = fromDate.Date;
        _throughDate = throughDate.Date;
    }

    private bool IsDesignTime => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    /// <summary>Tạo ReportViewer và nạp mẫu RDLC cùng dữ liệu.</summary>
    private void FrmRdlcReportViewer_Load(object? sender, EventArgs e)
    {
        if (IsDesignTime)
        {
            return;
        }

        if (_rows is null || _headers is null || _reportTitle is null || _reportResourceName is null)
        {
            return;
        }

        try
        {
            var reportViewer = new ReportViewer
            {
                Dock = DockStyle.Fill,
                Name = "reportViewer",
                ShowExportButton = true,
                ShowPrintButton = true,
                ShowRefreshButton = true
            };
            pnlReport.Controls.Add(reportViewer);
            _reportViewer = reportViewer;

            using var reportStream = Assembly.GetExecutingAssembly()
                .GetManifestResourceStream($"LogisticsDesktop.GUI.Reports.{_reportResourceName}")
                ?? throw new InvalidOperationException("Không tìm thấy tài nguyên RDLC trong ứng dụng.");

            var localReport = reportViewer.LocalReport;
            localReport.LoadReportDefinition(reportStream);
            localReport.DataSources.Clear();
            _reportDataSet = CreateReportDataSet(_rows);
            localReport.DataSources.Add(new ReportDataSource(
                "ReportRows", _reportDataSet.Tables["ReportRows"]));
            localReport.SetParameters(CreateReportParameters());
            reportViewer.RefreshReport();
            pnlDesignerPreview.Visible = false;
        }
        catch (Exception exception)
        {
            pnlDesignerPreview.Visible = true;
            MessageBox.Show(this, $"Không thể tạo báo cáo RDLC.\n\nChi tiết: {exception.Message}",
                "Lỗi báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static DataSet CreateReportDataSet(IReadOnlyList<ReportPrintRow> rows)
    {
        var dataSet = new DataSet("LogisticsReportDataSet");
        var table = new DataTable("ReportRows");
        for (var index = 1; index <= 8; index++)
        {
            table.Columns.Add($"Column{index}", typeof(string));
        }

        foreach (var reportRow in rows)
        {
            table.Rows.Add(
                reportRow.Column1,
                reportRow.Column2,
                reportRow.Column3,
                reportRow.Column4,
                reportRow.Column5,
                reportRow.Column6,
                reportRow.Column7,
                reportRow.Column8);
        }

        dataSet.Tables.Add(table);
        return dataSet;
    }

    /// <summary>Tạo các tham số tiêu đề, thời gian và cột cho mẫu RDLC.</summary>
    private ReportParameter[] CreateReportParameters()
    {
        var parameters = new List<ReportParameter>
        {
            new("Title", _reportTitle!),
            new("Period", $"Từ {_fromDate:dd/MM/yyyy} đến {_throughDate:dd/MM/yyyy}")
        };
        parameters.AddRange(_headers!.Select((header, index) =>
            new ReportParameter($"Header{index + 1}", header)));
        return parameters.ToArray();
    }
}
