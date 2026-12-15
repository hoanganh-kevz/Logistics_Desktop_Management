using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Repositories;

namespace LogisticsDesktop.BLL.Services;

public static class ServiceFactory
{
    /// <summary>Ghép repository và service để GUI dùng chung các nghiệp vụ của ứng dụng.</summary>
    public static ApplicationServices CreateApplicationServices()
    {
        var connectionFactory = new DbConnectionFactory();
        var customerRepository = new CustomerRepository(connectionFactory);
        var orderRepository = new OrderRepository(connectionFactory);
        var driverRepository = new DriverRepository(connectionFactory);
        var inventoryRepository = new InventoryRepository(connectionFactory);
        var fleetRepository = new FleetRepository(connectionFactory);
        var dispatchRepository = new DispatchRepository(connectionFactory);
        var payrollRepository = new DriverPayrollRepository(connectionFactory);
        var reportRepository = new ReportRepository(connectionFactory);
        var userAccountRepository = new UserAccountRepository(connectionFactory);
        var orderPackageRepository = new OrderPackageRepository(connectionFactory);

        return new ApplicationServices(
            CustomerService: new CustomerService(customerRepository),
            OrderService: new OrderService(orderRepository),
            DriverService: new DriverService(driverRepository),
            InventoryService: new InventoryService(inventoryRepository),
            FleetService: new FleetService(fleetRepository),
            DispatchService: new DispatchService(dispatchRepository),
            DriverPayrollService: new DriverPayrollService(payrollRepository),
            ReportService: new ReportService(reportRepository),
            UserAccountService: new UserAccountService(userAccountRepository),
            OrderPackageService: new OrderPackageService(orderPackageRepository, orderRepository),
            ShippingFeeCalculator: new ShippingFeeCalculator());
    }
}
