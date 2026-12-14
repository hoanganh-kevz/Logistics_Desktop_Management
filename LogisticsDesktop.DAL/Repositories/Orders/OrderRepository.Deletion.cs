using System.Data;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class OrderRepository
{
    private static void LockOrderForDeletion(SqlConnection connection, SqlTransaction transaction, int orderId)
    {
        const string sql = "SELECT OrderID FROM dbo.Orders WITH (UPDLOCK, HOLDLOCK) WHERE OrderID = @OrderID;";
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        if (command.ExecuteScalar() is null)
            throw new KeyNotFoundException($"Không tìm thấy đơn hàng có mã {orderId}.");
    }

    private static void EnsureNoRouteHistory(SqlConnection connection, SqlTransaction transaction, int orderId)
    {
        const string sql = "SELECT COUNT(1) FROM dbo.RouteStops WITH (UPDLOCK, HOLDLOCK) WHERE OrderID = @OrderID;";
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        if (Convert.ToInt32(command.ExecuteScalar()) > 0)
            throw new InvalidOperationException(
                "Không thể xóa đơn đã có lịch sử điều phối; dữ liệu này được giữ để đối chiếu tuyến giao.");
    }

    private static void EnsureNoActivePayment(SqlConnection connection, SqlTransaction transaction, int orderId)
    {
        const string sql = """
            SELECT TOP (1) PaymentStatus FROM dbo.Payments
            WHERE OrderID = @OrderID AND PaymentStatus IN (N'Pending', N'Paid')
            ORDER BY PaymentID DESC;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        if (command.ExecuteScalar() is string)
            throw new InvalidOperationException(
                "Không thể xóa đơn đang có giao dịch MoMo chờ xử lý hoặc đã thanh toán.");
    }

    private static void DeleteStatusHistory(SqlConnection connection, SqlTransaction transaction, int orderId)
    {
        const string sql = "DELETE FROM dbo.OrderStatusHistory WHERE OrderID = @OrderID;";
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        command.ExecuteNonQuery();
    }

    private static void DeleteOrderRow(SqlConnection connection, SqlTransaction transaction, int orderId)
    {
        const string sql = "DELETE FROM dbo.Orders WHERE OrderID = @OrderID;";
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        if (command.ExecuteNonQuery() == 0)
            throw new KeyNotFoundException($"Không tìm thấy đơn hàng có mã {orderId}.");
    }
}
