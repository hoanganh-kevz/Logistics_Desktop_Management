using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed class DispatchRepository : IDispatchRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public DispatchRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public IReadOnlyList<DispatchOrderCandidate> GetDispatchableOrders(string? keyword = null)
    {
        const string sql = """
            SELECT o.OrderID, o.OrderCode, c.CustomerName, o.RecipientName, o.RecipientPhone,
                   o.DeliveryAddress, COALESCE(packageWeight.ActualWeightKg, o.WeightKg),
                   o.Status, o.DriverID, COALESCE(d.FullName, N'')
            FROM dbo.Orders AS o
            INNER JOIN dbo.Customers AS c ON c.CustomerID = o.CustomerID
            LEFT JOIN dbo.Drivers AS d ON d.DriverID = o.DriverID
            OUTER APPLY
            (
                SELECT SUM(pck.ActualWeightKg) AS ActualWeightKg
                FROM dbo.Packages AS pck
                WHERE pck.OrderID = o.OrderID
            ) AS packageWeight
            WHERE o.Status IN (N'Pending', N'Confirmed', N'InTransit')
              AND NOT EXISTS
              (
                  SELECT 1 FROM dbo.RouteStops AS stop
                  WHERE stop.OrderID = o.OrderID AND stop.IsOpen = 1
              )
              AND (@Keyword = N'' OR o.OrderCode LIKE @Pattern OR c.CustomerName LIKE @Pattern
                   OR o.RecipientName LIKE @Pattern OR o.RecipientPhone LIKE @Pattern
                   OR o.DeliveryAddress LIKE @Pattern)
            ORDER BY o.OrderDate, o.OrderID;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        AddKeyword(command, keyword);
        connection.Open();

        using var reader = command.ExecuteReader();
        var result = new List<DispatchOrderCandidate>();
        while (reader.Read())
        {
            result.Add(new DispatchOrderCandidate
            {
                Id = reader.GetInt32(0),
                OrderCode = reader.GetString(1),
                CustomerName = reader.GetString(2),
                RecipientName = reader.GetString(3),
                RecipientPhone = reader.GetString(4),
                DeliveryAddress = reader.GetString(5),
                WeightKg = reader.IsDBNull(6) ? null : reader.GetDecimal(6),
                Status = Enum.Parse<OrderStatus>(reader.GetString(7), ignoreCase: false),
                DriverId = reader.IsDBNull(8) ? null : reader.GetInt32(8),
                DriverName = reader.GetString(9)
            });
        }

        return result.AsReadOnly();
    }

    public IReadOnlyList<DeliveryRoute> GetRoutes(int? driverId = null)
    {
        const string sql = """
            SELECT r.RouteID, r.RouteCode, a.AssignmentID, a.DriverID, d.FullName,
                   a.VehicleID, v.VehicleCode, v.LicensePlate, r.PlannedStart,
                   r.ActualStart, r.CompletedAt, r.CancelledAt, r.Status,
                   r.CreatedBy, COALESCE(r.StartedBy, N''), COALESCE(r.CompletedBy, N''),
                   COALESCE(r.CancelledBy, N''), COALESCE(r.CancellationNote, N''), r.Notes,
                   COUNT(stop.RouteStopID) AS StopCount,
                   COALESCE(SUM(CASE WHEN stop.Status = N'Delivered' THEN 1 ELSE 0 END), 0) AS DeliveredCount
            FROM dbo.DeliveryRoutes AS r
            INNER JOIN dbo.DriverVehicleAssignments AS a ON a.AssignmentID = r.AssignmentID
            INNER JOIN dbo.Drivers AS d ON d.DriverID = a.DriverID
            INNER JOIN dbo.Vehicles AS v ON v.VehicleID = a.VehicleID
            LEFT JOIN dbo.RouteStops AS stop ON stop.RouteID = r.RouteID
            WHERE @DriverID IS NULL OR a.DriverID = @DriverID
            GROUP BY r.RouteID, r.RouteCode, a.AssignmentID, a.DriverID, d.FullName,
                     a.VehicleID, v.VehicleCode, v.LicensePlate, r.PlannedStart,
                     r.ActualStart, r.CompletedAt, r.CancelledAt, r.Status, r.CreatedBy,
                     r.StartedBy, r.CompletedBy, r.CancelledBy, r.CancellationNote, r.Notes
            ORDER BY r.PlannedStart DESC, r.RouteID DESC;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@DriverID", SqlDbType.Int).Value = (object?)driverId ?? DBNull.Value;
        connection.Open();

        using var reader = command.ExecuteReader();
        var result = new List<DeliveryRoute>();
        while (reader.Read()) result.Add(MapRoute(reader));
        return result.AsReadOnly();
    }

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

    private static DeliveryRoute MapRoute(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Code = reader.GetString(1),
        AssignmentId = reader.GetInt32(2),
        DriverId = reader.GetInt32(3),
        DriverName = reader.GetString(4),
        VehicleId = reader.GetInt32(5),
        VehicleCode = reader.GetString(6),
        LicensePlate = reader.GetString(7),
        PlannedStart = reader.GetDateTime(8),
        ActualStart = reader.IsDBNull(9) ? null : reader.GetDateTime(9),
        CompletedAt = reader.IsDBNull(10) ? null : reader.GetDateTime(10),
        CancelledAt = reader.IsDBNull(11) ? null : reader.GetDateTime(11),
        Status = Enum.Parse<DeliveryRouteStatus>(reader.GetString(12), ignoreCase: false),
        CreatedBy = reader.GetString(13),
        StartedBy = reader.GetString(14),
        CompletedBy = reader.GetString(15),
        CancelledBy = reader.GetString(16),
        CancellationNote = reader.GetString(17),
        Notes = reader.GetString(18),
        StopCount = reader.GetInt32(19),
        DeliveredCount = reader.GetInt32(20)
    };

    private static DispatchOrderCandidate LockOrder(SqlConnection connection, SqlTransaction transaction, int orderId)
    {
        const string sql = """
            SELECT o.OrderCode, o.Status, COALESCE(packageWeight.ActualWeightKg, o.WeightKg)
            FROM dbo.Orders AS o WITH (UPDLOCK, HOLDLOCK)
            OUTER APPLY
            (
                SELECT SUM(pck.ActualWeightKg) AS ActualWeightKg
                FROM dbo.Packages AS pck
                WHERE pck.OrderID = o.OrderID
            ) AS packageWeight
            WHERE o.OrderID = @OrderID;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        using var reader = command.ExecuteReader();
        if (!reader.Read()) throw new KeyNotFoundException($"Không tìm thấy đơn hàng có mã {orderId}.");
        return new DispatchOrderCandidate
        {
            Id = orderId,
            OrderCode = reader.GetString(0),
            Status = Enum.Parse<OrderStatus>(reader.GetString(1), ignoreCase: false),
            WeightKg = reader.IsDBNull(2) ? null : reader.GetDecimal(2)
        };
    }

    private static List<int> GetOpenRouteOrderIds(
        SqlConnection connection, SqlTransaction transaction, int routeId)
    {
        const string sql = """
            SELECT OrderID
            FROM dbo.RouteStops WITH (READUNCOMMITTED)
            WHERE RouteID = @RouteID AND IsOpen = 1
            ORDER BY SequenceNumber;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
        using var reader = command.ExecuteReader();
        var result = new List<int>();
        while (reader.Read())
            result.Add(reader.GetInt32(0));
        return result;
    }

    private static int LookupAssignmentId(SqlConnection connection, SqlTransaction transaction, int routeId)
    {
        const string sql = "SELECT AssignmentID FROM dbo.DeliveryRoutes WITH (READUNCOMMITTED) WHERE RouteID = @RouteID;";
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
        var value = command.ExecuteScalar();
        if (value is null or DBNull) throw new KeyNotFoundException($"Không tìm thấy tuyến có mã {routeId}.");
        return Convert.ToInt32(value);
    }

    private static void EnsureAssignmentStillActive(SqlConnection connection, SqlTransaction transaction, int assignmentId)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM dbo.DriverVehicleAssignments AS a WITH (UPDLOCK, HOLDLOCK)
            INNER JOIN dbo.Drivers AS d ON d.DriverID = a.DriverID
            INNER JOIN dbo.Vehicles AS v ON v.VehicleID = a.VehicleID
            WHERE a.AssignmentID = @AssignmentID AND a.ReleasedAt IS NULL
              AND d.IsActive = 1 AND v.Status = N'Available';
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@AssignmentID", SqlDbType.Int).Value = assignmentId;
        if (Convert.ToInt32(command.ExecuteScalar()) == 0)
            throw new InvalidOperationException("Không thể khởi hành vì phân công xe không còn hiệu lực.");
    }

    private static void LockAssignment(SqlConnection connection, SqlTransaction transaction, int assignmentId)
    {
        const string sql = "SELECT AssignmentID FROM dbo.DriverVehicleAssignments WITH (UPDLOCK, HOLDLOCK) WHERE AssignmentID = @AssignmentID;";
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@AssignmentID", SqlDbType.Int).Value = assignmentId;
        if (command.ExecuteScalar() is null)
            throw new KeyNotFoundException($"Không tìm thấy phân công xe có mã {assignmentId}.");
    }

    private static int LockRoute(
        SqlConnection connection, SqlTransaction transaction, int routeId, DeliveryRouteStatus requiredStatus)
    {
        const string sql = """
            SELECT a.DriverID, r.Status
            FROM dbo.DeliveryRoutes AS r WITH (UPDLOCK, HOLDLOCK)
            INNER JOIN dbo.DriverVehicleAssignments AS a ON a.AssignmentID = r.AssignmentID
            WHERE r.RouteID = @RouteID;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
        using var reader = command.ExecuteReader();
        if (!reader.Read()) throw new KeyNotFoundException($"Không tìm thấy tuyến có mã {routeId}.");
        var routeDriverId = reader.GetInt32(0);
        var status = Enum.Parse<DeliveryRouteStatus>(reader.GetString(1), ignoreCase: false);
        if (status != requiredStatus)
            throw new InvalidOperationException($"Tuyến đang ở trạng thái {status}; thao tác yêu cầu trạng thái {requiredStatus}.");
        return routeDriverId;
    }

    private static int LookupRouteId(SqlConnection connection, SqlTransaction transaction, int stopId)
    {
        const string sql = "SELECT RouteID FROM dbo.RouteStops WITH (READUNCOMMITTED) WHERE RouteStopID = @StopID;";
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@StopID", SqlDbType.Int).Value = stopId;
        var value = command.ExecuteScalar();
        if (value is null or DBNull) throw new KeyNotFoundException($"Không tìm thấy điểm giao có mã {stopId}.");
        return Convert.ToInt32(value);
    }

    private static int LookupStopOrderId(
        SqlConnection connection, SqlTransaction transaction, int routeId, int stopId)
    {
        const string sql = "SELECT OrderID FROM dbo.RouteStops WITH (READUNCOMMITTED) WHERE RouteID = @RouteID AND RouteStopID = @StopID;";
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
        command.Parameters.Add("@StopID", SqlDbType.Int).Value = stopId;
        var value = command.ExecuteScalar();
        if (value is null or DBNull) throw new KeyNotFoundException($"Không tìm thấy điểm giao có mã {stopId}.");
        return Convert.ToInt32(value);
    }

    private static void EnsureDriverScope(int routeDriverId, int? requestingDriverId)
    {
        if (requestingDriverId.HasValue && requestingDriverId.Value != routeDriverId)
            throw new UnauthorizedAccessException("Tài xế chỉ được cập nhật tuyến được phân công cho mình.");
    }

    private static OrderStatus LockOrderStatus(SqlConnection connection, SqlTransaction transaction, int orderId)
    {
        const string sql = "SELECT Status FROM dbo.Orders WITH (UPDLOCK, HOLDLOCK) WHERE OrderID = @OrderID;";
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        var value = command.ExecuteScalar() as string
            ?? throw new KeyNotFoundException($"Không tìm thấy đơn hàng có mã {orderId}.");
        return Enum.Parse<OrderStatus>(value, ignoreCase: false);
    }

    private static string GetRouteCode(SqlConnection connection, SqlTransaction transaction, int routeId)
    {
        using var command = new SqlCommand("SELECT RouteCode FROM dbo.DeliveryRoutes WHERE RouteID = @RouteID;", connection, transaction);
        command.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
        return Convert.ToString(command.ExecuteScalar()) ?? string.Empty;
    }

    private static void AddOrderStatusHistory(
        SqlConnection connection, SqlTransaction transaction, int orderId,
        OrderStatus previousStatus, OrderStatus newStatus, string note)
    {
        const string sql = """
            INSERT INTO dbo.OrderStatusHistory (OrderID, PreviousStatus, NewStatus, ChangedAt, Note)
            VALUES (@OrderID, @PreviousStatus, @NewStatus, SYSUTCDATETIME(), @Note);
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        command.Parameters.Add("@PreviousStatus", SqlDbType.NVarChar, 20).Value = previousStatus.ToString();
        command.Parameters.Add("@NewStatus", SqlDbType.NVarChar, 20).Value = newStatus.ToString();
        command.Parameters.Add("@Note", SqlDbType.NVarChar, 500).Value = note;
        command.ExecuteNonQuery();
    }

    private static void AddKeyword(SqlCommand command, string? keyword)
    {
        var value = keyword?.Trim() ?? string.Empty;
        command.Parameters.Add("@Keyword", SqlDbType.NVarChar, 4000).Value = value;
        command.Parameters.Add("@Pattern", SqlDbType.NVarChar, 4000).Value = $"%{value}%";
    }
}
