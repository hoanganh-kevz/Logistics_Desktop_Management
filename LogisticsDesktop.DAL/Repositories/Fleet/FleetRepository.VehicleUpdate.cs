using System.Data;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class FleetRepository
{
    private static decimal GetLockedOdometer(SqlConnection connection, SqlTransaction transaction, int vehicleId)
    {
        const string sql = "SELECT OdometerKm FROM dbo.Vehicles WITH (UPDLOCK, HOLDLOCK) WHERE VehicleID = @VehicleID;";
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicleId;
        var value = command.ExecuteScalar();
        if (value is null or DBNull)
            throw new KeyNotFoundException($"Không tìm thấy phương tiện có mã {vehicleId}.");
        return Convert.ToDecimal(value);
    }

    private static void EnsureAssignmentAllowsVehicleStatus(
        SqlConnection connection, SqlTransaction transaction, Vehicle vehicle)
    {
        const string sql = """
            SELECT COUNT(1) FROM dbo.DriverVehicleAssignments WITH (UPDLOCK, HOLDLOCK)
            WHERE VehicleID = @VehicleID AND ReleasedAt IS NULL;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicle.Id;
        if (Convert.ToInt32(command.ExecuteScalar()) > 0 && vehicle.Status != VehicleStatus.Available)
            throw new InvalidOperationException(
                "Hãy thu hồi phân công tài xế trước khi đưa xe vào bảo trì hoặc ngừng hoạt động.");
    }

    private static void EnsureMaintenanceAllowsVehicleStatus(
        SqlConnection connection, SqlTransaction transaction, Vehicle vehicle)
    {
        const string sql = """
            SELECT COUNT(1) FROM dbo.VehicleMaintenances WITH (UPDLOCK, HOLDLOCK)
            WHERE VehicleID = @VehicleID AND Status = N'Scheduled';
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicle.Id;
        if (Convert.ToInt32(command.ExecuteScalar()) > 0 && vehicle.Status != VehicleStatus.Maintenance)
            throw new InvalidOperationException(
                "Xe còn phiếu bảo trì đang chờ. Hãy hoàn tất bảo trì trước khi đổi trạng thái xe.");
    }

    private static void UpdateVehicleRow(SqlConnection connection, SqlTransaction transaction, Vehicle vehicle)
    {
        const string sql = """
            UPDATE dbo.Vehicles
            SET VehicleCode = @VehicleCode, LicensePlate = @LicensePlate,
                VehicleType = @VehicleType, MakeModel = @MakeModel,
                CapacityKg = @CapacityKg, OdometerKm = @OdometerKm,
                Status = @Status, Notes = @Notes
            WHERE VehicleID = @VehicleID;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        AddVehicleParameters(command, vehicle);
        command.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicle.Id;
        if (command.ExecuteNonQuery() == 0)
            throw new KeyNotFoundException($"Không tìm thấy phương tiện có mã {vehicle.Id}.");
    }
}
