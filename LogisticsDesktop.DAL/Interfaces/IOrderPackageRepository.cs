using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.DAL.Interfaces;

public interface IOrderPackageRepository
{
    bool HasOpenRoute(int orderId);

    IReadOnlyList<Package> GetPackages(int orderId);

    IReadOnlyList<OrderDetail> GetDetails(int orderId);

    int AddPackage(Package package);

    void UpdatePackage(Package package);

    void DeletePackage(int orderId, int packageId);

    int AddDetail(OrderDetail detail);

    void UpdateDetail(OrderDetail detail);

    void DeleteDetail(int orderId, int detailId);
}
