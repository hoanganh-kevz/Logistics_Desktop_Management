using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using System.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class DispatchRepository
{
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
        var status = (DeliveryRouteStatus)Enum.Parse(typeof(DeliveryRouteStatus), reader.GetString(1), ignoreCase: false);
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
        return (OrderStatus)Enum.Parse(typeof(OrderStatus), value, ignoreCase: false);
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
