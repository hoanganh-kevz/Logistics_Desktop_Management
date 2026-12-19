using LogisticsDesktop.DTO.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace LogisticsDesktop.BLL.Services;

public sealed partial class OrderService
{
    /// <summary>Trả về lỗi dữ liệu đơn hàng khi chỉnh sửa.</summary>
    public IReadOnlyList<string> Validate(Order? order)
        => Validate(order, requireOrderCode: true);

    /// <summary>Kiểm tra các điều kiện riêng trước khi tạo đơn hàng mới.</summary>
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

        ValidateOrderCode(order.OrderCode, requireOrderCode, errors);
        ValidateRecipient(order, errors);
        ValidateAddress(order.PickupAddress, "Địa chỉ lấy hàng", errors);
        ValidateAddress(order.DeliveryAddress, "Địa chỉ giao hàng", errors);
        ValidateOrderValues(order, errors);
        return errors.AsReadOnly();
    }

    private static void ValidateOrderCode(string? code, bool required, List<string> errors)
    {
        var orderCode = code?.Trim();
        if (required && (orderCode is null || orderCode.Length == 0))
        {
            errors.Add("Mã đơn hàng là bắt buộc.");
        }
        else if (orderCode is not null && orderCode.Length > MaxOrderCodeLength)
        {
            errors.Add($"Mã đơn hàng không được vượt quá {MaxOrderCodeLength} ký tự.");
        }
    }

    private static void ValidateRecipient(Order order, List<string> errors)
    {
        if (order.CustomerId <= 0)
        {
            errors.Add("Khách hàng của đơn hàng phải có mã lớn hơn 0.");
        }

        var recipientName = order.RecipientName?.Trim();
        if (recipientName is null || recipientName.Length == 0)
        {
            errors.Add("Tên người nhận là bắt buộc.");
        }
        else if (recipientName.Length > 100)
        {
            errors.Add("Tên người nhận không được vượt quá 100 ký tự.");
        }

        var recipientPhone = order.RecipientPhone?.Trim();
        if (recipientPhone is null || recipientPhone.Length == 0)
        {
            errors.Add("Số điện thoại người nhận là bắt buộc.");
        }
        else if (!Regex.IsMatch(recipientPhone, @"^\+?[\d\s().-]+$", RegexOptions.CultureInvariant)
                 || recipientPhone.Count(char.IsDigit) is < 8 or > 15)
        {
            errors.Add("Số điện thoại người nhận phải có từ 8 đến 15 chữ số.");
        }
    }

    private static void ValidateOrderValues(Order order, List<string> errors)
    {
        if (order.OrderDate == default)
        {
            errors.Add("Ngày đặt hàng là bắt buộc.");
        }

        if (order.WeightKg is <= 0)
        {
            errors.Add("Khối lượng đơn hàng phải lớn hơn 0 kg nếu được cung cấp.");
        }

        if (order.ShippingFee < 0)
        {
            errors.Add("Phí vận chuyển không được nhỏ hơn 0.");
        }

        if (!Enum.IsDefined(typeof(OrderStatus), order.Status))
        {
            errors.Add("Trạng thái đơn hàng không hợp lệ.");
        }

        if (!Enum.IsDefined(typeof(ShippingServiceType), order.ServiceType))
        {
            errors.Add("Loại dịch vụ vận chuyển không hợp lệ.");
        }
    }

    private static void ValidateAddress(string? address, string fieldName, ICollection<string> errors)
    {
        var trimmedAddress = address?.Trim();
        if (trimmedAddress is null || trimmedAddress.Length == 0)
        {
            errors.Add($"{fieldName} là bắt buộc.");
        }
        else if (trimmedAddress.Length > MaxAddressLength)
        {
            errors.Add($"{fieldName} không được vượt quá {MaxAddressLength} ký tự.");
        }
    }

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
