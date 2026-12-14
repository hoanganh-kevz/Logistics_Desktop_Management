using System.Data;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class DispatchRepository
{
    private static void StartRouteOrder(SqlConnection connection, SqlTransaction transaction, int routeId, int orderId)
    {
        var order = LockOrder(connection, transaction, orderId);
        if (order.Status == OrderStatus.InTransit)
            return;
        if (order.Status != OrderStatus.Confirmed)
            throw new InvalidOperationException($"Đơn {order.OrderCode} không còn ở trạng thái có thể giao.");

        const string sql = "UPDATE dbo.Orders SET Status = N'InTransit' WHERE OrderID = @OrderID;";
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        command.ExecuteNonQuery();
        AddOrderStatusHistory(connection, transaction, orderId, OrderStatus.Confirmed,
            OrderStatus.InTransit, $"Tuyến giao {GetRouteCode(connection, transaction, routeId)} bắt đầu.");
    }

    private static void MarkRouteInProgress(SqlConnection connection, SqlTransaction transaction, int routeId, string actedBy)
    {
        const string sql = """
            UPDATE dbo.DeliveryRoutes
            SET Status = N'InProgress', ActualStart = SYSUTCDATETIME(), StartedBy = @StartedBy
            WHERE RouteID = @RouteID AND Status = N'Planned';
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@StartedBy", SqlDbType.NVarChar, 100).Value = actedBy;
        command.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
        if (command.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("Tuyến không còn ở trạng thái đã lên kế hoạch.");
    }

    private static void MarkRoutePackagesOutForDelivery(SqlConnection connection, SqlTransaction transaction, int routeId)
    {
        const string sql = """
            UPDATE p SET Status = N'OutForDelivery'
            FROM dbo.Packages AS p
            INNER JOIN dbo.RouteStops AS stop ON stop.OrderID = p.OrderID
            WHERE stop.RouteID = @RouteID AND stop.IsOpen = 1
              AND p.Status NOT IN (N'Delivered', N'Returning', N'Returned', N'Lost', N'Damaged');
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
        command.ExecuteNonQuery();
    }

    private static int GetPendingStopSequence(SqlConnection connection, SqlTransaction transaction, int routeId, int stopId)
    {
        const string sql = """
            SELECT Status, SequenceNumber FROM dbo.RouteStops WITH (UPDLOCK, HOLDLOCK)
            WHERE RouteStopID = @StopID AND RouteID = @RouteID;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@StopID", SqlDbType.Int).Value = stopId;
        command.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
        using var reader = command.ExecuteReader();
        if (!reader.Read())
            throw new KeyNotFoundException($"Không tìm thấy điểm giao có mã {stopId}.");
        var status = reader.GetString(0);
        var sequence = reader.GetInt32(1);
        if (status != nameof(DeliveryStopStatus.Pending))
            throw new InvalidOperationException("Chỉ điểm giao đang chờ mới có thể bắt đầu.");
        return sequence;
    }

    private static void EnsureNoStopInProgress(SqlConnection connection, SqlTransaction transaction, int routeId)
    {
        const string sql = """
            SELECT COUNT(1) FROM dbo.RouteStops WITH (UPDLOCK, HOLDLOCK)
            WHERE RouteID = @RouteID AND Status = N'InProgress';
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
        if (Convert.ToInt32(command.ExecuteScalar()) > 0)
            throw new InvalidOperationException("Hãy hoàn tất điểm giao đang thực hiện trước.");
    }

    private static void EnsureNextStopSequence(SqlConnection connection, SqlTransaction transaction, int routeId, int sequence)
    {
        const string sql = """
            SELECT MIN(SequenceNumber) FROM dbo.RouteStops WITH (UPDLOCK, HOLDLOCK)
            WHERE RouteID = @RouteID AND Status = N'Pending';
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
        var next = command.ExecuteScalar();
        if (next is null or DBNull || Convert.ToInt32(next) != sequence)
            throw new InvalidOperationException("Hãy bắt đầu điểm giao tiếp theo theo đúng thứ tự tuyến.");
    }

    private static void MarkStopInProgress(SqlConnection connection, SqlTransaction transaction, int stopId, string actedBy)
    {
        const string sql = """
            UPDATE dbo.RouteStops
            SET Status = N'InProgress', StartedAt = SYSUTCDATETIME(), StartedBy = @StartedBy
            WHERE RouteStopID = @StopID AND Status = N'Pending';
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@StartedBy", SqlDbType.NVarChar, 100).Value = actedBy;
        command.Parameters.Add("@StopID", SqlDbType.Int).Value = stopId;
        if (command.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("Điểm giao đã được cập nhật bởi thao tác khác.");
    }
}
