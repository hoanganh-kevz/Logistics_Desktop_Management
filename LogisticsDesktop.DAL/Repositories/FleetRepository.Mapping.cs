using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class FleetRepository
{
    public void CompleteMaintenance(int maintenanceId)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string vehicleLookupSql = "SELECT VehicleID FROM dbo.VehicleMaintenances WHERE MaintenanceID = @MaintenanceID;";
        int vehicleId;
        using (var vehicleLookup = new SqlCommand(vehicleLookupSql, connection))
        {
            vehicleLookup.Parameters.Add("@MaintenanceID", SqlDbType.Int).Value = maintenanceId;
            var value = vehicleLookup.ExecuteScalar();
            if (value is null or DBNull)
                throw new KeyNotFoundException($"Không tìm thấy phiếu bảo trì có mã {maintenanceId}.");
            vehicleId = Convert.ToInt32(value);
        }

        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            const string vehicleLockSql = "SELECT VehicleID FROM dbo.Vehicles WITH (UPDLOCK, HOLDLOCK) WHERE VehicleID = @VehicleID;";
            using (var vehicleLock = new SqlCommand(vehicleLockSql, connection, transaction))
            {
                vehicleLock.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicleId;
                if (vehicleLock.ExecuteScalar() is null)
                    throw new KeyNotFoundException($"Không tìm thấy phương tiện có mã {vehicleId}.");
            }

            const string lockSql = """
                SELECT VehicleID, OdometerKm, Status
                FROM dbo.VehicleMaintenances WITH (UPDLOCK, HOLDLOCK)
                WHERE MaintenanceID = @MaintenanceID;
                """;
            decimal odometer;
            using (var command = new SqlCommand(lockSql, connection, transaction))
            {
                command.Parameters.Add("@MaintenanceID", SqlDbType.Int).Value = maintenanceId;
                using var reader = command.ExecuteReader();
                if (!reader.Read()) throw new KeyNotFoundException($"Không tìm thấy phiếu bảo trì có mã {maintenanceId}.");
                if (reader.GetInt32(0) != vehicleId)
                    throw new InvalidOperationException("Phiếu bảo trì đã được thay đổi. Hãy tải lại danh sách.");
                odometer = reader.GetDecimal(1);
                if (reader.GetString(2) != nameof(VehicleMaintenanceStatus.Scheduled))
                    throw new InvalidOperationException("Chỉ phiếu bảo trì đang lên lịch mới được hoàn tất.");
            }

            const string completeSql = """
                UPDATE dbo.VehicleMaintenances
                SET Status = N'Completed', CompletedAt = SYSUTCDATETIME()
                WHERE MaintenanceID = @MaintenanceID AND Status = N'Scheduled';
                """;
            using (var complete = new SqlCommand(completeSql, connection, transaction))
            {
                complete.Parameters.Add("@MaintenanceID", SqlDbType.Int).Value = maintenanceId;
                complete.ExecuteNonQuery();
            }

            UpdateVehicleOdometer(connection, transaction, vehicleId, odometer);

            const string pendingSql = """
                SELECT COUNT(1) FROM dbo.VehicleMaintenances WITH (UPDLOCK, HOLDLOCK)
                WHERE VehicleID = @VehicleID AND Status = N'Scheduled';
                """;
            using (var pending = new SqlCommand(pendingSql, connection, transaction))
            {
                pending.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicleId;
                if (Convert.ToInt32(pending.ExecuteScalar()) == 0)
                {
                    const string vehicleSql = """
                        UPDATE dbo.Vehicles SET Status = N'Available'
                        WHERE VehicleID = @VehicleID AND Status = N'Maintenance';
                        """;
                    using var vehicle = new SqlCommand(vehicleSql, connection, transaction);
                    vehicle.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicleId;
                    vehicle.ExecuteNonQuery();
                }
            }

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

    private static Vehicle MapVehicle(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Code = reader.GetString(1),
        LicensePlate = reader.GetString(2),
        Type = Enum.Parse<VehicleType>(reader.GetString(3), ignoreCase: false),
        MakeModel = reader.GetString(4),
        CapacityKg = reader.GetDecimal(5),
        OdometerKm = reader.GetDecimal(6),
        Status = Enum.Parse<VehicleStatus>(reader.GetString(7), ignoreCase: false),
        Notes = reader.GetString(8),
        CurrentDriverName = reader.GetString(9)
    };

    private static void AddVehicleParameters(SqlCommand command, Vehicle vehicle)
    {
        command.Parameters.Add("@VehicleCode", SqlDbType.NVarChar, 20).Value = vehicle.Code;
        command.Parameters.Add("@LicensePlate", SqlDbType.NVarChar, 15).Value = vehicle.LicensePlate;
        command.Parameters.Add("@VehicleType", SqlDbType.NVarChar, 30).Value = vehicle.Type.ToString();
        command.Parameters.Add("@MakeModel", SqlDbType.NVarChar, 100).Value = vehicle.MakeModel;
        AddDecimal(command, "@CapacityKg", 12, 3, vehicle.CapacityKg);
        AddDecimal(command, "@OdometerKm", 12, 2, vehicle.OdometerKm);
        command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = vehicle.Status.ToString();
        command.Parameters.Add("@Notes", SqlDbType.NVarChar, 500).Value = vehicle.Notes;
    }

    private static void AddMaintenanceParameters(SqlCommand command, VehicleMaintenance maintenance)
    {
        command.Parameters.Add("@VehicleID", SqlDbType.Int).Value = maintenance.VehicleId;
        command.Parameters.Add("@Type", SqlDbType.NVarChar, 20).Value = maintenance.Type.ToString();
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 250).Value = maintenance.Description;
        command.Parameters.Add("@ServiceDate", SqlDbType.Date).Value = maintenance.ServiceDate.Date;
        AddDecimal(command, "@OdometerKm", 12, 2, maintenance.OdometerKm);
        AddDecimal(command, "@Cost", 18, 2, maintenance.Cost);
        command.Parameters.Add("@NextServiceDate", SqlDbType.Date).Value = maintenance.NextServiceDate.HasValue
            ? maintenance.NextServiceDate.Value.Date
            : DBNull.Value;
        command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = maintenance.Status.ToString();
        command.Parameters.Add("@RecordedBy", SqlDbType.NVarChar, 100).Value = maintenance.RecordedBy;
        command.Parameters.Add("@CompletedAt", SqlDbType.DateTime2).Value = maintenance.Status == VehicleMaintenanceStatus.Completed
            ? DateTime.UtcNow
            : DBNull.Value;
        command.Parameters.Add("@Note", SqlDbType.NVarChar, 500).Value = maintenance.Note;
    }

    private static void AddDecimal(SqlCommand command, string name, byte precision, byte scale, decimal value)
    {
        var parameter = command.Parameters.Add(name, SqlDbType.Decimal);
        parameter.Precision = precision;
        parameter.Scale = scale;
        parameter.Value = value;
    }

    private static void AddKeyword(SqlCommand command, string? keyword)
    {
        var value = keyword?.Trim() ?? string.Empty;
        command.Parameters.Add("@Keyword", SqlDbType.NVarChar, 4000).Value = value;
        command.Parameters.Add("@Pattern", SqlDbType.NVarChar, 4000).Value = $"%{value}%";
    }
}
