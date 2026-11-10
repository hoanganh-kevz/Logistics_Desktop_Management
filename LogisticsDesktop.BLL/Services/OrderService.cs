using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Services;

public sealed class OrderService : IOrderService
{
    private const int MaxOrderCodeLength = 50;
    private const int MaxAddressLength = 250;

    public IReadOnlyList<string> Validate(Order? order)
    {
        var errors = new List<string>();

        if (order is null)
        {
            errors.Add("Thông tin đơn hàng không được để trống.");
            return errors.AsReadOnly();
        }

        var orderCode = order.OrderCode?.Trim();
        if (string.IsNullOrWhiteSpace(orderCode))
        {
            errors.Add("Mã đơn hàng là bắt buộc.");
        }
        else if (orderCode.Length > MaxOrderCodeLength)
        {
            errors.Add($"Mã đơn hàng không được vượt quá {MaxOrderCodeLength} ký tự.");
        }

        if (order.CustomerId <= 0)
        {
            errors.Add("Khách hàng của đơn hàng phải có mã lớn hơn 0.");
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

        if (!Enum.IsDefined(order.Status))
        {
            errors.Add("Trạng thái đơn hàng không hợp lệ.");
        }

        return errors.AsReadOnly();
    }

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
}
