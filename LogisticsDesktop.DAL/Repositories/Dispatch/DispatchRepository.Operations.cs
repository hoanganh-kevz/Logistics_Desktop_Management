using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using System.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class DispatchRepository
{
    /// <summary>Lấy các điểm giao của tuyến; giới hạn theo tài xế nếu có.</summary>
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
                Status = (DeliveryStopStatus)Enum.Parse(typeof(DeliveryStopStatus), reader.GetString(9), ignoreCase: false),
                StartedAt = reader.IsDBNull(10) ? null : reader.GetDateTime(10),
                CompletedAt = reader.IsDBNull(11) ? null : reader.GetDateTime(11),
                StartedBy = reader.GetString(12),
                CompletedBy = reader.GetString(13),
                Note = reader.GetString(14)
            });
        }

        return result.AsReadOnly();
    }

    /// <summary>Lập tuyến từ các đơn đã chọn và trả về mã tuyến mới.</summary>
    public int CreateRoute(DeliveryRoute route, IReadOnlyList<int> orderIds)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            var assignment = GetReadyAssignment(connection, transaction, route.AssignmentId);
            var routeId = InsertRoute(connection, transaction, route);
            decimal routeWeightKg = 0;
            for (var index = 0; index < orderIds.Count; index++)
                routeWeightKg = AddRouteStop(connection, transaction, route, routeId,
                    orderIds[index], index + 1, assignment.DriverId, routeWeightKg, assignment.CapacityKg);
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
