using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Repositories;

namespace LogisticsDesktop.BLL.Services;

public static class ServiceFactory
{
    public static (ICustomerService CustomerService, IOrderService OrderService, IPaymentService PaymentService) CreateServices()
    {
        var connectionFactory = new DbConnectionFactory();
        var customerRepository = new CustomerRepository(connectionFactory);
        var orderRepository = new OrderRepository(connectionFactory);
        var paymentRepository = new PaymentRepository(connectionFactory);

        return (
            new CustomerService(customerRepository),
            new OrderService(orderRepository, paymentRepository),
            new PaymentService(orderRepository, paymentRepository));
    }

    public static IDriverService CreateDriverService()
    {
        var connectionFactory = new DbConnectionFactory();
        var driverRepository = new DriverRepository(connectionFactory);
        return new DriverService(driverRepository);
    }

    public static IDriverPayrollService CreateDriverPayrollService()
    {
        var connectionFactory = new DbConnectionFactory();
        var payrollRepository = new DriverPayrollRepository(connectionFactory);
        return new DriverPayrollService(payrollRepository);
    }

    public static IReportService CreateReportService()
    {
        var connectionFactory = new DbConnectionFactory();
        var reportRepository = new ReportRepository(connectionFactory);
        return new ReportService(reportRepository);
    }

    public static IUserAccountService CreateUserAccountService()
    {
        var connectionFactory = new DbConnectionFactory();
        var userAccountRepository = new UserAccountRepository(connectionFactory);
        return new UserAccountService(userAccountRepository);
    }

    public static IOrderPackageService CreateOrderPackageService()
    {
        var connectionFactory = new DbConnectionFactory();
        var orderRepository = new OrderRepository(connectionFactory);
        var packageRepository = new OrderPackageRepository(connectionFactory);
        return new OrderPackageService(packageRepository, orderRepository);
    }

    public static IInventoryService CreateInventoryService()
    {
        var connectionFactory = new DbConnectionFactory();
        var inventoryRepository = new InventoryRepository(connectionFactory);
        return new InventoryService(inventoryRepository);
    }

    public static IFleetService CreateFleetService()
    {
        var connectionFactory = new DbConnectionFactory();
        var fleetRepository = new FleetRepository(connectionFactory);
        return new FleetService(fleetRepository);
    }

    public static IDispatchService CreateDispatchService()
    {
        var connectionFactory = new DbConnectionFactory();
        var dispatchRepository = new DispatchRepository(connectionFactory);
        return new DispatchService(dispatchRepository);
    }

    public static IShippingFeeCalculator CreateShippingFeeCalculator() => new ShippingFeeCalculator();
}
