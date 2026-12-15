using System.Data;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class DispatchRepository
{
    /// <summary>Hủy tuyến khi các ràng buộc nghiệp vụ cho phép.</summary>
    public void CancelRoute(int routeId, string cancelledBy, string note)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            LockAssignment(connection, transaction, LookupAssignmentId(connection, transaction, routeId));
            LockRoute(connection, transaction, routeId, DeliveryRouteStatus.Planned);
            DetachRouteOrders(connection, transaction, routeId);
            CancelRouteStops(connection, transaction, routeId, cancelledBy, note);
            MarkRouteCancelled(connection, transaction, routeId, cancelledBy, note);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static void DetachRouteOrders(SqlConnection connection, SqlTransaction transaction, int routeId)
    {
        const string sql = """
            UPDATE o SET DriverID = NULL
            FROM dbo.Orders AS o
            INNER JOIN dbo.RouteStops AS stop ON stop.OrderID = o.OrderID
            INNER JOIN dbo.DeliveryRoutes AS route ON route.RouteID = stop.RouteID
            INNER JOIN dbo.DriverVehicleAssignments AS assignment ON assignment.AssignmentID = route.AssignmentID
            WHERE stop.RouteID = @RouteID AND stop.IsOpen = 1
              AND o.DriverID = assignment.DriverID;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
        command.ExecuteNonQuery();
    }

    private static void CancelRouteStops(SqlConnection connection, SqlTransaction transaction,
        int routeId, string cancelledBy, string note)
    {
        const string sql = """
            UPDATE dbo.RouteStops
            SET Status = N'Cancelled', IsOpen = 0, CompletedAt = SYSUTCDATETIME(),
                CompletedBy = @CancelledBy, Note = @Note
            WHERE RouteID = @RouteID AND IsOpen = 1;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@CancelledBy", SqlDbType.NVarChar, 100).Value = cancelledBy;
        command.Parameters.Add("@Note", SqlDbType.NVarChar, 500).Value = note;
        command.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
        command.ExecuteNonQuery();
    }

    private static void MarkRouteCancelled(SqlConnection connection, SqlTransaction transaction,
        int routeId, string cancelledBy, string note)
    {
        const string sql = """
            UPDATE dbo.DeliveryRoutes
            SET Status = N'Cancelled', CancelledAt = SYSUTCDATETIME(),
                CancelledBy = @CancelledBy, CancellationNote = @Note
            WHERE RouteID = @RouteID AND Status = N'Planned';
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@CancelledBy", SqlDbType.NVarChar, 100).Value = cancelledBy;
        command.Parameters.Add("@Note", SqlDbType.NVarChar, 500).Value = note;
        command.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;
        if (command.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("Chỉ tuyến đã lên kế hoạch mới được hủy.");
    }
}
