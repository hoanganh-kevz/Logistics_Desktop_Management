using System.Data;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class DriverRepository
{
    private static void LockDriverForUpdate(SqlConnection connection, SqlTransaction transaction, int driverId)
    {
        const string sql = "SELECT DriverID FROM dbo.Drivers WITH (UPDLOCK, HOLDLOCK) WHERE DriverID = @DriverID;";
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@DriverID", SqlDbType.Int).Value = driverId;
        if (command.ExecuteScalar() is null)
            throw new KeyNotFoundException($"Không tìm thấy tài xế có mã {driverId}.");
    }

    private static void EnsureDriverHasNoActiveAssignment(
        SqlConnection connection, SqlTransaction transaction, int driverId)
    {
        const string sql = """
            SELECT COUNT(1) FROM dbo.DriverVehicleAssignments WITH (UPDLOCK, HOLDLOCK)
            WHERE DriverID = @DriverID AND ReleasedAt IS NULL;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@DriverID", SqlDbType.Int).Value = driverId;
        if (Convert.ToInt32(command.ExecuteScalar()) > 0)
            throw new InvalidOperationException("Hãy thu hồi phân công xe trước khi ngừng hoạt động tài xế.");
    }

    private static void UpdateDriverRow(SqlConnection connection, SqlTransaction transaction, Driver driver)
    {
        const string sql = """
            UPDATE dbo.Drivers
            SET FullName = @FullName, PhoneNumber = @PhoneNumber,
                LicenseNumber = @LicenseNumber, IsActive = @IsActive
            WHERE DriverID = @DriverID;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        AddDriverParameters(command, driver);
        command.Parameters.Add("@DriverID", SqlDbType.Int).Value = driver.Id;
        command.ExecuteNonQuery();
    }
}
