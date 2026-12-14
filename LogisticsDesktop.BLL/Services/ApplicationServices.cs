using LogisticsDesktop.BLL.Interfaces;

namespace LogisticsDesktop.BLL.Services;

public sealed record ApplicationServices(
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
