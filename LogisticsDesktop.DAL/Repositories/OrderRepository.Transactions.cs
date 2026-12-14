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
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        LockOrderForDeletion(connection, transaction, orderId);
        EnsureNoRouteHistory(connection, transaction, orderId);
        EnsureNoActivePayment(connection, transaction, orderId);
        DeleteStatusHistory(connection, transaction, orderId);
        DeleteOrderRow(connection, transaction, orderId);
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
