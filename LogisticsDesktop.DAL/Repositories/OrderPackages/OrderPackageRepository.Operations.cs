using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class OrderPackageRepository
{
    /// <summary>Thêm dòng hàng hóa vào đơn và trả về mã mới.</summary>
    public int AddDetail(OrderDetail detail)
    {
        const string sql = """
            INSERT INTO dbo.OrderDetails (OrderID, ProductName, Quantity, UnitPrice)
            OUTPUT INSERTED.OrderDetailID
            VALUES (@OrderID, @ProductName, @Quantity, @UnitPrice);
            """;

        return ExecuteForEditableOrder(detail.OrderId, (connection, transaction) =>
        {
            using var command = new SqlCommand(sql, connection, transaction);
            AddDetailParameters(command, detail);
            detail.Id = Convert.ToInt32(command.ExecuteScalar());
            return detail.Id;
        });
    }

    /// <summary>Cập nhật dòng hàng hóa của đơn.</summary>
    public void UpdateDetail(OrderDetail detail)
    {
        const string sql = """
            UPDATE dbo.OrderDetails
            SET ProductName = @ProductName, Quantity = @Quantity, UnitPrice = @UnitPrice
            WHERE OrderDetailID = @OrderDetailID AND OrderID = @OrderID;
            """;

        ExecuteForEditableOrder(detail.OrderId, (connection, transaction) =>
        {
            using var command = new SqlCommand(sql, connection, transaction);
            AddDetailParameters(command, detail);
            command.Parameters.Add("@OrderDetailID", SqlDbType.Int).Value = detail.Id;
            if (command.ExecuteNonQuery() == 0)
                throw new KeyNotFoundException("Không tìm thấy dòng hàng cần cập nhật.");
        });
    }

    /// <summary>Xóa dòng hàng hóa khỏi đơn.</summary>
    public void DeleteDetail(int orderId, int detailId)
    {
        const string sql = "DELETE FROM dbo.OrderDetails WHERE OrderID = @OrderID AND OrderDetailID = @OrderDetailID;";
        ExecuteForEditableOrder(orderId, (connection, transaction) =>
        {
            using var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
            command.Parameters.Add("@OrderDetailID", SqlDbType.Int).Value = detailId;
            if (command.ExecuteNonQuery() == 0)
                throw new KeyNotFoundException("Không tìm thấy dòng hàng cần xóa.");
        });
    }

    private void ExecuteForEditableOrder(int orderId, Action<SqlConnection, SqlTransaction> action) =>
        _ = ExecuteForEditableOrder(orderId, (connection, transaction) =>
        {
            action(connection, transaction);
            return true;
        });

    private T ExecuteForEditableOrder<T>(int orderId, Func<SqlConnection, SqlTransaction, T> action)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            EnsureOrderCanBeEdited(connection, transaction, orderId);
            var result = action(connection, transaction);
            transaction.Commit();
            return result;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static void EnsureOrderCanBeEdited(SqlConnection connection, SqlTransaction transaction, int orderId)
    {
        const string orderSql = "SELECT Status FROM dbo.Orders WITH (UPDLOCK, HOLDLOCK) WHERE OrderID = @OrderID;";
        using (var order = new SqlCommand(orderSql, connection, transaction))
        {
            order.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
            var status = order.ExecuteScalar() as string
                ?? throw new KeyNotFoundException($"Không tìm thấy đơn hàng có mã {orderId}.");
            if (status is not (nameof(OrderStatus.Pending) or nameof(OrderStatus.Confirmed)))
                throw new InvalidOperationException("Chỉ có thể sửa kiện hàng khi đơn đang chờ xử lý hoặc đã xác nhận.");
        }

        const string routeSql = "SELECT COUNT(1) FROM dbo.RouteStops WITH (UPDLOCK, HOLDLOCK) WHERE OrderID = @OrderID AND IsOpen = 1;";
        using var route = new SqlCommand(routeSql, connection, transaction);
        route.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        if (Convert.ToInt32(route.ExecuteScalar()) > 0)
            throw new InvalidOperationException("Đơn đang nằm trong tuyến chưa hoàn tất. Hãy hủy tuyến trước khi sửa kiện hàng hoặc hàng hóa.");
    }

}
