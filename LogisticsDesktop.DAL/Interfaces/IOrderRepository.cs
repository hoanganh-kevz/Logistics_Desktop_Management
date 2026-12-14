using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.DAL.Interfaces;

public interface IOrderRepository
{
    IReadOnlyList<Order> GetAll();

    IReadOnlyList<Order> GetPage(string? keyword, int offset, int pageSize);

    int GetCount(string? keyword);

    Order? GetById(int orderId);

    IReadOnlyList<Order> Search(string keyword);

    IReadOnlyList<OrderStatusHistory> GetStatusHistory(int orderId);

    int Add(Order order);

    void Update(Order order, string? statusChangeNote = null);

    void Delete(int orderId);
}
