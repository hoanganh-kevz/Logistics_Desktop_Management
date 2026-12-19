using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using System.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class DispatchRepository
{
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
        Status = (DeliveryRouteStatus)Enum.Parse(typeof(DeliveryRouteStatus), reader.GetString(12), ignoreCase: false),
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
            Status = (OrderStatus)Enum.Parse(typeof(OrderStatus), reader.GetString(1), ignoreCase: false),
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

}
