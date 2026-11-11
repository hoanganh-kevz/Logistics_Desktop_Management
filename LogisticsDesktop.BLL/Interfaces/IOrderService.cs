using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Interfaces;

public interface IOrderService
{
    IReadOnlyList<string> Validate(Order? order);

    IReadOnlyList<Order> GetAll();

    IReadOnlyList<Order> Search(string keyword);

    int Add(Order order);

    void Update(Order order);

    void Delete(int orderId);
}
