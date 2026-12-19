using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using System.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class FleetRepository
{
    /// <summary>Lấy lịch bảo trì, có thể lọc theo xe.</summary>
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
                Type = (VehicleMaintenanceType)Enum.Parse(typeof(VehicleMaintenanceType), reader.GetString(4), ignoreCase: false),
                Description = reader.GetString(5),
                ServiceDate = reader.GetDateTime(6),
                OdometerKm = reader.GetDecimal(7),
                Cost = reader.GetDecimal(8),
                NextServiceDate = reader.IsDBNull(9) ? null : reader.GetDateTime(9),
                Status = (VehicleMaintenanceStatus)Enum.Parse(typeof(VehicleMaintenanceStatus), reader.GetString(10), ignoreCase: false),
                RecordedBy = reader.GetString(11),
                CompletedAt = reader.IsDBNull(12) ? null : reader.GetDateTime(12),
                Note = reader.GetString(13)
            });
        }

        return result.AsReadOnly();
    }

    /// <summary>Ghi đợt bảo trì mới và trả về mã được cấp.</summary>
    public int AddMaintenance(VehicleMaintenance maintenance)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            EnsureVehicleCanBeMaintained(connection, transaction, maintenance.VehicleId);
            if (maintenance.Status == VehicleMaintenanceStatus.Scheduled)
                EnsureNoActiveVehicleAssignment(connection, transaction, maintenance.VehicleId);
            var maintenanceId = InsertMaintenance(connection, transaction, maintenance);
            if (maintenance.Status == VehicleMaintenanceStatus.Scheduled)
                MarkVehicleInMaintenance(connection, transaction, maintenance.VehicleId);
            else
            {
                UpdateVehicleOdometer(connection, transaction, maintenance.VehicleId, maintenance.OdometerKm);
                ReleaseVehicleWhenNoMaintenance(connection, transaction, maintenance.VehicleId);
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

    private static void EnsureVehicleCanBeMaintained(SqlConnection connection, SqlTransaction transaction, int vehicleId)
    {
        const string sql = "SELECT Status FROM dbo.Vehicles WITH (UPDLOCK, HOLDLOCK) WHERE VehicleID = @VehicleID;";
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicleId;
        var status = command.ExecuteScalar() as string
            ?? throw new KeyNotFoundException($"Không tìm thấy phương tiện có mã {vehicleId}.");
        if (status == nameof(VehicleStatus.Inactive))
            throw new InvalidOperationException("Không thể ghi bảo trì cho phương tiện đã ngừng hoạt động.");
    }

    private static void EnsureNoActiveVehicleAssignment(SqlConnection connection, SqlTransaction transaction, int vehicleId)
    {
        const string sql = """
            SELECT COUNT(1) FROM dbo.DriverVehicleAssignments WITH (UPDLOCK, HOLDLOCK)
            WHERE VehicleID = @VehicleID AND ReleasedAt IS NULL;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicleId;
        if (Convert.ToInt32(command.ExecuteScalar()) > 0)
            throw new InvalidOperationException("Hãy thu hồi phân công tài xế trước khi lên lịch bảo trì.");
    }

    private static int InsertMaintenance(SqlConnection connection, SqlTransaction transaction, VehicleMaintenance maintenance)
    {
        const string sql = """
            INSERT INTO dbo.VehicleMaintenances
                (VehicleID, MaintenanceType, Description, ServiceDate, OdometerKm, Cost,
                 NextServiceDate, Status, RecordedBy, CompletedAt, Note)
            OUTPUT INSERTED.MaintenanceID
            VALUES
                (@VehicleID, @Type, @Description, @ServiceDate, @OdometerKm, @Cost,
                 @NextServiceDate, @Status, @RecordedBy, @CompletedAt, @Note);
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        AddMaintenanceParameters(command, maintenance);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    private static void MarkVehicleInMaintenance(SqlConnection connection, SqlTransaction transaction, int vehicleId)
    {
        const string sql = "UPDATE dbo.Vehicles SET Status = N'Maintenance' WHERE VehicleID = @VehicleID;";
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicleId;
        command.ExecuteNonQuery();
    }

}
