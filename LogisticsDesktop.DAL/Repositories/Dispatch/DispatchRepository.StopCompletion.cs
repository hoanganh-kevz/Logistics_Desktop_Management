using System.Data;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class DispatchRepository
{
    /// <summary>Lưu kết quả điểm giao và đồng bộ trạng thái liên quan.</summary>
    public void CompleteStop(int stopId, DeliveryStopStatus outcome, string note, string actedBy, int? driverId)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            var routeId = LookupRouteId(connection, transaction, stopId);
            LockAssignment(connection, transaction, LookupAssignmentId(connection, transaction, routeId));
            var routeDriverId = LockRoute(connection, transaction, routeId, DeliveryRouteStatus.InProgress);
            EnsureDriverScope(routeDriverId, driverId);
            var orderId = LookupStopOrderId(connection, transaction, routeId, stopId);
            var currentOrderStatus = LockOrderStatus(connection, transaction, orderId);
            EnsureStopInProgress(connection, transaction, routeId, stopId);
            ApplyDeliveryOutcome(connection, transaction, orderId, currentOrderStatus, outcome, note);
            CompleteRouteStop(connection, transaction, stopId, outcome, note, actedBy);
            FinishRouteWhenAllStopsClosed(connection, transaction, routeId, actedBy);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static void EnsureStopInProgress(SqlConnection connection, SqlTransaction transaction, int routeId, int stopId)
    {
        const string sql = """
            SELECT Status FROM dbo.RouteStops WITH (UPDLOCK, HOLDLOCK)
            WHERE RouteStopID = @StopID AND RouteID = @RouteID;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@StopID", SqlDbType.Int).Value = stopId;
        command.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
        using var reader = command.ExecuteReader();
        if (!reader.Read())
            throw new KeyNotFoundException($"Không tìm thấy điểm giao có mã {stopId}.");
        if (reader.GetString(0) != nameof(DeliveryStopStatus.InProgress))
            throw new InvalidOperationException("Chỉ điểm giao đang thực hiện mới có thể chốt kết quả.");
    }

    private static void ApplyDeliveryOutcome(SqlConnection connection, SqlTransaction transaction,
        int orderId, OrderStatus currentStatus, DeliveryStopStatus outcome, string note)
    {
        if (outcome == DeliveryStopStatus.Delivered)
        {
            if (currentStatus != OrderStatus.InTransit)
                throw new InvalidOperationException("Đơn không còn ở trạng thái đang giao nên không thể xác nhận đã giao.");
            MarkOrderDelivered(connection, transaction, orderId, note);
            MarkPackagesDelivered(connection, transaction, orderId);
            return;
        }

        if (outcome == DeliveryStopStatus.Failed)
        {
            if (currentStatus != OrderStatus.InTransit)
                throw new InvalidOperationException("Đơn không còn ở trạng thái đang giao nên không thể ghi nhận giao thất bại.");
            MarkPackagesFailed(connection, transaction, orderId);
            return;
        }

        throw new InvalidOperationException("Kết quả điểm giao không hợp lệ.");
    }

    private static void MarkOrderDelivered(SqlConnection connection, SqlTransaction transaction, int orderId, string note)
    {
        const string sql = "UPDATE dbo.Orders SET Status = N'Delivered' WHERE OrderID = @OrderID;";
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        command.ExecuteNonQuery();
        AddOrderStatusHistory(connection, transaction, orderId, OrderStatus.InTransit,
            OrderStatus.Delivered, note.Length == 0 ? "Đã giao tại điểm giao của tuyến." : note);
    }

    private static void MarkPackagesDelivered(SqlConnection connection, SqlTransaction transaction, int orderId)
    {
        const string sql = """
            UPDATE dbo.Packages SET Status = N'Delivered'
            WHERE OrderID = @OrderID
              AND Status NOT IN (N'Delivered', N'Returning', N'Returned', N'Lost', N'Damaged');
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        command.ExecuteNonQuery();
    }

    private static void MarkPackagesFailed(SqlConnection connection, SqlTransaction transaction, int orderId)
    {
        const string sql = """
            UPDATE dbo.Packages SET Status = N'DeliveryFailed'
            WHERE OrderID = @OrderID AND Status = N'OutForDelivery';
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        command.ExecuteNonQuery();
    }

    private static void CompleteRouteStop(SqlConnection connection, SqlTransaction transaction,
        int stopId, DeliveryStopStatus outcome, string note, string actedBy)
    {
        const string sql = """
            UPDATE dbo.RouteStops
            SET Status = @Status, IsOpen = 0, CompletedAt = SYSUTCDATETIME(),
                CompletedBy = @CompletedBy, Note = @Note
            WHERE RouteStopID = @StopID AND Status = N'InProgress';
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = outcome.ToString();
        command.Parameters.Add("@CompletedBy", SqlDbType.NVarChar, 100).Value = actedBy;
        command.Parameters.Add("@Note", SqlDbType.NVarChar, 500).Value = note;
        command.Parameters.Add("@StopID", SqlDbType.Int).Value = stopId;
        if (command.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("Điểm giao đã được cập nhật bởi thao tác khác.");
    }

    private static void FinishRouteWhenAllStopsClosed(
        SqlConnection connection, SqlTransaction transaction, int routeId, string actedBy)
    {
        const string countSql = """
            SELECT COUNT(1) FROM dbo.RouteStops WITH (UPDLOCK, HOLDLOCK)
            WHERE RouteID = @RouteID AND IsOpen = 1;
            """;
        using var count = new SqlCommand(countSql, connection, transaction);
        count.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
        if (Convert.ToInt32(count.ExecuteScalar()) != 0)
            return;

        const string finishSql = """
            UPDATE dbo.DeliveryRoutes
            SET Status = N'Completed', CompletedAt = SYSUTCDATETIME(), CompletedBy = @CompletedBy
            WHERE RouteID = @RouteID AND Status = N'InProgress';
            """;
        using var finish = new SqlCommand(finishSql, connection, transaction);
        finish.Parameters.Add("@CompletedBy", SqlDbType.NVarChar, 100).Value = actedBy;
        finish.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
        finish.ExecuteNonQuery();
    }
}
