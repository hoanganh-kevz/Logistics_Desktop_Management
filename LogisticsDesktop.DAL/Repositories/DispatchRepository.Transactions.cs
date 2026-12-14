using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class DispatchRepository
{
    public void StartRoute(int routeId, string actedBy, int? driverId)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            var assignmentId = LookupAssignmentId(connection, transaction, routeId);
            EnsureAssignmentStillActive(connection, transaction, assignmentId);
            var routeDriverId = LockRoute(connection, transaction, routeId, DeliveryRouteStatus.Planned);
            EnsureDriverScope(routeDriverId, driverId);

            var orderIds = GetOpenRouteOrderIds(connection, transaction, routeId);
            if (orderIds.Count == 0) throw new InvalidOperationException("Tuyến chưa có điểm giao nào.");
            foreach (var orderId in orderIds)
            {
                var order = LockOrder(connection, transaction, orderId);
                if (order.Status == OrderStatus.Confirmed)
                {
                    const string updateOrderSql = "UPDATE dbo.Orders SET Status = N'InTransit' WHERE OrderID = @OrderID;";
                    using var updateOrder = new SqlCommand(updateOrderSql, connection, transaction);
                    updateOrder.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
                    updateOrder.ExecuteNonQuery();
                    AddOrderStatusHistory(connection, transaction, orderId, OrderStatus.Confirmed,
                        OrderStatus.InTransit, $"Tuyến giao {GetRouteCode(connection, transaction, routeId)} bắt đầu.");
                }
                else if (order.Status != OrderStatus.InTransit)
                {
                    throw new InvalidOperationException($"Đơn {order.OrderCode} không còn ở trạng thái có thể giao.");
                }
            }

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

            const string packageDispatchSql = """
                UPDATE p
                SET Status = N'OutForDelivery'
                FROM dbo.Packages AS p
                INNER JOIN dbo.RouteStops AS stop ON stop.OrderID = p.OrderID
                WHERE stop.RouteID = @RouteID AND stop.IsOpen = 1
                  AND p.Status NOT IN (N'Delivered', N'Returning', N'Returned', N'Lost', N'Damaged');
                """;
            using (var packageDispatch = new SqlCommand(packageDispatchSql, connection, transaction))
            {
                packageDispatch.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
                packageDispatch.ExecuteNonQuery();
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void BeginStop(int stopId, string actedBy, int? driverId)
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

            const string stopSql = """
                SELECT Status, SequenceNumber FROM dbo.RouteStops WITH (UPDLOCK, HOLDLOCK)
                WHERE RouteStopID = @StopID AND RouteID = @RouteID;
                """;
            string status;
            int sequence;
            using (var stop = new SqlCommand(stopSql, connection, transaction))
            {
                stop.Parameters.Add("@StopID", SqlDbType.Int).Value = stopId;
                stop.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
                using var reader = stop.ExecuteReader();
                if (!reader.Read()) throw new KeyNotFoundException($"Không tìm thấy điểm giao có mã {stopId}.");
                status = reader.GetString(0);
                sequence = reader.GetInt32(1);
            }

            if (status != nameof(DeliveryStopStatus.Pending))
                throw new InvalidOperationException("Chỉ điểm giao đang chờ mới có thể bắt đầu.");

            const string activeStopSql = """
                SELECT COUNT(1) FROM dbo.RouteStops WITH (UPDLOCK, HOLDLOCK)
                WHERE RouteID = @RouteID AND Status = N'InProgress';
                """;
            using (var activeStop = new SqlCommand(activeStopSql, connection, transaction))
            {
                activeStop.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
                if (Convert.ToInt32(activeStop.ExecuteScalar()) > 0)
                    throw new InvalidOperationException("Hãy hoàn tất điểm giao đang thực hiện trước.");
            }

            const string nextStopSql = """
                SELECT MIN(SequenceNumber) FROM dbo.RouteStops WITH (UPDLOCK, HOLDLOCK)
                WHERE RouteID = @RouteID AND Status = N'Pending';
                """;
            using (var nextStop = new SqlCommand(nextStopSql, connection, transaction))
            {
                nextStop.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
                var value = nextStop.ExecuteScalar();
                if (value is null or DBNull || Convert.ToInt32(value) != sequence)
                    throw new InvalidOperationException("Hãy bắt đầu điểm giao tiếp theo theo đúng thứ tự tuyến.");
            }

            const string updateSql = """
                UPDATE dbo.RouteStops
                SET Status = N'InProgress', StartedAt = SYSUTCDATETIME(), StartedBy = @StartedBy
                WHERE RouteStopID = @StopID AND Status = N'Pending';
                """;
            using var update = new SqlCommand(updateSql, connection, transaction);
            update.Parameters.Add("@StartedBy", SqlDbType.NVarChar, 100).Value = actedBy;
            update.Parameters.Add("@StopID", SqlDbType.Int).Value = stopId;
            if (update.ExecuteNonQuery() == 0)
                throw new InvalidOperationException("Điểm giao đã được cập nhật bởi thao tác khác.");

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

}
