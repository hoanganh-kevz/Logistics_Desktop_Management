using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Reports;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmPaymentReport : Form
{
    private readonly IPaymentService? _paymentService;

    public FrmPaymentReport()
    {
        InitializeComponent();
    }

    public FrmPaymentReport(IPaymentService paymentService) : this()
    {
        _paymentService = paymentService;
        dtpFrom.Value = DateTime.Today.AddDays(-30);
        dtpThrough.Value = DateTime.Today;
        Shown += (_, _) => LoadReport();
    }

    private void btnFilter_Click(object? sender, EventArgs e) => LoadReport();

    private void LoadReport()
    {
        if (_paymentService is null)
        {
            return;
        }

        try
        {
            var rows = _paymentService.GetPaidPayments(
                DateOnly.FromDateTime(dtpFrom.Value), DateOnly.FromDateTime(dtpThrough.Value), txtOrderCode.Text);
            dgvPayments.Rows.Clear();
            foreach (var row in rows)
            {
                dgvPayments.Rows.Add(row.OrderCode, row.Amount, row.PaidAtUtc.ToLocalTime(), row.TransactionId ?? string.Empty);
            }

            lblSummary.Text = $"Giao dịch: {rows.Count:N0}     Tổng phí đã thu: {rows.Sum(row => row.Amount):N0} VNĐ";
        }
        catch (Exception exception)
        {
            dgvPayments.Rows.Clear();
            lblSummary.Text = "Chưa tải được báo cáo.";
            MessageBox.Show(this, exception.Message, "Đối soát MoMo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
