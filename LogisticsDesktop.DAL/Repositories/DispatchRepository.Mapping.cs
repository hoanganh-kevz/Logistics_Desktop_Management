using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class DispatchRepository
{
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

            const string stopSql = """
                SELECT Status FROM dbo.RouteStops WITH (UPDLOCK, HOLDLOCK)
                WHERE RouteStopID = @StopID AND RouteID = @RouteID;
                """;
            using (var stop = new SqlCommand(stopSql, connection, transaction))
            {
                stop.Parameters.Add("@StopID", SqlDbType.Int).Value = stopId;
                stop.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
                using var reader = stop.ExecuteReader();
                if (!reader.Read()) throw new KeyNotFoundException($"Không tìm thấy điểm giao có mã {stopId}.");
                if (reader.GetString(0) != nameof(DeliveryStopStatus.InProgress))
                    throw new InvalidOperationException("Chỉ điểm giao đang thực hiện mới có thể chốt kết quả.");
            }

            if (outcome == DeliveryStopStatus.Delivered)
            {
                if (currentOrderStatus != OrderStatus.InTransit)
                    throw new InvalidOperationException("Đơn không còn ở trạng thái đang giao nên không thể xác nhận đã giao.");

                const string deliveredSql = "UPDATE dbo.Orders SET Status = N'Delivered' WHERE OrderID = @OrderID;";
                using (var delivered = new SqlCommand(deliveredSql, connection, transaction))
                {
                    delivered.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
                    delivered.ExecuteNonQuery();
                }
                AddOrderStatusHistory(connection, transaction, orderId, OrderStatus.InTransit,
                    OrderStatus.Delivered, note.Length == 0 ? "Đã giao tại điểm giao của tuyến." : note);

                const string packageSql = """
                    UPDATE dbo.Packages
                    SET Status = N'Delivered'
                    WHERE OrderID = @OrderID
                      AND Status NOT IN (N'Delivered', N'Returning', N'Returned', N'Lost', N'Damaged');
                    """;
                using var packages = new SqlCommand(packageSql, connection, transaction);
                packages.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
                packages.ExecuteNonQuery();
            }
            else if (outcome == DeliveryStopStatus.Failed)
            {
                if (currentOrderStatus != OrderStatus.InTransit)
                    throw new InvalidOperationException("Đơn không còn ở trạng thái đang giao nên không thể ghi nhận giao thất bại.");

                const string failedPackageSql = """
                    UPDATE dbo.Packages
                    SET Status = N'DeliveryFailed'
                    WHERE OrderID = @OrderID AND Status = N'OutForDelivery';
                    """;
                using var failedPackages = new SqlCommand(failedPackageSql, connection, transaction);
                failedPackages.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
                failedPackages.ExecuteNonQuery();
            }
            else
            {
                throw new InvalidOperationException("Kết quả điểm giao không hợp lệ.");
            }

            const string updateStopSql = """
                UPDATE dbo.RouteStops
                SET Status = @Status, IsOpen = 0, CompletedAt = SYSUTCDATETIME(),
                    CompletedBy = @CompletedBy, Note = @Note
                WHERE RouteStopID = @StopID AND Status = N'InProgress';
                """;
            using (var updateStop = new SqlCommand(updateStopSql, connection, transaction))
            {
                updateStop.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = outcome.ToString();
                updateStop.Parameters.Add("@CompletedBy", SqlDbType.NVarChar, 100).Value = actedBy;
                updateStop.Parameters.Add("@Note", SqlDbType.NVarChar, 500).Value = note;
                updateStop.Parameters.Add("@StopID", SqlDbType.Int).Value = stopId;
                if (updateStop.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException("Điểm giao đã được cập nhật bởi thao tác khác.");
            }

            const string openStopsSql = """
                SELECT COUNT(1) FROM dbo.RouteStops WITH (UPDLOCK, HOLDLOCK)
                WHERE RouteID = @RouteID AND IsOpen = 1;
                """;
            using (var openStops = new SqlCommand(openStopsSql, connection, transaction))
            {
                openStops.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
                if (Convert.ToInt32(openStops.ExecuteScalar()) == 0)
                {
                    const string finishRouteSql = """
                        UPDATE dbo.DeliveryRoutes
                        SET Status = N'Completed', CompletedAt = SYSUTCDATETIME(), CompletedBy = @CompletedBy
                        WHERE RouteID = @RouteID AND Status = N'InProgress';
                        """;
                    using var finishRoute = new SqlCommand(finishRouteSql, connection, transaction);
                    finishRoute.Parameters.Add("@CompletedBy", SqlDbType.NVarChar, 100).Value = actedBy;
                    finishRoute.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
                    finishRoute.ExecuteNonQuery();
                }
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void CancelRoute(int routeId, string cancelledBy, string note)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            LockAssignment(connection, transaction, LookupAssignmentId(connection, transaction, routeId));
            LockRoute(connection, transaction, routeId, DeliveryRouteStatus.Planned);

            const string detachOrdersSql = """
                UPDATE o
                SET DriverID = NULL
                FROM dbo.Orders AS o
                INNER JOIN dbo.RouteStops AS stop ON stop.OrderID = o.OrderID
                INNER JOIN dbo.DeliveryRoutes AS route ON route.RouteID = stop.RouteID
                INNER JOIN dbo.DriverVehicleAssignments AS assignment ON assignment.AssignmentID = route.AssignmentID
                WHERE stop.RouteID = @RouteID AND stop.IsOpen = 1
                  AND o.DriverID = assignment.DriverID;
                """;
            using (var detachOrders = new SqlCommand(detachOrdersSql, connection, transaction))
            {
                detachOrders.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
                detachOrders.ExecuteNonQuery();
            }

            const string stopSql = """
                UPDATE dbo.RouteStops
                SET Status = N'Cancelled', IsOpen = 0, CompletedAt = SYSUTCDATETIME(),
                    CompletedBy = @CancelledBy, Note = @Note
                WHERE RouteID = @RouteID AND IsOpen = 1;
                """;
            using (var stop = new SqlCommand(stopSql, connection, transaction))
            {
                stop.Parameters.Add("@CancelledBy", SqlDbType.NVarChar, 100).Value = cancelledBy;
                stop.Parameters.Add("@Note", SqlDbType.NVarChar, 500).Value = note;
                stop.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
                stop.ExecuteNonQuery();
            }

            const string routeSql = """
                UPDATE dbo.DeliveryRoutes
                SET Status = N'Cancelled', CancelledAt = SYSUTCDATETIME(),
                    CancelledBy = @CancelledBy, CancellationNote = @Note
                WHERE RouteID = @RouteID AND Status = N'Planned';
                """;
            using var route = new SqlCommand(routeSql, connection, transaction);
            route.Parameters.Add("@CancelledBy", SqlDbType.NVarChar, 100).Value = cancelledBy;
            route.Parameters.Add("@Note", SqlDbType.NVarChar, 500).Value = note;
            route.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
            if (route.ExecuteNonQuery() == 0)
                throw new InvalidOperationException("Chỉ tuyến đã lên kế hoạch mới được hủy.");

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

}
