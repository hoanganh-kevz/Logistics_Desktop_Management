using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class DispatchRepository
{
    public IReadOnlyList<DeliveryRouteStop> GetStops(int routeId, int? driverId = null)
    {
        const string sql = """
            SELECT stop.RouteStopID, stop.RouteID, stop.OrderID, o.OrderCode, c.CustomerName,
                   o.RecipientName, o.RecipientPhone, o.DeliveryAddress, stop.SequenceNumber,
                   stop.Status, stop.StartedAt, stop.CompletedAt, COALESCE(stop.StartedBy, N''),
                   COALESCE(stop.CompletedBy, N''), stop.Note
            FROM dbo.RouteStops AS stop
            INNER JOIN dbo.DeliveryRoutes AS r ON r.RouteID = stop.RouteID
            INNER JOIN dbo.DriverVehicleAssignments AS a ON a.AssignmentID = r.AssignmentID
            INNER JOIN dbo.Orders AS o ON o.OrderID = stop.OrderID
            INNER JOIN dbo.Customers AS c ON c.CustomerID = o.CustomerID
            WHERE stop.RouteID = @RouteID
              AND (@DriverID IS NULL OR a.DriverID = @DriverID)
            ORDER BY stop.SequenceNumber;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
        command.Parameters.Add("@DriverID", SqlDbType.Int).Value = (object?)driverId ?? DBNull.Value;
        connection.Open();

        using var reader = command.ExecuteReader();
        var result = new List<DeliveryRouteStop>();
        while (reader.Read())
        {
            result.Add(new DeliveryRouteStop
            {
                Id = reader.GetInt32(0),
                RouteId = reader.GetInt32(1),
                OrderId = reader.GetInt32(2),
                OrderCode = reader.GetString(3),
                CustomerName = reader.GetString(4),
                RecipientName = reader.GetString(5),
                RecipientPhone = reader.GetString(6),
                DeliveryAddress = reader.GetString(7),
                SequenceNumber = reader.GetInt32(8),
                Status = Enum.Parse<DeliveryStopStatus>(reader.GetString(9), ignoreCase: false),
                StartedAt = reader.IsDBNull(10) ? null : reader.GetDateTime(10),
                CompletedAt = reader.IsDBNull(11) ? null : reader.GetDateTime(11),
                StartedBy = reader.GetString(12),
                CompletedBy = reader.GetString(13),
                Note = reader.GetString(14)
            });
        }

        return result.AsReadOnly();
    }

    public int CreateRoute(DeliveryRoute route, IReadOnlyList<int> orderIds)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            const string assignmentSql = """
                SELECT a.DriverID, v.CapacityKg
                FROM dbo.DriverVehicleAssignments AS a WITH (UPDLOCK, HOLDLOCK)
                INNER JOIN dbo.Drivers AS d WITH (UPDLOCK, HOLDLOCK) ON d.DriverID = a.DriverID
                INNER JOIN dbo.Vehicles AS v WITH (UPDLOCK, HOLDLOCK) ON v.VehicleID = a.VehicleID
                WHERE a.AssignmentID = @AssignmentID
                  AND a.ReleasedAt IS NULL AND d.IsActive = 1 AND v.Status = N'Available';
                """;
            int driverId;
            decimal vehicleCapacityKg;
            using (var assignment = new SqlCommand(assignmentSql, connection, transaction))
            {
                assignment.Parameters.Add("@AssignmentID", SqlDbType.Int).Value = route.AssignmentId;
                using var reader = assignment.ExecuteReader();
                if (!reader.Read())
                    throw new InvalidOperationException("Phân công xe không còn hiệu lực hoặc xe/tài xế không sẵn sàng.");
                driverId = reader.GetInt32(0);
                vehicleCapacityKg = reader.GetDecimal(1);
            }

            const string insertRouteSql = """
                INSERT INTO dbo.DeliveryRoutes (RouteCode, AssignmentID, PlannedStart, Status, CreatedBy, Notes)
                OUTPUT INSERTED.RouteID
                VALUES (@RouteCode, @AssignmentID, @PlannedStart, N'Planned', @CreatedBy, @Notes);
                """;
            int routeId;
            using (var insertRoute = new SqlCommand(insertRouteSql, connection, transaction))
            {
                insertRoute.Parameters.Add("@RouteCode", SqlDbType.NVarChar, 40).Value = route.Code;
                insertRoute.Parameters.Add("@AssignmentID", SqlDbType.Int).Value = route.AssignmentId;
                insertRoute.Parameters.Add("@PlannedStart", SqlDbType.DateTime2).Value = route.PlannedStart;
                insertRoute.Parameters.Add("@CreatedBy", SqlDbType.NVarChar, 100).Value = route.CreatedBy;
                insertRoute.Parameters.Add("@Notes", SqlDbType.NVarChar, 500).Value = route.Notes;
                routeId = Convert.ToInt32(insertRoute.ExecuteScalar());
            }

            decimal routeWeightKg = 0;
            for (var index = 0; index < orderIds.Count; index++)
            {
                var orderId = orderIds[index];
                var order = LockOrder(connection, transaction, orderId);
                if (order.Status is not (OrderStatus.Pending or OrderStatus.Confirmed or OrderStatus.InTransit))
                    throw new InvalidOperationException($"Đơn {order.OrderCode} đã giao hoặc đã hủy, không thể đưa vào tuyến.");
                if (order.WeightKg is not > 0)
                    throw new InvalidOperationException($"Đơn {order.OrderCode} chưa có trọng lượng hợp lệ để kiểm tra tải trọng xe.");

                routeWeightKg += order.WeightKg.Value;
                if (routeWeightKg > vehicleCapacityKg)
                    throw new InvalidOperationException(
                        $"Tổng trọng lượng tuyến ({routeWeightKg:N2} kg) vượt tải trọng xe ({vehicleCapacityKg:N2} kg).");

                const string openRouteSql = """
                    SELECT COUNT(1) FROM dbo.RouteStops WITH (UPDLOCK, HOLDLOCK)
                    WHERE OrderID = @OrderID AND IsOpen = 1;
                    """;
                using (var openRoute = new SqlCommand(openRouteSql, connection, transaction))
                {
                    openRoute.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
                    if (Convert.ToInt32(openRoute.ExecuteScalar()) > 0)
                        throw new InvalidOperationException($"Đơn {order.OrderCode} đã nằm trong một tuyến chưa hoàn tất.");
                }

                const string updateOrderSql = """
                    UPDATE dbo.Orders
                    SET DriverID = @DriverID,
                        Status = CASE WHEN Status = N'Pending' THEN N'Confirmed' ELSE Status END
                    WHERE OrderID = @OrderID;
                    """;
                using (var updateOrder = new SqlCommand(updateOrderSql, connection, transaction))
                {
                    updateOrder.Parameters.Add("@DriverID", SqlDbType.Int).Value = driverId;
                    updateOrder.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
                    updateOrder.ExecuteNonQuery();
                }

                if (order.Status == OrderStatus.Pending)
                    AddOrderStatusHistory(connection, transaction, orderId, OrderStatus.Pending,
                        OrderStatus.Confirmed, $"Xác nhận và đưa vào tuyến {route.Code}.");

                const string insertStopSql = """
                    INSERT INTO dbo.RouteStops (RouteID, OrderID, SequenceNumber, Status, IsOpen)
                    VALUES (@RouteID, @OrderID, @SequenceNumber, N'Pending', 1);
                    """;
                using var insertStop = new SqlCommand(insertStopSql, connection, transaction);
                insertStop.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
                insertStop.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
                insertStop.Parameters.Add("@SequenceNumber", SqlDbType.Int).Value = index + 1;
                insertStop.ExecuteNonQuery();
            }

            transaction.Commit();
            return routeId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

}
