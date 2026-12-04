using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.BLL.Services;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmMain : Form
{
    private readonly ICustomerService _customerService;
    private readonly IOrderService _orderService;
    private readonly IPaymentService _paymentService;
    private readonly IDriverService _driverService;

    public FrmMain()
        : this(ServiceFactory.CreateServices(), ServiceFactory.CreateDriverService())
    {
    }

    private FrmMain(
        (ICustomerService CustomerService, IOrderService OrderService, IPaymentService PaymentService) services,
        IDriverService driverService)
        : this(services.CustomerService, services.OrderService, services.PaymentService, driverService)
    {
    }

    public FrmMain(ICustomerService customerService, IOrderService orderService, IDriverService driverService)
        : this(customerService, orderService, ServiceFactory.CreateServices().PaymentService, driverService)
    {
    }

    public FrmMain(ICustomerService customerService, IOrderService orderService, IPaymentService paymentService, IDriverService driverService)
    {
        InitializeComponent();
        _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
        _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
        _paymentService = paymentService ?? throw new ArgumentNullException(nameof(paymentService));
        _driverService = driverService ?? throw new ArgumentNullException(nameof(driverService));
    }

    private void btnCustomer_Click(object? sender, EventArgs e)
    {
        try
        {
            using var form = new FrmCustomer(_customerService);
            form.ShowDialog(this);
        }
        catch (Exception ex)
        {
            ShowDatabaseError(ex);
        }
    }

    private void btnOrder_Click(object? sender, EventArgs e)
    {
        try
        {
            using var form = new FrmOrder(_customerService, _orderService, _paymentService);
            form.ShowDialog(this);
        }
        catch (Exception ex)
        {
            ShowDatabaseError(ex);
        }
    }

    private void btnDriver_Click(object? sender, EventArgs e)
    {
        try
        {
            using var form = new FrmDriver(_driverService);
            form.ShowDialog(this);
        }
        catch (Exception ex)
        {
            ShowDatabaseError(ex);
        }
    }

    private void btnPaymentReport_Click(object? sender, EventArgs e)
    {
        using var form = new FrmPaymentReport(_paymentService);
        form.ShowDialog(this);
    }

    private void btnUnpaidShippingReport_Click(object? sender, EventArgs e)
    {
        try
        {
            using var form = new FrmUnpaidShippingReport(_orderService);
            form.ShowDialog(this);
        }
        catch (Exception ex)
        {
            ShowDatabaseError(ex);
        }
    }

    private void btnExit_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void ShowDatabaseError(Exception ex)
    {
        MessageBox.Show(
            $"Không thể kết nối cơ sở dữ liệu hoặc tải dữ liệu. Vui lòng kiểm tra lại kết nối SQL Server.\n\nChi tiết: {ex.Message}",
            "Lỗi kết nối cơ sở dữ liệu",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
