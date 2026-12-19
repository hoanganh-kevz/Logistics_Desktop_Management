using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace LogisticsDesktop.BLL.Services;

public sealed partial class OrderService : IOrderService
{
    private const int MaxOrderCodeLength = 50;
    private const int MaxAddressLength = 250;
    private const int MaxSearchLength = 255;
    private const int MaxPageSize = 100;
    private readonly IOrderRepository _orderRepository;
    private readonly IShippingFeeCalculator _shippingFeeCalculator;

    public OrderService(IOrderRepository orderRepository)
        : this(orderRepository, new ShippingFeeCalculator())
    {
    }

    public OrderService(
        IOrderRepository orderRepository,
        IShippingFeeCalculator shippingFeeCalculator)
    {
        _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
        _shippingFeeCalculator = shippingFeeCalculator ?? throw new ArgumentNullException(nameof(shippingFeeCalculator));
    }

    /// <summary>Lấy toàn bộ đơn hàng để tra cứu.</summary>
    public IReadOnlyList<Order> GetAll() => _orderRepository.GetAll();

    /// <summary>Lấy trang đơn hàng theo từ khóa; pageNumber bắt đầu từ 1.</summary>
    public IReadOnlyList<Order> GetPage(string? keyword, int pageNumber, int pageSize)
    {
        ValidatePaging(pageNumber, pageSize);
        var normalizedKeyword = NormalizeSearchKeyword(keyword);
        var offset = checked((pageNumber - 1) * pageSize);
        return _orderRepository.GetPage(normalizedKeyword, offset, pageSize);
    }

    /// <summary>Đếm bản ghi khớp từ khóa để tính số trang.</summary>
    public int GetCount(string? keyword) => _orderRepository.GetCount(NormalizeSearchKeyword(keyword));

    /// <summary>Tìm đơn hàng theo từ khóa.</summary>
    public IReadOnlyList<Order> Search(string keyword) => _orderRepository.Search(NormalizeSearchKeyword(keyword));

    /// <summary>Kiểm tra rồi tạo đơn và trạng thái ban đầu; trả về mã đơn.</summary>
    public int Add(Order order)
    {
        if (order is null) throw new ArgumentNullException(nameof(order));
        if (string.IsNullOrWhiteSpace(order.OrderCode))
        {
            order.OrderCode = $"ORD-{Guid.NewGuid():N}".Substring(0, 16).ToUpperInvariant();
        }

        EnsureValid(order);
        return _orderRepository.Add(order);
    }

    /// <summary>Cập nhật đơn và ghi lịch sử nếu trạng thái thay đổi.</summary>
    public void Update(Order order, string? statusChangeNote = null)
    {
        EnsureValid(order);
        if (order.Id <= 0)
        {
            throw new ValidationException("Mã đơn hàng phải lớn hơn 0 khi cập nhật.");
        }

        if (statusChangeNote?.Length > 500)
        {
            throw new ValidationException("Ghi chú trạng thái không được vượt quá 500 ký tự.");
        }

        _orderRepository.Update(order, statusChangeNote);
    }

    /// <summary>Lấy các lần thay đổi trạng thái của đơn hàng.</summary>
    public IReadOnlyList<OrderStatusHistory> GetStatusHistory(int orderId)
    {
        if (orderId <= 0)
        {
            throw new ValidationException("Mã đơn hàng phải lớn hơn 0 khi xem lịch sử.");
        }

        return _orderRepository.GetStatusHistory(orderId);
    }

    /// <summary>Tính phí vận chuyển từ thông tin đơn và các kiện.</summary>
    public decimal CalculateShippingFee(Order order, IReadOnlyCollection<Package> packages)
    {
        if (order is null) throw new ArgumentNullException(nameof(order));
        if (packages is null) throw new ArgumentNullException(nameof(packages));

        if (!Enum.IsDefined(typeof(ShippingServiceType), order.ServiceType))
        {
            throw new ValidationException("Loại dịch vụ vận chuyển không hợp lệ.");
        }

        if (packages.Count == 0 && order.WeightKg is not > 0)
        {
            throw new ValidationException("Nhập trọng lượng lớn hơn 0 hoặc thêm kiện hàng để tính phí.");
        }

        return _shippingFeeCalculator.CalculateFee(order, packages);
    }

    /// <summary>Xóa đơn hàng theo mã khi các ràng buộc cho phép.</summary>
    public void Delete(int orderId)
    {
        if (orderId <= 0)
        {
            throw new ValidationException("Mã đơn hàng phải lớn hơn 0 khi xóa.");
        }

        _orderRepository.Delete(orderId);
    }
}
