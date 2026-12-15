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
        IReadOnlyList<string> headers,
        DateTime fromDate,
        DateTime throughDate)
        : this()
    {
        _rows = rows ?? throw new ArgumentNullException(nameof(rows));
        _reportTitle = reportTitle ?? throw new ArgumentNullException(nameof(reportTitle));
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

        if (_rows is null || _headers is null || _reportTitle is null)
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
                .GetManifestResourceStream("LogisticsDesktop.GUI.Reports.LogisticsOperations.rdlc")
                ?? throw new InvalidOperationException("Không tìm thấy tài nguyên RDLC trong ứng dụng.");

            var localReport = reportViewer.LocalReport;
            localReport.LoadReportDefinition(reportStream);
            localReport.DataSources.Clear();
            _reportDataSet = CreateReportDataSet(_rows);
            localReport.DataSources.Add(new ReportDataSource(
                "ReportRows", _reportDataSet.Tables["ReportRows"]));
            localReport.SetParameters(new[]
            {
                new ReportParameter("Title", _reportTitle),
                new ReportParameter("Period", $"Từ {_fromDate:dd/MM/yyyy} đến {_throughDate:dd/MM/yyyy}"),
                new ReportParameter("Header1", GetHeader(0)),
                new ReportParameter("Header2", GetHeader(1)),
                new ReportParameter("Header3", GetHeader(2)),
                new ReportParameter("Header4", GetHeader(3)),
                new ReportParameter("Header5", GetHeader(4)),
                new ReportParameter("Header6", GetHeader(5)),
                new ReportParameter("Header7", GetHeader(6))
            });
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
        for (var index = 1; index <= 7; index++)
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
                reportRow.Column7);
        }

        dataSet.Tables.Add(table);
        return dataSet;
    }

    private string GetHeader(int index) =>
        _headers is not null && index < _headers.Count ? _headers[index] : string.Empty;
}
