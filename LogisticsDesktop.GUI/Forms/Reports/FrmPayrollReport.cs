using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Reports;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmPayrollReport : Form
{
    private readonly IDriverPayrollService? _payrollService;
    private IReadOnlyList<DriverPayrollRow> _currentRows = Array.Empty<DriverPayrollRow>();

    public FrmPayrollReport()
    {
        InitializeComponent();
    }

    public FrmPayrollReport(IDriverPayrollService payrollService) : this()
    {
        _payrollService = payrollService ?? throw new ArgumentNullException(nameof(payrollService));
        dtpMonth.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        Shown += (_, _) => LoadReport();
    }

    /// <summary>Tải bảng lương của tháng đang chọn.</summary>
    private void btnLoad_Click(object? sender, EventArgs e) => LoadReport();

    /// <summary>Mở bảng lương tháng hiện tại trong mẫu RDLC riêng.</summary>
    private void btnViewRdlc_Click(object? sender, EventArgs e)
    {
        if (_currentRows.Count == 0)
        {
            return;
        }

        var firstDay = new DateTime(dtpMonth.Value.Year, dtpMonth.Value.Month, 1);
        var lastDay = firstDay.AddMonths(1).AddDays(-1);
        using var viewer = new FrmRdlcReportViewer(
            CreatePrintRows(), "Bảng lương tài xế", "DriverPayrollReport.rdlc",
            GetPayrollHeaders(), firstDay, lastDay);
        viewer.ShowDialog(this);
    }

    private void LoadReport()
    {
        if (_payrollService is null)
        {
            return;
        }

        try
        {
            var rows = _payrollService.GetPayroll(dtpMonth.Value);
            _currentRows = rows;
            dgvPayroll.Rows.Clear();

            foreach (DriverPayrollRow row in rows)
            {
                dgvPayroll.Rows.Add(
                    row.DriverId,
                    row.FullName,
                    row.LicenseNumber,
                    row.CompletedDeliveryCount,
                    row.BaseSalary,
                    row.FuelAllowance,
                    row.DeliveryBonus,
                    row.TotalSalary);
            }

            lblSummary.Text =
                $"Tài xế: {rows.Count:N0}     Tổng lương kỳ này: {rows.Sum(row => row.TotalSalary):N0} VNĐ";
            btnViewRdlc.Enabled = rows.Count > 0;
        }
        catch (Exception exception)
        {
            dgvPayroll.Rows.Clear();
            _currentRows = Array.Empty<DriverPayrollRow>();
            btnViewRdlc.Enabled = false;
            lblSummary.Text = "Chưa tải được bảng lương.";
            MessageBox.Show(this, exception.Message, "Bảng lương tài xế", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    /// <summary>Trả về tên cột dùng trong báo cáo lương.</summary>
    private static string[] GetPayrollHeaders() =>
    ["Mã tài xế", "Họ và tên", "Số bằng lái", "Đơn giao thành công",
     "Lương cơ bản (VNĐ)", "Phụ cấp nhiên liệu (VNĐ)", "Thưởng giao hàng (VNĐ)", "Tổng lương (VNĐ)"];

    /// <summary>Định dạng dữ liệu lương theo cấu trúc cột RDLC.</summary>
    private IReadOnlyList<ReportPrintRow> CreatePrintRows() => _currentRows
        .Select(row => new ReportPrintRow(
            row.DriverId.ToString(), row.FullName, row.LicenseNumber,
            row.CompletedDeliveryCount.ToString("N0"), row.BaseSalary.ToString("N0"),
            row.FuelAllowance.ToString("N0"), row.DeliveryBonus.ToString("N0"),
            row.TotalSalary.ToString("N0")))
        .ToArray();
}
