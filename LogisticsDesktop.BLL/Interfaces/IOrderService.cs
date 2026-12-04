using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Interfaces;

// Khai báo các thao tác quản lý đơn hàng mà lớp dịch vụ cung cấp.
public interface IOrderService
{
    IReadOnlyList<string> Validate(Order? order);

    IReadOnlyList<Order> GetAll();

    IReadOnlyList<Order> Search(string keyword);

    IReadOnlyList<OrderStatusHistory> GetStatusHistory(int orderId);

    int Add(Order order);

    void Update(Order order, string? statusChangeNote = null);

    void Delete(int orderId);

    IReadOnlyList<UnpaidShippingReportRow> GetUnpaidShippingReport(
    DateTime fromDate,
    DateTime throughDate,
    string? orderCode = null);
}
