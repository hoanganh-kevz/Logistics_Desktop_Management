using System.ComponentModel.DataAnnotations;
using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Services;

public sealed class OrderPackageService : IOrderPackageService
{
    private readonly IOrderPackageRepository _packageRepository;
    private readonly IOrderRepository _orderRepository;

    public OrderPackageService(IOrderPackageRepository packageRepository, IOrderRepository orderRepository)
    {
        _packageRepository = packageRepository ?? throw new ArgumentNullException(nameof(packageRepository));
        _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
    }

    public IReadOnlyList<Package> GetPackages(int orderId)
    {
        EnsureOrderId(orderId);
        return _packageRepository.GetPackages(orderId);
    }

    public IReadOnlyList<OrderDetail> GetDetails(int orderId)
    {
        EnsureOrderId(orderId);
        return _packageRepository.GetDetails(orderId);
    }

    public int AddPackage(Package package)
    {
        ValidatePackage(package);
        EnsureOrderEditable(package.OrderId);
        return _packageRepository.AddPackage(package);
    }

    public void UpdatePackage(Package package)
    {
        ValidatePackage(package);
        if (package.Id <= 0)
        {
            throw new ValidationException("Mã kiện hàng phải lớn hơn 0 khi cập nhật.");
        }

        EnsureOrderEditable(package.OrderId);
        _packageRepository.UpdatePackage(package);
    }

    public void DeletePackage(int orderId, int packageId)
    {
        EnsureOrderEditable(orderId);
        if (packageId <= 0)
        {
            throw new ValidationException("Mã kiện hàng cần xóa không hợp lệ.");
        }

        _packageRepository.DeletePackage(orderId, packageId);
    }

    public int AddDetail(OrderDetail detail)
    {
        ValidateDetail(detail);
        EnsureOrderEditable(detail.OrderId);
        return _packageRepository.AddDetail(detail);
    }

    public void UpdateDetail(OrderDetail detail)
    {
        ValidateDetail(detail);
        if (detail.Id <= 0)
        {
            throw new ValidationException("Mã dòng hàng phải lớn hơn 0 khi cập nhật.");
        }

        EnsureOrderEditable(detail.OrderId);
        _packageRepository.UpdateDetail(detail);
    }

    public void DeleteDetail(int orderId, int detailId)
    {
        EnsureOrderEditable(orderId);
        if (detailId <= 0)
        {
            throw new ValidationException("Mã dòng hàng cần xóa không hợp lệ.");
        }

        _packageRepository.DeleteDetail(orderId, detailId);
    }

    private void EnsureOrderEditable(int orderId)
    {
        EnsureOrderId(orderId);
        var order = _orderRepository.GetById(orderId)
            ?? throw new KeyNotFoundException($"Không tìm thấy đơn hàng có mã {orderId}.");

        if (order.Status is not (OrderStatus.Pending or OrderStatus.Confirmed))
        {
            throw new ValidationException("Chỉ có thể sửa kiện hàng và hàng hóa khi đơn đang chờ xử lý hoặc đã xác nhận.");
        }

        if (_packageRepository.HasOpenRoute(orderId))
        {
            throw new ValidationException("Đơn đang nằm trong tuyến chưa hoàn tất. Hãy hủy tuyến trước khi sửa kiện hàng hoặc hàng hóa.");
        }

        if (order.PaymentStatus is PaymentStatus.Pending or PaymentStatus.Paid)
        {
            throw new ValidationException("Không thể sửa nội dung đơn khi thanh toán MoMo đang chờ hoặc đã hoàn tất.");
        }
    }

    private static void EnsureOrderId(int orderId)
    {
        if (orderId <= 0)
        {
            throw new ValidationException("Mã đơn hàng phải lớn hơn 0.");
        }
    }

    private static void ValidatePackage(Package? package)
    {
        ArgumentNullException.ThrowIfNull(package);
        EnsureOrderId(package.OrderId);

        if (string.IsNullOrWhiteSpace(package.Description) || package.Description.Trim().Length > 250)
        {
            throw new ValidationException("Mô tả kiện hàng là bắt buộc và tối đa 250 ký tự.");
        }

        if (package.ActualWeightKg is <= 0 or > 100_000)
        {
            throw new ValidationException("Khối lượng thực tế phải lớn hơn 0 và không vượt quá 100.000 kg.");
        }

        if (package.LengthCm is <= 0 or > 1_000 || package.WidthCm is <= 0 or > 1_000 || package.HeightCm is <= 0 or > 1_000)
        {
            throw new ValidationException("Dài, rộng và cao phải lớn hơn 0 và không vượt quá 1.000 cm.");
        }

        if (package.DeclaredValue < 0)
        {
            throw new ValidationException("Giá trị khai báo không được âm.");
        }

        if (string.IsNullOrWhiteSpace(package.ItemCategory) || package.ItemCategory.Trim().Length > 100)
        {
            throw new ValidationException("Nhóm hàng là bắt buộc và tối đa 100 ký tự.");
        }

        if (package.HandlingInstructions?.Length > 500)
        {
            throw new ValidationException("Hướng dẫn xử lý tối đa 500 ký tự.");
        }

        if (!Enum.IsDefined(package.Status))
        {
            throw new ValidationException("Trạng thái kiện hàng không hợp lệ.");
        }
    }

    private static void ValidateDetail(OrderDetail? detail)
    {
        ArgumentNullException.ThrowIfNull(detail);
        EnsureOrderId(detail.OrderId);

        if (string.IsNullOrWhiteSpace(detail.ProductName) || detail.ProductName.Trim().Length > 150)
        {
            throw new ValidationException("Tên hàng hóa là bắt buộc và tối đa 150 ký tự.");
        }

        if (detail.Quantity is < 1 or > 100_000)
        {
            throw new ValidationException("Số lượng phải từ 1 đến 100.000.");
        }

        if (detail.UnitPrice < 0)
        {
            throw new ValidationException("Đơn giá không được âm.");
        }
    }
}
