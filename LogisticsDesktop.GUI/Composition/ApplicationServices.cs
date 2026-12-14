using LogisticsDesktop.BLL.Interfaces;

namespace LogisticsDesktop.GUI.Composition;

/// <summary>
/// Holds the application's BLL services created once at startup and shared with Forms.
/// </summary>
internal sealed record ApplicationServices(
    ICustomerService CustomerService,
    IOrderService OrderService,
    IPaymentService PaymentService,
    IDriverService DriverService,
    IInventoryService InventoryService,
    IFleetService FleetService,
    IDispatchService DispatchService,
    IDriverPayrollService DriverPayrollService,
    IReportService ReportService,
    IUserAccountService UserAccountService,
    IOrderPackageService OrderPackageService,
    IShippingFeeCalculator ShippingFeeCalculator);
