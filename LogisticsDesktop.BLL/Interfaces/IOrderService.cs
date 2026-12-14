using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Interfaces;

// Khai báo các thao tác quản lý đơn hàng mà lớp dịch vụ cung cấp.
public interface IOrderService
{
    IReadOnlyList<string> Validate(Order? order);

    IReadOnlyList<string> ValidateForCreate(Order? order);

    IReadOnlyList<Order> GetAll();

    IReadOnlyList<Order> GetPage(string? keyword, int pageNumber, int pageSize);

    int GetCount(string? keyword);

    IReadOnlyList<Order> Search(string keyword);

    IReadOnlyList<OrderStatusHistory> GetStatusHistory(int orderId);

    decimal CalculateShippingFee(Order order, IReadOnlyCollection<Package> packages);

    int Add(Order order);

    void Update(Order order, string? statusChangeNote = null);

    void Delete(int orderId);
}
