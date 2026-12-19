using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using System.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class FleetRepository
{
    /// <summary>Lấy phân công xe và tài xế; activeOnly chỉ lấy phân công còn hiệu lực.</summary>
    public IReadOnlyList<VehicleAssignment> GetAssignments(bool activeOnly = false)
    {
        const string sql = """
            SELECT TOP (1000) a.AssignmentID, a.VehicleID, v.VehicleCode, v.LicensePlate,
                   a.DriverID, d.FullName, v.CapacityKg, v.Status, d.IsActive,
                   a.AssignedAt, a.AssignedBy, a.AssignmentNote,
                   a.ReleasedAt, COALESCE(a.ReleasedBy, N''), COALESCE(a.ReleaseNote, N'')
            FROM dbo.DriverVehicleAssignments AS a
            INNER JOIN dbo.Vehicles AS v ON v.VehicleID = a.VehicleID
            INNER JOIN dbo.Drivers AS d ON d.DriverID = a.DriverID
            WHERE @ActiveOnly = 0 OR a.ReleasedAt IS NULL
            ORDER BY a.AssignedAt DESC, a.AssignmentID DESC;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@ActiveOnly", SqlDbType.Bit).Value = activeOnly;
        connection.Open();

        using var reader = command.ExecuteReader();
        var result = new List<VehicleAssignment>();
        while (reader.Read())
        {
            result.Add(new VehicleAssignment
            {
                Id = reader.GetInt32(0),
                VehicleId = reader.GetInt32(1),
                VehicleCode = reader.GetString(2),
                LicensePlate = reader.GetString(3),
                DriverId = reader.GetInt32(4),
                DriverName = reader.GetString(5),
                CapacityKg = reader.GetDecimal(6),
                VehicleStatus = (VehicleStatus)Enum.Parse(typeof(VehicleStatus), reader.GetString(7), ignoreCase: false),
                IsDriverActive = reader.GetBoolean(8),
                AssignedAt = reader.GetDateTime(9),
                AssignedBy = reader.GetString(10),
                AssignmentNote = reader.GetString(11),
                ReleasedAt = reader.IsDBNull(12) ? null : reader.GetDateTime(12),
                ReleasedBy = reader.GetString(13),
                ReleaseNote = reader.GetString(14)
            });
        }

        return result.AsReadOnly();
    }

    /// <summary>Phân công tài xế cho xe và trả về mã phân công.</summary>
    public int AssignDriver(int vehicleId, int driverId, string assignedBy, string note)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            EnsureVehicleAvailable(connection, transaction, vehicleId);
            EnsureDriverActive(connection, transaction, driverId);
            EnsureNoOpenAssignment(connection, transaction, vehicleId, driverId);
            var assignmentId = InsertAssignment(connection, transaction, vehicleId, driverId, assignedBy, note);
            transaction.Commit();
            return assignmentId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    /// <summary>Thu hồi phân công khi không còn tuyến đang sử dụng.</summary>
    public void ReleaseAssignment(int assignmentId, string releasedBy, string note)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            EnsureActiveAssignment(connection, transaction, assignmentId);
            EnsureAssignmentHasNoActiveRoutes(connection, transaction, assignmentId);
            ReleaseAssignmentRow(connection, transaction, assignmentId, releasedBy, note);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

}
