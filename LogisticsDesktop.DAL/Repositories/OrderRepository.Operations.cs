using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class OrderRepository
{
    public IReadOnlyList<OrderStatusHistory> GetStatusHistory(int orderId)
    {
        const string sql = """
            SELECT HistoryID, OrderID, PreviousStatus, NewStatus, ChangedAt, Note
            FROM dbo.OrderStatusHistory
            WHERE OrderID = @OrderID
            ORDER BY ChangedAt, HistoryID;
            """;

        var history = new List<OrderStatusHistory>();
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        connection.Open();

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            history.Add(MapStatusHistory(reader));
        }

        return history.AsReadOnly();
    }

    public int Add(Order order)
    {
        const string sql = """
            INSERT INTO dbo.Orders
                (OrderCode, CustomerID, DriverID, OrderDate, PickupAddress, DeliveryAddress,
                 RecipientName, RecipientPhone, WeightKg, ShippingFee, ServiceType, Status)
            OUTPUT INSERTED.OrderID
            VALUES
                (@OrderCode, @CustomerID, @DriverID, @OrderDate, @PickupAddress, @DeliveryAddress,
                 @RecipientName, @RecipientPhone, @WeightKg, @ShippingFee, @ServiceType, @Status);
            """;

        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        using var command = new SqlCommand(sql, connection, transaction);
        AddOrderParameters(command, order);
        var orderId = Convert.ToInt32(command.ExecuteScalar());

        InsertStatusHistory(
            connection,
            transaction,
            orderId,
            previousStatus: null,
            order.Status,
            "Ghi nhận trạng thái khi tạo đơn hàng.");

        transaction.Commit();
        return orderId;
    }

    public void Update(Order order, string? statusChangeNote = null)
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

        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        const string previousStatusSql = """
            SELECT Status, DriverID
            FROM dbo.Orders WITH (UPDLOCK, HOLDLOCK)
            WHERE OrderID = @OrderID;
            """;
        using var previousStatusCommand = new SqlCommand(previousStatusSql, connection, transaction);
        previousStatusCommand.Parameters.Add("@OrderID", SqlDbType.Int).Value = order.Id;
        OrderStatus previousStatus;
        int? previousDriverId;
        using (var reader = previousStatusCommand.ExecuteReader())
        {
            if (!reader.Read())
                throw new KeyNotFoundException($"Không tìm thấy đơn hàng có mã {order.Id}.");
            previousStatus = ParseStatus(reader.GetString(0));
            previousDriverId = reader.IsDBNull(1) ? null : reader.GetInt32(1);
        }

        const string activeRouteSql = """
            SELECT COUNT(1)
            FROM dbo.RouteStops WITH (UPDLOCK, HOLDLOCK)
            WHERE OrderID = @OrderID AND IsOpen = 1;
            """;
        using (var routeCommand = new SqlCommand(activeRouteSql, connection, transaction))
        {
            routeCommand.Parameters.Add("@OrderID", SqlDbType.Int).Value = order.Id;
            if (Convert.ToInt32(routeCommand.ExecuteScalar()) > 0 &&
                (previousStatus != order.Status || previousDriverId != order.DriverId))
            {
                throw new InvalidOperationException(
                    "Đơn đang nằm trong tuyến chưa hoàn tất. Hãy cập nhật tiến độ hoặc hủy tuyến trước khi đổi trạng thái/tài xế.");
            }
        }

        // Đơn hàng đã giữ khóa cập nhật; việc kiểm tra trong cùng transaction ngăn đổi phí
        // đúng lúc một yêu cầu MoMo đang được tạo ở máy khác.
        const string paymentAmountSql = """
            SELECT TOP (1) PaymentStatus, Amount
            FROM dbo.Payments
            WHERE OrderID = @OrderID
            ORDER BY PaymentID DESC;
            """;
        using (var paymentCommand = new SqlCommand(paymentAmountSql, connection, transaction))
        {
            paymentCommand.Parameters.Add("@OrderID", SqlDbType.Int).Value = order.Id;
            using var paymentReader = paymentCommand.ExecuteReader();
            if (paymentReader.Read())
            {
                var paymentStatus = paymentReader.GetString(0);
                var paidAmount = paymentReader.GetDecimal(1);
                if (paymentStatus is "Pending" or "Paid" && paidAmount != order.ShippingFee)
                {
                    throw new InvalidOperationException(
                        "Không thể đổi phí vận chuyển khi đơn đang có thanh toán MoMo chờ xử lý hoặc đã hoàn tất.");
                }
            }
        }

        using var command = new SqlCommand(sql, connection, transaction);
        AddOrderParameters(command, order);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = order.Id;

        if (command.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException($"Không tìm thấy đơn hàng có mã {order.Id}.");
        }

        if (previousStatus != order.Status)
        {
            var note = string.IsNullOrWhiteSpace(statusChangeNote)
                ? "Cập nhật trạng thái đơn hàng."
                : statusChangeNote.Trim();
            InsertStatusHistory(connection, transaction, order.Id, previousStatus, order.Status, note);
        }

        transaction.Commit();
    }

}
