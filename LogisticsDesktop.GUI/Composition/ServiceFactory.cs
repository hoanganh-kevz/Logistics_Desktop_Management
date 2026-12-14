using LogisticsDesktop.BLL.Services;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Repositories;

namespace LogisticsDesktop.GUI.Composition;

/// <summary>
/// Composition root: wires concrete ADO.NET repositories to BLL services at application startup.
/// Forms receive service interfaces and do not construct DAL or BLL implementations.
/// </summary>
internal static class ServiceFactory
{
    public static ApplicationServices CreateApplicationServices()
    {
        var connectionFactory = new DbConnectionFactory();
        var customerRepository = new CustomerRepository(connectionFactory);
        var orderRepository = new OrderRepository(connectionFactory);
        var paymentRepository = new PaymentRepository(connectionFactory);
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
            OrderService: new OrderService(orderRepository, paymentRepository),
            PaymentService: new PaymentService(orderRepository, paymentRepository),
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
