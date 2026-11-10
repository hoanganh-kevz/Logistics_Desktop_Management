namespace LogisticsDesktop.GUI.Forms;

public partial class FrmMain : Form
{
    public FrmMain()
    {
        InitializeComponent();
    }

    private void btnCustomer_Click(object sender, EventArgs e)
    {
        // Tạo mới và hiển thị form Khách hàng
        FrmCustomer frmCustomer = new FrmCustomer();
        frmCustomer.Show();
    }

    private void btnOrder_Click(object sender, EventArgs e)
    {
        // Tạo mới và hiển thị form Đơn hàng
        FrmOrder frmOrder = new FrmOrder();
        frmOrder.Show();
    }

    private void btnExit_Click(object sender, EventArgs e)
    {
        // Đóng ứng dụng
        Application.Exit();
    }
}
