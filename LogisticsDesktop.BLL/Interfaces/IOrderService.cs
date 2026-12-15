using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Interfaces;

// Khai báo các thao tác quản lý đơn hàng mà lớp dịch vụ cung cấp.
public interface IOrderService
{
    /// <summary>Trả về lỗi dữ liệu đơn hàng khi chỉnh sửa.</summary>
    IReadOnlyList<string> Validate(Order? order);

    /// <summary>Kiểm tra các điều kiện riêng trước khi tạo đơn hàng mới.</summary>
    IReadOnlyList<string> ValidateForCreate(Order? order);

    /// <summary>Lấy toàn bộ đơn hàng để tra cứu.</summary>
    IReadOnlyList<Order> GetAll();

    /// <summary>Lấy trang đơn hàng theo từ khóa; pageNumber bắt đầu từ 1.</summary>
    IReadOnlyList<Order> GetPage(string? keyword, int pageNumber, int pageSize);

    /// <summary>Đếm bản ghi khớp từ khóa để tính số trang.</summary>
    int GetCount(string? keyword);

    /// <summary>Tìm đơn hàng theo từ khóa.</summary>
    IReadOnlyList<Order> Search(string keyword);

    /// <summary>Lấy các lần thay đổi trạng thái của đơn hàng.</summary>
    IReadOnlyList<OrderStatusHistory> GetStatusHistory(int orderId);

    /// <summary>Tính phí vận chuyển từ thông tin đơn và các kiện.</summary>
    decimal CalculateShippingFee(Order order, IReadOnlyCollection<Package> packages);

    /// <summary>Kiểm tra rồi tạo đơn và trạng thái ban đầu; trả về mã đơn.</summary>
    int Add(Order order);

    /// <summary>Cập nhật đơn và ghi lịch sử nếu trạng thái thay đổi.</summary>
    void Update(Order order, string? statusChangeNote = null);

    /// <summary>Xóa đơn hàng theo mã khi các ràng buộc cho phép.</summary>
    void Delete(int orderId);
}
