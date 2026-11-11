using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.BLL.Services;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmMain : Form
{
    private readonly ICustomerService _customerService;
    private readonly IOrderService _orderService;

    public FrmMain()
        : this(ServiceFactory.CreateServices())
    {
    }

    private FrmMain((ICustomerService CustomerService, IOrderService OrderService) services)
        : this(services.CustomerService, services.OrderService)
    {
    }

    public FrmMain(ICustomerService customerService, IOrderService orderService)
    {
        InitializeComponent();
        _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
        _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
    }

    private void btnCustomer_Click(object? sender, EventArgs e)
    {
        using var form = new FrmCustomer(_customerService);
        form.ShowDialog(this);
    }

    private void btnOrder_Click(object? sender, EventArgs e)
    {
        using var form = new FrmOrder(_customerService, _orderService);
        form.ShowDialog(this);
    }

    private void btnExit_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
