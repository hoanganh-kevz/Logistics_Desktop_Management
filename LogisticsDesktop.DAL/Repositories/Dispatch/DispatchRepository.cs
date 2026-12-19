using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using System.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class DispatchRepository : IDispatchRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public DispatchRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    /// <summary>Lấy những đơn đủ điều kiện đưa vào tuyến giao.</summary>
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
                Status = (OrderStatus)Enum.Parse(typeof(OrderStatus), reader.GetString(7), ignoreCase: false),
                DriverId = reader.IsDBNull(8) ? null : reader.GetInt32(8),
                DriverName = reader.GetString(9)
            });
        }

        return result.AsReadOnly();
    }

    /// <summary>Lấy danh sách tuyến; bộ lọc tài xế hoặc quyền người dùng được áp dụng nếu có.</summary>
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

}
