using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.DAL.Interfaces;

public interface IOrderPackageRepository
{
    /// <summary>Kiểm tra đơn còn nằm trên tuyến chưa hoàn tất hay không.</summary>
    bool HasOpenRoute(int orderId);

    /// <summary>Lấy các kiện thuộc một đơn hàng.</summary>
    IReadOnlyList<Package> GetPackages(int orderId);

    /// <summary>Lấy các dòng hàng hóa thuộc một đơn hàng.</summary>
    IReadOnlyList<OrderDetail> GetDetails(int orderId);

    /// <summary>Thêm kiện vào đơn và trả về mã kiện.</summary>
    int AddPackage(Package package);

    /// <summary>Cập nhật thông tin kiện.</summary>
    void UpdatePackage(Package package);

    /// <summary>Xóa kiện khỏi đơn nếu các ràng buộc cho phép.</summary>
    void DeletePackage(int orderId, int packageId);

    /// <summary>Thêm dòng hàng hóa vào đơn và trả về mã mới.</summary>
    int AddDetail(OrderDetail detail);

    /// <summary>Cập nhật dòng hàng hóa của đơn.</summary>
    void UpdateDetail(OrderDetail detail);

    /// <summary>Xóa dòng hàng hóa khỏi đơn.</summary>
    void DeleteDetail(int orderId, int detailId);
}
