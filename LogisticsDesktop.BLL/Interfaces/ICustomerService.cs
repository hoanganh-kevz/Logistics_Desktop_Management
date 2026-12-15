using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Interfaces;

// Khai báo các thao tác quản lý khách hàng mà lớp dịch vụ cung cấp.
public interface ICustomerService
{
    /// <summary>Trả về lỗi dữ liệu khách hàng để Form hiển thị trước khi lưu.</summary>
    IReadOnlyList<string> Validate(Customer? customer);

    /// <summary>Lấy toàn bộ khách hàng để tra cứu.</summary>
    IReadOnlyList<Customer> GetAll();

    /// <summary>Lấy trang khách hàng theo từ khóa; pageNumber bắt đầu từ 1.</summary>
    IReadOnlyList<Customer> GetPage(string? keyword, int pageNumber, int pageSize);

    /// <summary>Đếm bản ghi khớp từ khóa để tính số trang.</summary>
    int GetCount(string? keyword);

    /// <summary>Tìm khách hàng theo từ khóa.</summary>
    IReadOnlyList<Customer> Search(string keyword);

    /// <summary>Kiểm tra rồi tạo khách hàng mới; trả về mã được cấp.</summary>
    int Add(Customer customer);

    /// <summary>Kiểm tra rồi cập nhật khách hàng.</summary>
    void Update(Customer customer);

    /// <summary>Xóa khách hàng theo mã khi các ràng buộc cho phép.</summary>
    void Delete(int customerId);
}
