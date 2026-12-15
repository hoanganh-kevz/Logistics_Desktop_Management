using System.Data;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class FleetRepository
{
    /// <summary>Đánh dấu đợt bảo trì đã hoàn tất.</summary>
    public void CompleteMaintenance(int maintenanceId)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        var vehicleId = GetMaintenanceVehicleId(connection, maintenanceId);
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            LockMaintenanceVehicle(connection, transaction, vehicleId);
            var odometer = LockScheduledMaintenance(connection, transaction, maintenanceId, vehicleId);
            MarkMaintenanceCompleted(connection, transaction, maintenanceId);
            UpdateVehicleOdometer(connection, transaction, vehicleId, odometer);
            ReleaseVehicleWhenNoMaintenance(connection, transaction, vehicleId);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static void UpdateVehicleOdometer(
        SqlConnection connection, SqlTransaction transaction, int vehicleId, decimal odometer)
    {
        const string sql = """
            UPDATE dbo.Vehicles
            SET OdometerKm = CASE WHEN OdometerKm < @OdometerKm THEN @OdometerKm ELSE OdometerKm END
            WHERE VehicleID = @VehicleID;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicleId;
        AddDecimal(command, "@OdometerKm", 12, 2, odometer);
        command.ExecuteNonQuery();
    }

    private static int GetMaintenanceVehicleId(SqlConnection connection, int maintenanceId)
    {
        const string sql = "SELECT VehicleID FROM dbo.VehicleMaintenances WHERE MaintenanceID = @MaintenanceID;";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@MaintenanceID", SqlDbType.Int).Value = maintenanceId;
        var value = command.ExecuteScalar();
        if (value is null or DBNull)
            throw new KeyNotFoundException($"Không tìm thấy phiếu bảo trì có mã {maintenanceId}.");
        return Convert.ToInt32(value);
    }

    private static void LockMaintenanceVehicle(SqlConnection connection, SqlTransaction transaction, int vehicleId)
    {
        const string sql = "SELECT VehicleID FROM dbo.Vehicles WITH (UPDLOCK, HOLDLOCK) WHERE VehicleID = @VehicleID;";
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicleId;
        if (command.ExecuteScalar() is null)
            throw new KeyNotFoundException($"Không tìm thấy phương tiện có mã {vehicleId}.");
    }

    private static decimal LockScheduledMaintenance(SqlConnection connection, SqlTransaction transaction,
        int maintenanceId, int vehicleId)
    {
        const string sql = """
            SELECT VehicleID, OdometerKm, Status
            FROM dbo.VehicleMaintenances WITH (UPDLOCK, HOLDLOCK)
            WHERE MaintenanceID = @MaintenanceID;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@MaintenanceID", SqlDbType.Int).Value = maintenanceId;
        using var reader = command.ExecuteReader();
        if (!reader.Read())
            throw new KeyNotFoundException($"Không tìm thấy phiếu bảo trì có mã {maintenanceId}.");
        if (reader.GetInt32(0) != vehicleId)
            throw new InvalidOperationException("Phiếu bảo trì đã được thay đổi. Hãy tải lại danh sách.");
        var odometer = reader.GetDecimal(1);
        if (reader.GetString(2) != nameof(VehicleMaintenanceStatus.Scheduled))
            throw new InvalidOperationException("Chỉ phiếu bảo trì đang lên lịch mới được hoàn tất.");
        return odometer;
    }

    private static void MarkMaintenanceCompleted(SqlConnection connection, SqlTransaction transaction, int maintenanceId)
    {
        const string sql = """
            UPDATE dbo.VehicleMaintenances
            SET Status = N'Completed', CompletedAt = SYSUTCDATETIME()
            WHERE MaintenanceID = @MaintenanceID AND Status = N'Scheduled';
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@MaintenanceID", SqlDbType.Int).Value = maintenanceId;
        command.ExecuteNonQuery();
    }

    private static void ReleaseVehicleWhenNoMaintenance(SqlConnection connection, SqlTransaction transaction, int vehicleId)
    {
        const string countSql = """
            SELECT COUNT(1) FROM dbo.VehicleMaintenances WITH (UPDLOCK, HOLDLOCK)
            WHERE VehicleID = @VehicleID AND Status = N'Scheduled';
            """;
        using var count = new SqlCommand(countSql, connection, transaction);
        count.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicleId;
        if (Convert.ToInt32(count.ExecuteScalar()) != 0)
            return;

        const string sql = """
            UPDATE dbo.Vehicles SET Status = N'Available'
            WHERE VehicleID = @VehicleID AND Status = N'Maintenance';
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicleId;
        command.ExecuteNonQuery();
    }
}
