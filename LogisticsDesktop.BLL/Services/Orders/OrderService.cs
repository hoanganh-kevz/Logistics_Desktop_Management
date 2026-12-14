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
    private readonly IPaymentRepository? _paymentRepository;
    private readonly IShippingFeeCalculator _shippingFeeCalculator;

    public OrderService(IOrderRepository orderRepository)
        : this(orderRepository, null, new ShippingFeeCalculator())
    {
    }

    public OrderService(IOrderRepository orderRepository, IPaymentRepository? paymentRepository)
        : this(orderRepository, paymentRepository, new ShippingFeeCalculator())
    {
    }

    public OrderService(
        IOrderRepository orderRepository,
        IPaymentRepository? paymentRepository,
        IShippingFeeCalculator shippingFeeCalculator)
    {
        _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
        _paymentRepository = paymentRepository;
        _shippingFeeCalculator = shippingFeeCalculator ?? throw new ArgumentNullException(nameof(shippingFeeCalculator));
    }

    public IReadOnlyList<Order> GetAll() => _orderRepository.GetAll();

    public IReadOnlyList<Order> GetPage(string? keyword, int pageNumber, int pageSize)
    {
        ValidatePaging(pageNumber, pageSize);
        var normalizedKeyword = NormalizeSearchKeyword(keyword);
        var offset = checked((pageNumber - 1) * pageSize);
        return _orderRepository.GetPage(normalizedKeyword, offset, pageSize);
    }

    public int GetCount(string? keyword) => _orderRepository.GetCount(NormalizeSearchKeyword(keyword));

    public IReadOnlyList<Order> Search(string keyword) => _orderRepository.Search(NormalizeSearchKeyword(keyword));

    public int Add(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (string.IsNullOrWhiteSpace(order.OrderCode))
        {
            order.OrderCode = $"ORD-{Guid.NewGuid():N}"[..16].ToUpperInvariant();
        }

        EnsureValid(order);
        return _orderRepository.Add(order);
    }

    public void Update(Order order, string? statusChangeNote = null)
    {
        EnsureValid(order);
        if (order.Id <= 0)
        {
            throw new ValidationException("Mã đơn hàng phải lớn hơn 0 khi cập nhật.");
        }

        var currentPayment = _paymentRepository?.GetLatestForOrder(order.Id);
        if (currentPayment is { Status: PaymentStatus.Pending or PaymentStatus.Paid }
            && currentPayment.Amount != order.ShippingFee)
        {
            throw new ValidationException("Không thể đổi phí vận chuyển khi đơn đang có thanh toán MoMo chờ xử lý hoặc đã hoàn tất.");
        }

        if (statusChangeNote?.Length > 500)
        {
            throw new ValidationException("Ghi chú trạng thái không được vượt quá 500 ký tự.");
        }

        _orderRepository.Update(order, statusChangeNote);
    }

    public IReadOnlyList<OrderStatusHistory> GetStatusHistory(int orderId)
    {
        if (orderId <= 0)
        {
            throw new ValidationException("Mã đơn hàng phải lớn hơn 0 khi xem lịch sử.");
        }

        return _orderRepository.GetStatusHistory(orderId);
    }

    public decimal CalculateShippingFee(Order order, IReadOnlyCollection<Package> packages)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(packages);

        if (!Enum.IsDefined(order.ServiceType))
        {
            throw new ValidationException("Loại dịch vụ vận chuyển không hợp lệ.");
        }

        if (packages.Count == 0 && order.WeightKg is not > 0)
        {
            throw new ValidationException("Nhập trọng lượng lớn hơn 0 hoặc thêm kiện hàng để tính phí.");
        }

        return _shippingFeeCalculator.CalculateFee(order, packages);
    }

    public void Delete(int orderId)
    {
        if (orderId <= 0)
        {
            throw new ValidationException("Mã đơn hàng phải lớn hơn 0 khi xóa.");
        }

        var currentPayment = _paymentRepository?.GetLatestForOrder(orderId);
        if (currentPayment is { Status: PaymentStatus.Pending or PaymentStatus.Paid })
        {
            throw new ValidationException("Không thể xóa đơn đang có giao dịch MoMo chờ xử lý hoặc đã thanh toán.");
        }

        _orderRepository.Delete(orderId);
    }
}
