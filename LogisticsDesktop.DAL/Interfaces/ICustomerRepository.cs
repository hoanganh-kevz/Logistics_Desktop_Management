using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.DAL.Interfaces;

public interface ICustomerRepository
{
    /// <summary>Lấy toàn bộ khách hàng để tra cứu.</summary>
    IReadOnlyList<Customer> GetAll();

    /// <summary>Truy vấn trang khách hàng theo từ khóa; offset là số dòng bỏ qua.</summary>
    IReadOnlyList<Customer> GetPage(string? keyword, int offset, int pageSize);

    /// <summary>Đếm bản ghi khớp từ khóa để tính số trang.</summary>
    int GetCount(string? keyword);

    /// <summary>Tìm khách hàng theo từ khóa.</summary>
    IReadOnlyList<Customer> Search(string keyword);

    /// <summary>Lưu khách hàng mới; trả về mã được cấp.</summary>
    int Add(Customer customer);

    /// <summary>Cập nhật khách hàng.</summary>
    void Update(Customer customer);

    /// <summary>Xóa khách hàng theo mã khi các ràng buộc cho phép.</summary>
    void Delete(int customerId);
}
