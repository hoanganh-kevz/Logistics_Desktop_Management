using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.DAL.Interfaces;

public interface IOrderRepository
{
    IReadOnlyList<Order> GetAll();

    IReadOnlyList<Order> Search(string keyword);

    int Add(Order order);

    void Update(Order order);

    void Delete(int orderId);
}
