using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.BLL.Services;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmMain : Form
{
    private readonly ICustomerService _customerService = null!;
    private readonly IOrderService _orderService = null!;
    private readonly IDriverService _driverService = null!;
    private readonly IInventoryService _inventoryService = null!;
    private readonly IFleetService _fleetService = null!;
    private readonly IDispatchService _dispatchService = null!;
    private readonly IDriverPayrollService _driverPayrollService = null!;
    private readonly IReportService _reportService = null!;
    private readonly IOrderPackageService _orderPackageService = null!;
    private readonly IShippingFeeCalculator _shippingFeeCalculator = null!;
    private readonly UserAccount _currentUser;
    private readonly IUserAccountService? _userAccountService = null;

    public FrmMain()
    {
        InitializeComponent();
        FormClosing += FrmMain_FormClosing;
        _currentUser = new UserAccount
        {
            Id = 1,
            Username = "designer",
            DisplayName = "Quản trị viên",
            Role = UserRole.Administrator
        };
    }

    internal FrmMain(UserAccount currentUser, ApplicationServices services)
        : this()
    {
        _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
        if (services is null) throw new ArgumentNullException(nameof(services));
        _userAccountService = services.UserAccountService;
        _customerService = services.CustomerService;
        _orderService = services.OrderService;
        _driverService = services.DriverService;
        _inventoryService = services.InventoryService;
        _fleetService = services.FleetService;
        _dispatchService = services.DispatchService;
        _driverPayrollService = services.DriverPayrollService;
        _reportService = services.ReportService;
        _orderPackageService = services.OrderPackageService;
        _shippingFeeCalculator = services.ShippingFeeCalculator;

        lblSubtitle.Text = $"Xin chào {_currentUser.DisplayName} · {GetRoleName(_currentUser.Role)}";
        ApplyPermissions();
    }

    /// <summary>Mở màn hình quản lý khách hàng.</summary>
    private void btnCustomer_Click(object? sender, EventArgs e)
    {
        if (!EnsurePermission(AppPermission.ManageCustomers)) return;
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

    /// <summary>Mở màn hình quản lý đơn hàng.</summary>
    private void btnOrder_Click(object? sender, EventArgs e)
    {
        if (!EnsurePermission(AppPermission.ManageOrders)) return;
        try
        {
            using var form = new FrmOrder(
                _customerService,
                _orderService,
                _driverService,
                _orderPackageService,
                _shippingFeeCalculator);
            form.ShowDialog(this);
        }
        catch (Exception ex)
        {
            ShowDatabaseError(ex);
        }
    }

    /// <summary>Mở màn hình quản lý tài xế.</summary>
    private void btnDriver_Click(object? sender, EventArgs e)
    {
        if (!EnsurePermission(AppPermission.ManageDrivers)) return;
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

    /// <summary>Mở màn hình quản lý kho.</summary>
    private void btnInventory_Click(object? sender, EventArgs e)
    {
        if (!EnsurePermission(AppPermission.ManageInventory)) return;
        try
        {
            using var form = new FrmInventory(_inventoryService, _currentUser);
            form.ShowDialog(this);
        }
        catch (Exception ex)
        {
            ShowDatabaseError(ex);
        }
    }

    /// <summary>Mở màn hình quản lý đội xe.</summary>
    private void btnFleet_Click(object? sender, EventArgs e)
    {
        if (!EnsurePermission(AppPermission.ManageFleet)) return;
        try
        {
            using var form = new FrmFleet(_fleetService, _driverService, _currentUser);
            form.ShowDialog(this);
        }
        catch (Exception ex)
        {
            ShowDatabaseError(ex);
        }
    }

}
