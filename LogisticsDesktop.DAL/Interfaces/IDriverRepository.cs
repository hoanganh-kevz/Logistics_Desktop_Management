using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.DAL.Interfaces;

public interface IDriverRepository
{
    /// <summary>Lấy toàn bộ tài xế để tra cứu.</summary>
    IReadOnlyList<Driver> GetAll();

    /// <summary>Tìm tài xế theo từ khóa.</summary>
    IReadOnlyList<Driver> Search(string keyword);

    /// <summary>Lưu tài xế mới; trả về mã được cấp.</summary>
    int Add(Driver driver);

    /// <summary>Cập nhật tài xế.</summary>
    void Update(Driver driver);

    /// <summary>Xóa tài xế theo mã khi các ràng buộc cho phép.</summary>
    void Delete(int driverId);
}
