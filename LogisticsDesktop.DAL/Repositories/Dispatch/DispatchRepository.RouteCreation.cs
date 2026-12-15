using System.Data;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class DispatchRepository
{
    /// <summary>Khóa phân công và kiểm tra xe, tài xế còn sẵn sàng trong giao dịch.</summary>
    private static (int DriverId, decimal CapacityKg) GetReadyAssignment(
        SqlConnection connection, SqlTransaction transaction, int assignmentId)
    {
        const string sql = """
            SELECT a.DriverID, v.CapacityKg
            FROM dbo.DriverVehicleAssignments AS a WITH (UPDLOCK, HOLDLOCK)
            INNER JOIN dbo.Drivers AS d WITH (UPDLOCK, HOLDLOCK) ON d.DriverID = a.DriverID
            INNER JOIN dbo.Vehicles AS v WITH (UPDLOCK, HOLDLOCK) ON v.VehicleID = a.VehicleID
            WHERE a.AssignmentID = @AssignmentID
              AND a.ReleasedAt IS NULL AND d.IsActive = 1 AND v.Status = N'Available';
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@AssignmentID", SqlDbType.Int).Value = assignmentId;
        using var reader = command.ExecuteReader();
        if (!reader.Read())
            throw new InvalidOperationException("Phân công xe không còn hiệu lực hoặc xe/tài xế không sẵn sàng.");
        return (reader.GetInt32(0), reader.GetDecimal(1));
    }

    private static int InsertRoute(SqlConnection connection, SqlTransaction transaction, DeliveryRoute route)
    {
        const string sql = """
            INSERT INTO dbo.DeliveryRoutes (RouteCode, AssignmentID, PlannedStart, Status, CreatedBy, Notes)
            OUTPUT INSERTED.RouteID
            VALUES (@RouteCode, @AssignmentID, @PlannedStart, N'Planned', @CreatedBy, @Notes);
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@RouteCode", SqlDbType.NVarChar, 40).Value = route.Code;
        command.Parameters.Add("@AssignmentID", SqlDbType.Int).Value = route.AssignmentId;
        command.Parameters.Add("@PlannedStart", SqlDbType.DateTime2).Value = route.PlannedStart;
        command.Parameters.Add("@CreatedBy", SqlDbType.NVarChar, 100).Value = route.CreatedBy;
        command.Parameters.Add("@Notes", SqlDbType.NVarChar, 500).Value = route.Notes;
        return Convert.ToInt32(command.ExecuteScalar());
    }

    /// <summary>Kiểm tra trạng thái và tải trọng, gán tài xế rồi thêm điểm giao vào tuyến.</summary>
    private static decimal AddRouteStop(SqlConnection connection, SqlTransaction transaction,
        DeliveryRoute route, int routeId, int orderId, int sequenceNumber, int driverId,
        decimal weightKg, decimal capacityKg)
    {
        var order = LockOrder(connection, transaction, orderId);
        if (order.Status is not (OrderStatus.Pending or OrderStatus.Confirmed or OrderStatus.InTransit))
            throw new InvalidOperationException($"Đơn {order.OrderCode} đã giao hoặc đã hủy, không thể đưa vào tuyến.");
        if (order.WeightKg is not > 0)
            throw new InvalidOperationException($"Đơn {order.OrderCode} chưa có trọng lượng hợp lệ để kiểm tra tải trọng xe.");

        weightKg += order.WeightKg.Value;
        if (weightKg > capacityKg)
            throw new InvalidOperationException(
                $"Tổng trọng lượng tuyến ({weightKg:N2} kg) vượt tải trọng xe ({capacityKg:N2} kg).");

        EnsureOrderHasNoOpenRoute(connection, transaction, orderId, order.OrderCode);
        AssignOrderToDriver(connection, transaction, orderId, driverId);
        if (order.Status == OrderStatus.Pending)
            AddOrderStatusHistory(connection, transaction, orderId, OrderStatus.Pending,
                OrderStatus.Confirmed, $"Xác nhận và đưa vào tuyến {route.Code}.");
        InsertRouteStop(connection, transaction, routeId, orderId, sequenceNumber);
        return weightKg;
    }

    /// <summary>Chặn một đơn xuất hiện đồng thời trên hai tuyến còn mở.</summary>
    private static void EnsureOrderHasNoOpenRoute(
        SqlConnection connection, SqlTransaction transaction, int orderId, string orderCode)
    {
        const string sql = """
            SELECT COUNT(1) FROM dbo.RouteStops WITH (UPDLOCK, HOLDLOCK)
            WHERE OrderID = @OrderID AND IsOpen = 1;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        if (Convert.ToInt32(command.ExecuteScalar()) > 0)
            throw new InvalidOperationException($"Đơn {orderCode} đã nằm trong một tuyến chưa hoàn tất.");
    }

    private static void AssignOrderToDriver(
        SqlConnection connection, SqlTransaction transaction, int orderId, int driverId)
    {
        const string sql = """
            UPDATE dbo.Orders SET DriverID = @DriverID,
                Status = CASE WHEN Status = N'Pending' THEN N'Confirmed' ELSE Status END
            WHERE OrderID = @OrderID;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@DriverID", SqlDbType.Int).Value = driverId;
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        command.ExecuteNonQuery();
    }

    private static void InsertRouteStop(
        SqlConnection connection, SqlTransaction transaction, int routeId, int orderId, int sequenceNumber)
    {
        const string sql = """
            INSERT INTO dbo.RouteStops (RouteID, OrderID, SequenceNumber, Status, IsOpen)
            VALUES (@RouteID, @OrderID, @SequenceNumber, N'Pending', 1);
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        command.Parameters.Add("@SequenceNumber", SqlDbType.Int).Value = sequenceNumber;
        command.ExecuteNonQuery();
    }
}
