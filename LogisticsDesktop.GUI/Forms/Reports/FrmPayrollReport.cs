using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Reports;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmPayrollReport : Form
{
    private readonly IDriverPayrollService? _payrollService;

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

    private void LoadReport()
    {
        if (_payrollService is null)
        {
            return;
        }

        try
        {
            var rows = _payrollService.GetPayroll(dtpMonth.Value);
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
        }
        catch (Exception exception)
        {
            dgvPayroll.Rows.Clear();
            lblSummary.Text = "Chưa tải được bảng lương.";
            MessageBox.Show(this, exception.Message, "Bảng lương tài xế", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
