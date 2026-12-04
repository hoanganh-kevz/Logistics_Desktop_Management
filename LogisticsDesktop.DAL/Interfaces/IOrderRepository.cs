using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.DAL.Interfaces;

public interface IOrderRepository
{
    IReadOnlyList<Order> GetAll();

    Order? GetById(int orderId);

    IReadOnlyList<Order> Search(string keyword);

    IReadOnlyList<OrderStatusHistory> GetStatusHistory(int orderId);
    IReadOnlyList<UnpaidShippingReportRow> GetUnpaidShippingReport(
    DateTime fromDate,
    DateTime throughDate,
    string? orderCode = null);

    int Add(Order order);

    void Update(Order order, string? statusChangeNote = null);

    void Delete(int orderId);
}
