using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Repositories;

namespace LogisticsDesktop.BLL.Services;

public static class ServiceFactory
{
    public static (ICustomerService CustomerService, IOrderService OrderService) CreateServices()
    {
        var connectionFactory = new DbConnectionFactory();

        var customerRepository = new CustomerRepository(connectionFactory);
        var orderRepository = new OrderRepository(connectionFactory);

        return (
            new CustomerService(customerRepository),
            new OrderService(orderRepository)
        );
    }
}
