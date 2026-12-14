using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class FleetRepository
{
    public IReadOnlyList<VehicleMaintenance> GetMaintenance(int? vehicleId = null)
    {
        const string sql = """
            SELECT TOP (1000) m.MaintenanceID, m.VehicleID, v.VehicleCode, v.LicensePlate,
                   m.MaintenanceType, m.Description, m.ServiceDate, m.OdometerKm, m.Cost,
                   m.NextServiceDate, m.Status, m.RecordedBy, m.CompletedAt, m.Note
            FROM dbo.VehicleMaintenances AS m
            INNER JOIN dbo.Vehicles AS v ON v.VehicleID = m.VehicleID
            WHERE @VehicleID IS NULL OR m.VehicleID = @VehicleID
            ORDER BY m.ServiceDate DESC, m.MaintenanceID DESC;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@VehicleID", SqlDbType.Int).Value = (object?)vehicleId ?? DBNull.Value;
        connection.Open();

        using var reader = command.ExecuteReader();
        var result = new List<VehicleMaintenance>();
        while (reader.Read())
        {
            result.Add(new VehicleMaintenance
            {
                Id = reader.GetInt32(0),
                VehicleId = reader.GetInt32(1),
                VehicleCode = reader.GetString(2),
                LicensePlate = reader.GetString(3),
                Type = Enum.Parse<VehicleMaintenanceType>(reader.GetString(4), ignoreCase: false),
                Description = reader.GetString(5),
                ServiceDate = reader.GetDateTime(6),
                OdometerKm = reader.GetDecimal(7),
                Cost = reader.GetDecimal(8),
                NextServiceDate = reader.IsDBNull(9) ? null : reader.GetDateTime(9),
                Status = Enum.Parse<VehicleMaintenanceStatus>(reader.GetString(10), ignoreCase: false),
                RecordedBy = reader.GetString(11),
                CompletedAt = reader.IsDBNull(12) ? null : reader.GetDateTime(12),
                Note = reader.GetString(13)
            });
        }

        return result.AsReadOnly();
    }

    public int AddMaintenance(VehicleMaintenance maintenance)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            const string vehicleSql = "SELECT Status FROM dbo.Vehicles WITH (UPDLOCK, HOLDLOCK) WHERE VehicleID = @VehicleID;";
            using (var vehicle = new SqlCommand(vehicleSql, connection, transaction))
            {
                vehicle.Parameters.Add("@VehicleID", SqlDbType.Int).Value = maintenance.VehicleId;
                var vehicleStatus = vehicle.ExecuteScalar() as string
                    ?? throw new KeyNotFoundException($"Không tìm thấy phương tiện có mã {maintenance.VehicleId}.");
                if (vehicleStatus == nameof(VehicleStatus.Inactive))
                    throw new InvalidOperationException("Không thể ghi bảo trì cho phương tiện đã ngừng hoạt động.");
            }

            if (maintenance.Status == VehicleMaintenanceStatus.Scheduled)
            {
                const string assignmentSql = """
                    SELECT COUNT(1) FROM dbo.DriverVehicleAssignments WITH (UPDLOCK, HOLDLOCK)
                    WHERE VehicleID = @VehicleID AND ReleasedAt IS NULL;
                    """;
                using var assignment = new SqlCommand(assignmentSql, connection, transaction);
                assignment.Parameters.Add("@VehicleID", SqlDbType.Int).Value = maintenance.VehicleId;
                if (Convert.ToInt32(assignment.ExecuteScalar()) > 0)
                    throw new InvalidOperationException("Hãy thu hồi phân công tài xế trước khi lên lịch bảo trì.");
            }

            const string insertSql = """
                INSERT INTO dbo.VehicleMaintenances
                    (VehicleID, MaintenanceType, Description, ServiceDate, OdometerKm, Cost,
                     NextServiceDate, Status, RecordedBy, CompletedAt, Note)
                OUTPUT INSERTED.MaintenanceID
                VALUES
                    (@VehicleID, @Type, @Description, @ServiceDate, @OdometerKm, @Cost,
                     @NextServiceDate, @Status, @RecordedBy, @CompletedAt, @Note);
                """;
            using var insert = new SqlCommand(insertSql, connection, transaction);
            AddMaintenanceParameters(insert, maintenance);
            var maintenanceId = Convert.ToInt32(insert.ExecuteScalar());

            if (maintenance.Status == VehicleMaintenanceStatus.Scheduled)
            {
                const string statusSql = "UPDATE dbo.Vehicles SET Status = N'Maintenance' WHERE VehicleID = @VehicleID;";
                using var status = new SqlCommand(statusSql, connection, transaction);
                status.Parameters.Add("@VehicleID", SqlDbType.Int).Value = maintenance.VehicleId;
                status.ExecuteNonQuery();
            }
            else
            {
                UpdateVehicleOdometer(connection, transaction, maintenance.VehicleId, maintenance.OdometerKm);

                const string pendingMaintenanceSql = """
                    SELECT COUNT(1) FROM dbo.VehicleMaintenances
                    WHERE VehicleID = @VehicleID AND Status = N'Scheduled';
                    """;
                using var pendingMaintenance = new SqlCommand(pendingMaintenanceSql, connection, transaction);
                pendingMaintenance.Parameters.Add("@VehicleID", SqlDbType.Int).Value = maintenance.VehicleId;
                if (Convert.ToInt32(pendingMaintenance.ExecuteScalar()) == 0)
                {
                    const string availableSql = """
                        UPDATE dbo.Vehicles SET Status = N'Available'
                        WHERE VehicleID = @VehicleID AND Status = N'Maintenance';
                        """;
                    using var available = new SqlCommand(availableSql, connection, transaction);
                    available.Parameters.Add("@VehicleID", SqlDbType.Int).Value = maintenance.VehicleId;
                    available.ExecuteNonQuery();
                }
            }

            transaction.Commit();
            return maintenanceId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

}
