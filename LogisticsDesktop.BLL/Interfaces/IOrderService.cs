using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Interfaces;

// Khai báo các thao tác quản lý đơn hàng mà lớp dịch vụ cung cấp.
public interface IOrderService
{
    IReadOnlyList<string> Validate(Order? order);

    IReadOnlyList<Order> GetAll();

    IReadOnlyList<Order> Search(string keyword);

    int Add(Order order);

    void Update(Order order);

    void Delete(int orderId);
}
