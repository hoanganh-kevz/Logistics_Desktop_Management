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

    public static IShippingFeeCalculator CreateShippingFeeCalculator() => new ShippingFeeCalculator();
}
