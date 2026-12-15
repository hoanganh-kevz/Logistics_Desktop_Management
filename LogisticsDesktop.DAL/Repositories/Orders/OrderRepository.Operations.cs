using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class OrderRepository
{
    /// <summary>Lấy các lần thay đổi trạng thái của đơn hàng.</summary>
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

    /// <summary>Lưu đơn hàng mới; trả về mã được cấp.</summary>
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

    /// <summary>Cập nhật đơn và lưu lịch sử trạng thái trong cùng giao dịch.</summary>
    public void Update(Order order, string? statusChangeNote = null)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        var previous = ReadCurrentOrderState(connection, transaction, order.Id);
        EnsureRouteAllowsUpdate(connection, transaction, order, previous.Status, previous.DriverId);
        UpdateOrderRow(connection, transaction, order);
        SaveStatusChange(connection, transaction, order, previous.Status, statusChangeNote);
        transaction.Commit();
    }

}
