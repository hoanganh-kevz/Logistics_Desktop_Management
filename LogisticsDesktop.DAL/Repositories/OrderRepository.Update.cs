using System.Data;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class OrderRepository
{
    private static (OrderStatus Status, int? DriverId) ReadCurrentOrderState(
        SqlConnection connection, SqlTransaction transaction, int orderId)
    {
        const string sql = """
            SELECT Status, DriverID FROM dbo.Orders WITH (UPDLOCK, HOLDLOCK)
            WHERE OrderID = @OrderID;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        using var reader = command.ExecuteReader();
        if (!reader.Read())
            throw new KeyNotFoundException($"Không tìm thấy đơn hàng có mã {orderId}.");

        var status = ParseStatus(reader.GetString(0));
        int? driverId = reader.IsDBNull(1) ? null : reader.GetInt32(1);
        return (status, driverId);
    }

    private static void EnsureRouteAllowsUpdate(SqlConnection connection, SqlTransaction transaction,
        Order order, OrderStatus previousStatus, int? previousDriverId)
    {
        const string sql = """
            SELECT COUNT(1) FROM dbo.RouteStops WITH (UPDLOCK, HOLDLOCK)
            WHERE OrderID = @OrderID AND IsOpen = 1;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = order.Id;
        if (Convert.ToInt32(command.ExecuteScalar()) > 0 &&
            (previousStatus != order.Status || previousDriverId != order.DriverId))
            throw new InvalidOperationException(
                "Đơn đang nằm trong tuyến chưa hoàn tất. Hãy cập nhật tiến độ hoặc hủy tuyến trước khi đổi trạng thái/tài xế.");
    }

    private static void EnsurePaymentAmountMatches(SqlConnection connection, SqlTransaction transaction, Order order)
    {
        const string sql = """
            SELECT TOP (1) PaymentStatus, Amount FROM dbo.Payments
            WHERE OrderID = @OrderID ORDER BY PaymentID DESC;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = order.Id;
        using var reader = command.ExecuteReader();
        if (!reader.Read())
            return;

        var paymentStatus = reader.GetString(0);
        var paidAmount = reader.GetDecimal(1);
        if (paymentStatus is "Pending" or "Paid" && paidAmount != order.ShippingFee)
            throw new InvalidOperationException(
                "Không thể đổi phí vận chuyển khi đơn đang có thanh toán MoMo chờ xử lý hoặc đã hoàn tất.");
    }

    private static void UpdateOrderRow(SqlConnection connection, SqlTransaction transaction, Order order)
    {
        const string sql = """
            UPDATE dbo.Orders
            SET CustomerID = @CustomerID, DriverID = @DriverID,
                OrderDate = @OrderDate, PickupAddress = @PickupAddress,
                DeliveryAddress = @DeliveryAddress, RecipientName = @RecipientName,
                RecipientPhone = @RecipientPhone, WeightKg = @WeightKg,
                ShippingFee = @ShippingFee, ServiceType = @ServiceType, Status = @Status
            WHERE OrderID = @OrderID;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        AddOrderParameters(command, order);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = order.Id;
        if (command.ExecuteNonQuery() == 0)
            throw new KeyNotFoundException($"Không tìm thấy đơn hàng có mã {order.Id}.");
    }

    private static void SaveStatusChange(SqlConnection connection, SqlTransaction transaction,
        Order order, OrderStatus previousStatus, string? note)
    {
        if (previousStatus == order.Status)
            return;

        var historyNote = string.IsNullOrWhiteSpace(note) ? "Cập nhật trạng thái đơn hàng." : note.Trim();
        InsertStatusHistory(connection, transaction, order.Id, previousStatus, order.Status, historyNote);
    }
}
