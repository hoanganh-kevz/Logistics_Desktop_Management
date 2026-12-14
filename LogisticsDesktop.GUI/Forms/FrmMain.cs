using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.BLL.Services;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmMain : Form
{
    private readonly ICustomerService _customerService;
    private readonly IOrderService _orderService;
    private readonly IPaymentService _paymentService;
    private readonly IDriverService _driverService;
    private readonly IInventoryService _inventoryService;
    private readonly IFleetService _fleetService;
    private readonly IDispatchService _dispatchService;
    private readonly IDriverPayrollService _driverPayrollService;
    private readonly IReportService _reportService;
    private readonly UserAccount _currentUser;
    private readonly IUserAccountService? _userAccountService;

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
        : this(customerService, orderService, paymentService, driverService, ServiceFactory.CreateReportService())
    {
    }

    public FrmMain(
        ICustomerService customerService,
        IOrderService orderService,
        IPaymentService paymentService,
        IDriverService driverService,
        IReportService reportService)
        : this(
            new UserAccount
            {
                Id = 1,
                Username = "designer",
                DisplayName = "Quản trị viên",
                Role = UserRole.Administrator
            },
            null,
            customerService,
            orderService,
            paymentService,
            driverService,
            reportService)
    {
    }

    public FrmMain(
        UserAccount currentUser,
        IUserAccountService? userAccountService,
        ICustomerService customerService,
        IOrderService orderService,
        IPaymentService paymentService,
        IDriverService driverService,
        IReportService reportService)
    {
        InitializeComponent();
        _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
        _userAccountService = userAccountService;
        _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
        _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
        _paymentService = paymentService ?? throw new ArgumentNullException(nameof(paymentService));
        _driverService = driverService ?? throw new ArgumentNullException(nameof(driverService));
        _inventoryService = ServiceFactory.CreateInventoryService();
        _fleetService = ServiceFactory.CreateFleetService();
        _dispatchService = ServiceFactory.CreateDispatchService();
        _driverPayrollService = ServiceFactory.CreateDriverPayrollService();
        _reportService = reportService ?? throw new ArgumentNullException(nameof(reportService));

        lblSubtitle.Text = $"Xin chào {_currentUser.DisplayName} · {GetRoleName(_currentUser.Role)}";
        ApplyPermissions();
    }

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

    private void btnOrder_Click(object? sender, EventArgs e)
    {
        if (!EnsurePermission(AppPermission.ManageOrders)) return;
        try
        {
            using var form = new FrmOrder(_customerService, _orderService, _paymentService, _driverService);
            form.ShowDialog(this);
        }
        catch (Exception ex)
        {
            ShowDatabaseError(ex);
        }
    }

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

    private void btnDispatch_Click(object? sender, EventArgs e)
    {
        if (!AuthorizationService.CanAccess(_currentUser, AppPermission.ManageDispatch) &&
            !EnsurePermission(AppPermission.UpdateRouteProgress)) return;
        try
        {
            using var form = new FrmDispatch(_dispatchService, _fleetService, _currentUser);
            form.ShowDialog(this);
        }
        catch (Exception ex)
        {
            ShowDatabaseError(ex);
        }
    }

    private void btnPaymentReport_Click(object? sender, EventArgs e)
    {
        if (!EnsurePermission(AppPermission.ReconcilePayments)) return;
        using var form = new FrmPaymentReport(_paymentService);
        form.ShowDialog(this);
    }

    private void btnPayrollReport_Click(object? sender, EventArgs e)
    {
        if (_currentUser.Role != UserRole.Administrator)
        {
            MessageBox.Show(this, "Chỉ quản trị viên được xem thông tin lương.", "Không đủ quyền",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var form = new FrmPayrollReport(_driverPayrollService);
        form.ShowDialog(this);
    }

    private void btnReports_Click(object? sender, EventArgs e)
    {
        if (!EnsurePermission(AppPermission.ViewReports)) return;
        using var form = new FrmLogisticsReports(_reportService);
        form.ShowDialog(this);
    }

    private void btnAccounts_Click(object? sender, EventArgs e)
    {
        if (!EnsurePermission(AppPermission.ManageAccounts) || _userAccountService is null) return;

        try
        {
            using var form = new FrmUserManagement(_userAccountService, _driverService, _currentUser);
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

    private bool EnsurePermission(AppPermission permission)
    {
        if (AuthorizationService.CanAccess(_currentUser, permission))
        {
            return true;
        }

        MessageBox.Show(
            "Tài khoản của bạn chưa được cấp quyền sử dụng chức năng này.",
            "Không đủ quyền",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
        return false;
    }

    private void ApplyPermissions()
    {
        btnCustomer.Visible = AuthorizationService.CanAccess(_currentUser, AppPermission.ManageCustomers);
        btnOrder.Visible = AuthorizationService.CanAccess(_currentUser, AppPermission.ManageOrders);
        btnDriver.Visible = AuthorizationService.CanAccess(_currentUser, AppPermission.ManageDrivers);
        btnInventory.Visible = AuthorizationService.CanAccess(_currentUser, AppPermission.ManageInventory);
        btnFleet.Visible = AuthorizationService.CanAccess(_currentUser, AppPermission.ManageFleet);
        btnDispatch.Visible = AuthorizationService.CanAccess(_currentUser, AppPermission.ManageDispatch) ||
                              AuthorizationService.CanAccess(_currentUser, AppPermission.UpdateRouteProgress);
        btnDispatch.Text = _currentUser.Role == UserRole.Driver ? "Lộ trình của tôi" : "Điều phối & theo dõi";
        btnReports.Visible = AuthorizationService.CanAccess(_currentUser, AppPermission.ViewReports);
        btnPaymentReport.Visible = AuthorizationService.CanAccess(_currentUser, AppPermission.ReconcilePayments);
        btnPayrollReport.Visible = _currentUser.Role == UserRole.Administrator;
        btnAccounts.Visible = AuthorizationService.CanAccess(_currentUser, AppPermission.ManageAccounts);

        if (_currentUser.Role == UserRole.Driver)
        {
            lblDescription.Text = "Chức năng dành cho tài xế sẽ được mở khi hoàn thành phân hệ điều phối và giao nhận.";
        }
    }

    private static string GetRoleName(UserRole role) => role switch
    {
        UserRole.Administrator => "Quản trị viên",
        UserRole.Dispatcher => "Điều phối viên",
        UserRole.Driver => "Tài xế",
        UserRole.WarehouseStaff => "Nhân viên kho",
        _ => role.ToString()
    };
}
