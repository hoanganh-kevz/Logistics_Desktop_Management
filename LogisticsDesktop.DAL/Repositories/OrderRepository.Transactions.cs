using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class OrderRepository
{
    public void Delete(int orderId)
    {
        const string deleteHistorySql = "DELETE FROM dbo.OrderStatusHistory WHERE OrderID = @OrderID;";
        const string deleteOrderSql = "DELETE FROM dbo.Orders WHERE OrderID = @OrderID;";
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        // Khóa đơn trước khi đọc payment để không xóa đơn đồng thời với lúc tạo QR mới.
        using (var orderLock = new SqlCommand(
                   "SELECT OrderID FROM dbo.Orders WITH (UPDLOCK, HOLDLOCK) WHERE OrderID = @OrderID;",
                   connection, transaction))
        {
            orderLock.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
            if (orderLock.ExecuteScalar() is null)
            {
                throw new KeyNotFoundException($"Không tìm thấy đơn hàng có mã {orderId}.");
            }
        }

        const string routeHistorySql = "SELECT COUNT(1) FROM dbo.RouteStops WITH (UPDLOCK, HOLDLOCK) WHERE OrderID = @OrderID;";
        using (var routeHistory = new SqlCommand(routeHistorySql, connection, transaction))
        {
            routeHistory.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
            if (Convert.ToInt32(routeHistory.ExecuteScalar()) > 0)
                throw new InvalidOperationException("Không thể xóa đơn đã có lịch sử điều phối; dữ liệu này được giữ để đối chiếu tuyến giao.");
        }

        const string activePaymentSql = """
            SELECT TOP (1) PaymentStatus
            FROM dbo.Payments
            WHERE OrderID = @OrderID AND PaymentStatus IN (N'Pending', N'Paid')
            ORDER BY PaymentID DESC;
            """;
        using (var paymentCommand = new SqlCommand(activePaymentSql, connection, transaction))
        {
            paymentCommand.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
            if (paymentCommand.ExecuteScalar() is string)
            {
                throw new InvalidOperationException(
                    "Không thể xóa đơn đang có giao dịch MoMo chờ xử lý hoặc đã thanh toán.");
            }
        }

        using (var historyCommand = new SqlCommand(deleteHistorySql, connection, transaction))
        {
            historyCommand.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
            historyCommand.ExecuteNonQuery();
        }

        using var orderCommand = new SqlCommand(deleteOrderSql, connection, transaction);
        orderCommand.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;

        if (orderCommand.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException($"Không tìm thấy đơn hàng có mã {orderId}.");
        }

        transaction.Commit();
    }

    private static void InsertStatusHistory(
        SqlConnection connection,
        SqlTransaction transaction,
        int orderId,
        OrderStatus? previousStatus,
        OrderStatus newStatus,
        string note)
    {
        const string sql = """
            INSERT INTO dbo.OrderStatusHistory
                (OrderID, PreviousStatus, NewStatus, Note)
            VALUES
                (@OrderID, @PreviousStatus, @NewStatus, @Note);
            """;

        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        command.Parameters.Add("@PreviousStatus", SqlDbType.NVarChar, 20).Value =
            (object?)previousStatus?.ToString() ?? DBNull.Value;
        command.Parameters.Add("@NewStatus", SqlDbType.NVarChar, 20).Value = newStatus.ToString();
        command.Parameters.Add("@Note", SqlDbType.NVarChar, 500).Value = note;
        command.ExecuteNonQuery();
    }

    private static OrderStatus ParseStatus(string statusValue)
    {
        if (!Enum.TryParse<OrderStatus>(statusValue, ignoreCase: true, out var status)
            || !Enum.IsDefined(status))
        {
            throw new InvalidOperationException($"Trạng thái đơn hàng '{statusValue}' không hợp lệ trong cơ sở dữ liệu.");
        }

        return status;
    }

    private static PaymentStatus ParsePaymentStatus(string statusValue)
    {
        if (!Enum.TryParse<PaymentStatus>(statusValue, ignoreCase: true, out var status)
            || !Enum.IsDefined(status))
        {
            throw new InvalidOperationException($"Trạng thái thanh toán '{statusValue}' không hợp lệ trong cơ sở dữ liệu.");
        }

        return status;
    }

}
