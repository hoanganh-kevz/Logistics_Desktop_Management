using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class OrderRepository
{
    private static OrderStatusHistory MapStatusHistory(SqlDataReader reader)
    {
        var previousStatusOrdinal = reader.GetOrdinal("PreviousStatus");
        var noteOrdinal = reader.GetOrdinal("Note");

        return new OrderStatusHistory
        {
            Id = reader.GetInt32(reader.GetOrdinal("HistoryID")),
            OrderId = reader.GetInt32(reader.GetOrdinal("OrderID")),
            PreviousStatus = reader.IsDBNull(previousStatusOrdinal)
                ? null
                : ParseStatus(reader.GetString(previousStatusOrdinal)),
            NewStatus = ParseStatus(reader.GetString(reader.GetOrdinal("NewStatus"))),
            ChangedAt = reader.GetDateTime(reader.GetOrdinal("ChangedAt")),
            Note = reader.IsDBNull(noteOrdinal) ? null : reader.GetString(noteOrdinal)
        };
    }

    private static void AddOrderParameters(SqlCommand command, Order order)
    {
        command.Parameters.Add("@OrderCode", SqlDbType.NVarChar, 50).Value = order.OrderCode;
        command.Parameters.Add("@CustomerID", SqlDbType.Int).Value = order.CustomerId;
        command.Parameters.Add("@DriverID", SqlDbType.Int).Value = order.DriverId.HasValue
            ? order.DriverId.Value
            : DBNull.Value;
        command.Parameters.Add("@OrderDate", SqlDbType.DateTime2).Value = order.OrderDate;
        command.Parameters.Add("@PickupAddress", SqlDbType.NVarChar, 255).Value = order.PickupAddress.Trim();
        command.Parameters.Add("@DeliveryAddress", SqlDbType.NVarChar, 255).Value = order.DeliveryAddress.Trim();
        command.Parameters.Add("@RecipientName", SqlDbType.NVarChar, 100).Value = order.RecipientName.Trim();
        command.Parameters.Add("@RecipientPhone", SqlDbType.NVarChar, 20).Value = order.RecipientPhone.Trim();
        var weightParameter = command.Parameters.Add("@WeightKg", SqlDbType.Decimal);
        weightParameter.Precision = 12;
        weightParameter.Scale = 3;
        weightParameter.Value = order.WeightKg.HasValue ? order.WeightKg.Value : DBNull.Value;
        var shippingFeeParameter = command.Parameters.Add("@ShippingFee", SqlDbType.Decimal);
        shippingFeeParameter.Precision = 18;
        shippingFeeParameter.Scale = 2;
        shippingFeeParameter.Value = order.ShippingFee;
        command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = order.Status.ToString();
        command.Parameters.Add("@ServiceType", SqlDbType.NVarChar, 20).Value = order.ServiceType.ToString();
    }

    private static void AddOrderSearchParameters(SqlCommand command, string keyword)
    {
        command.Parameters.Add("@Keyword", SqlDbType.NVarChar, 255).Value = keyword;
        command.Parameters.Add("@Pattern", SqlDbType.NVarChar, 257).Value = $"%{keyword}%";
    }

    private static string NormalizeSearchKeyword(string? keyword)
    {
        var normalizedKeyword = keyword?.Trim() ?? string.Empty;
        if (normalizedKeyword.Length > 255)
        {
            throw new ArgumentOutOfRangeException(nameof(keyword), "Từ khóa tìm kiếm không được vượt quá 255 ký tự.");
        }

        return normalizedKeyword;
    }

    private static void ValidatePaging(int offset, int pageSize)
    {
        if (offset < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(offset), "Offset không được âm.");
        }

        if (pageSize is < 1 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize), "Kích thước trang phải từ 1 đến 100 bản ghi.");
        }
    }

    private static Order MapOrder(SqlDataReader reader)
    {
        var statusValue = reader.GetString(reader.GetOrdinal("Status"));
        var status = Enum.TryParse<OrderStatus>(statusValue, ignoreCase: true, out var parsedStatus)
            ? parsedStatus
            : OrderStatus.Pending;
        var weightOrdinal = reader.GetOrdinal("WeightKg");

        return new Order
        {
            Id = reader.GetInt32(reader.GetOrdinal("OrderID")),
            OrderCode = reader.GetString(reader.GetOrdinal("OrderCode")),
            CustomerId = reader.GetInt32(reader.GetOrdinal("CustomerID")),
            CustomerName = reader.GetString(reader.GetOrdinal("CustomerName")),
            DriverId = reader.IsDBNull(reader.GetOrdinal("DriverID"))
                ? null
                : reader.GetInt32(reader.GetOrdinal("DriverID")),
            DriverName = reader.IsDBNull(reader.GetOrdinal("DriverName"))
                ? string.Empty
                : reader.GetString(reader.GetOrdinal("DriverName")),
            OrderDate = reader.GetDateTime(reader.GetOrdinal("OrderDate")),
            PickupAddress = reader.GetString(reader.GetOrdinal("PickupAddress")),
            DeliveryAddress = reader.GetString(reader.GetOrdinal("DeliveryAddress")),
            RecipientName = reader.GetString(reader.GetOrdinal("RecipientName")),
            RecipientPhone = reader.GetString(reader.GetOrdinal("RecipientPhone")),
            WeightKg = reader.IsDBNull(weightOrdinal) ? null : reader.GetDecimal(weightOrdinal),
            ShippingFee = reader.GetDecimal(reader.GetOrdinal("ShippingFee")),
            ServiceType = ParseServiceType(reader.GetString(reader.GetOrdinal("ServiceType"))),
            Status = status,
            PaymentStatus = ParsePaymentStatus(reader.GetString(reader.GetOrdinal("PaymentStatus")))
        };
    }

    private static ShippingServiceType ParseServiceType(string serviceTypeValue)
    {
        if (!Enum.TryParse<ShippingServiceType>(serviceTypeValue, ignoreCase: true, out var serviceType) ||
            !Enum.IsDefined(serviceType))
        {
            throw new InvalidOperationException($"Loại dịch vụ '{serviceTypeValue}' không hợp lệ trong cơ sở dữ liệu.");
        }

        return serviceType;
    }
}
