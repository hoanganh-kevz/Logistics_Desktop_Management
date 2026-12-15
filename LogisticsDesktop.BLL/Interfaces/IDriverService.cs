using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Interfaces;

// Khai báo các thao tác quản lý tài xế mà lớp dịch vụ cung cấp.
public interface IDriverService
{
    /// <summary>Kiểm tra dữ liệu đầu vào và trả về danh sách lỗi để giao diện hiển thị.</summary>
    IReadOnlyList<string> Validate(Driver? driver);

    /// <summary>Lấy toàn bộ tài xế để tra cứu.</summary>
    IReadOnlyList<Driver> GetAll();

    /// <summary>Tìm tài xế theo từ khóa.</summary>
    IReadOnlyList<Driver> Search(string keyword);

    /// <summary>Kiểm tra rồi tạo tài xế mới; trả về mã được cấp.</summary>
    int Add(Driver driver);

    /// <summary>Kiểm tra rồi cập nhật tài xế.</summary>
    void Update(Driver driver);

    /// <summary>Xóa tài xế theo mã khi các ràng buộc cho phép.</summary>
    void Delete(int driverId);
}
