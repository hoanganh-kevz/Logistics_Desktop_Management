using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace LogisticsDesktop.BLL.Services;

public sealed class OrderService : IOrderService
{
    // Định nghĩa các hằng số để giới hạn độ dài của các trường thông tin đơn hàng.
    private const int MaxOrderCodeLength = 50;
    private const int MaxAddressLength = 250;
    private const int MaxSearchLength = 255;
    private const int MaxPageSize = 100;

    // Repository cung cấp các thao tác truy cập dữ liệu đơn hàng.
    private readonly IOrderRepository _orderRepository;
    private readonly IPaymentRepository? _paymentRepository;
    private readonly IShippingFeeCalculator _shippingFeeCalculator;

    // Khởi tạo một đối tượng OrderService với một đối tượng IOrderRepository được cung cấp. Nếu đối tượng repository là null, sẽ ném ra ArgumentNullException.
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

    // Lấy danh sách tất cả đơn hàng từ cơ sở dữ liệu thông qua repository.
    public IReadOnlyList<Order> GetAll() => _orderRepository.GetAll();

    public IReadOnlyList<Order> GetPage(string? keyword, int pageNumber, int pageSize)
    {
        ValidatePaging(pageNumber, pageSize);
        var normalizedKeyword = NormalizeSearchKeyword(keyword);
        var offset = checked((pageNumber - 1) * pageSize);
        return _orderRepository.GetPage(normalizedKeyword, offset, pageSize);
    }

    public int GetCount(string? keyword) => _orderRepository.GetCount(NormalizeSearchKeyword(keyword));

    // Tìm kiếm đơn hàng dựa trên từ khóa. Nếu từ khóa là null, sẽ được thay thế bằng chuỗi rỗng để tránh lỗi.
    public IReadOnlyList<Order> Search(string keyword) => _orderRepository.Search(NormalizeSearchKeyword(keyword));

    // Thêm đơn hàng sau khi kiểm tra dữ liệu đầu vào.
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

    // Cập nhật đơn hàng sau khi kiểm tra dữ liệu đầu vào.
    public void Update(Order order, string? statusChangeNote = null)
    {
        EnsureValid(order);
        if (order.Id <= 0)
        {
            throw new ValidationException("Mã đơn hàng phải lớn hơn 0 khi cập nhật.");
        }

        // Không cho sửa phí khi đang có QR còn hiệu lực hoặc đã thanh toán; nếu không số tiền
        // trong đơn có thể lệch khỏi số tiền mà MoMo đã nhận/xác nhận.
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

    // Xóa đơn hàng theo mã.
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

    // Kiểm tra dữ liệu đơn hàng và trả về danh sách lỗi nếu dữ liệu chưa hợp lệ.
    public IReadOnlyList<string> Validate(Order? order)
        => Validate(order, requireOrderCode: true);

    public IReadOnlyList<string> ValidateForCreate(Order? order)
        => Validate(order, requireOrderCode: false);

    private static IReadOnlyList<string> Validate(Order? order, bool requireOrderCode)
    {
        var errors = new List<string>();

        if (order is null)
        {
            errors.Add("Thông tin đơn hàng không được để trống.");
            return errors.AsReadOnly();
        }

        var orderCode = order.OrderCode?.Trim();
        if (requireOrderCode && string.IsNullOrWhiteSpace(orderCode))
        {
            errors.Add("Mã đơn hàng là bắt buộc.");
        }
        else if (!string.IsNullOrWhiteSpace(orderCode) && orderCode.Length > MaxOrderCodeLength)
        {
            errors.Add($"Mã đơn hàng không được vượt quá {MaxOrderCodeLength} ký tự.");
        }

        if (order.CustomerId <= 0)
        {
            errors.Add("Khách hàng của đơn hàng phải có mã lớn hơn 0.");
        }

        if (string.IsNullOrWhiteSpace(order.RecipientName))
        {
            errors.Add("Tên người nhận là bắt buộc.");
        }
        else if (order.RecipientName.Trim().Length > 100)
        {
            errors.Add("Tên người nhận không được vượt quá 100 ký tự.");
        }

        var recipientPhone = order.RecipientPhone?.Trim();
        if (string.IsNullOrWhiteSpace(recipientPhone))
        {
            errors.Add("Số điện thoại người nhận là bắt buộc.");
        }
        else if (!Regex.IsMatch(recipientPhone, @"^\+?[\d\s().-]+$", RegexOptions.CultureInvariant)
                 || recipientPhone.Count(char.IsDigit) is < 8 or > 15)
        {
            errors.Add("Số điện thoại người nhận phải có từ 8 đến 15 chữ số.");
        }

        if (order.OrderDate == default)
        {
            errors.Add("Ngày đặt hàng là bắt buộc.");
        }

        ValidateAddress(order.PickupAddress, "Địa chỉ lấy hàng", errors);
        ValidateAddress(order.DeliveryAddress, "Địa chỉ giao hàng", errors);

        if (order.WeightKg is <= 0)
        {
            errors.Add("Khối lượng đơn hàng phải lớn hơn 0 kg nếu được cung cấp.");
        }

        if (order.ShippingFee < 0)
        {
            errors.Add("Phí vận chuyển không được nhỏ hơn 0.");
        }

        if (!Enum.IsDefined(order.Status))
        {
            errors.Add("Trạng thái đơn hàng không hợp lệ.");
        }

        if (!Enum.IsDefined(order.ServiceType))
        {
            errors.Add("Loại dịch vụ vận chuyển không hợp lệ.");
        }

        return errors.AsReadOnly();
    }

    // Phương thức riêng để kiểm tra tính hợp lệ của địa chỉ. Nếu địa chỉ không hợp lệ, sẽ thêm thông báo lỗi vào danh sách lỗi.
    private static void ValidateAddress(string? address, string fieldName, ICollection<string> errors)
    {
        var trimmedAddress = address?.Trim();
        if (string.IsNullOrWhiteSpace(trimmedAddress))
        {
            errors.Add($"{fieldName} là bắt buộc.");
        }
        else if (trimmedAddress.Length > MaxAddressLength)
        {
            errors.Add($"{fieldName} không được vượt quá {MaxAddressLength} ký tự.");
        }
    }

    // Đảm bảo rằng thông tin đơn hàng hợp lệ. Nếu không hợp lệ, sẽ ném ra ValidationException với danh sách lỗi.
    private void EnsureValid(Order order)
    {
        var errors = Validate(order);
        if (errors.Count > 0)
        {
            throw new ValidationException(string.Join(Environment.NewLine, errors));
        }
    }

    private static string NormalizeSearchKeyword(string? keyword)
    {
        var normalizedKeyword = keyword?.Trim() ?? string.Empty;
        if (normalizedKeyword.Length > MaxSearchLength)
        {
            throw new ValidationException($"Từ khóa tìm kiếm không được vượt quá {MaxSearchLength} ký tự.");
        }

        return normalizedKeyword;
    }

    private static void ValidatePaging(int pageNumber, int pageSize)
    {
        if (pageNumber < 1)
        {
            throw new ValidationException("Số trang phải lớn hơn hoặc bằng 1.");
        }

        if (pageSize is < 1 or > MaxPageSize)
        {
            throw new ValidationException($"Kích thước trang phải từ 1 đến {MaxPageSize} bản ghi.");
        }
    }
}
