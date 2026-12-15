using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.DAL.Interfaces;

public interface IOrderRepository
{
    /// <summary>Lấy toàn bộ đơn hàng để tra cứu.</summary>
    IReadOnlyList<Order> GetAll();

    /// <summary>Truy vấn trang đơn hàng theo từ khóa; offset là số dòng bỏ qua.</summary>
    IReadOnlyList<Order> GetPage(string? keyword, int offset, int pageSize);

    /// <summary>Đếm bản ghi khớp từ khóa để tính số trang.</summary>
    int GetCount(string? keyword);

    /// <summary>Lấy một đơn theo mã; trả về null nếu không tìm thấy.</summary>
    Order? GetById(int orderId);

    /// <summary>Tìm đơn hàng theo từ khóa.</summary>
    IReadOnlyList<Order> Search(string keyword);

    /// <summary>Lấy các lần thay đổi trạng thái của đơn hàng.</summary>
    IReadOnlyList<OrderStatusHistory> GetStatusHistory(int orderId);

    /// <summary>Lưu đơn hàng mới; trả về mã được cấp.</summary>
    int Add(Order order);

    /// <summary>Cập nhật đơn và lưu lịch sử trạng thái trong cùng giao dịch.</summary>
    void Update(Order order, string? statusChangeNote = null);

    /// <summary>Xóa đơn hàng theo mã khi các ràng buộc cho phép.</summary>
    void Delete(int orderId);
}
