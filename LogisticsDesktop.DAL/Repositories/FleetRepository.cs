using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class FleetRepository : IFleetRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public FleetRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public IReadOnlyList<Vehicle> GetVehicles(string? keyword = null)
    {
        const string sql = """
            SELECT v.VehicleID, v.VehicleCode, v.LicensePlate, v.VehicleType, v.MakeModel,
                   v.CapacityKg, v.OdometerKm, v.Status, v.Notes, COALESCE(d.FullName, N'') AS CurrentDriverName
            FROM dbo.Vehicles AS v
            LEFT JOIN dbo.DriverVehicleAssignments AS a
              ON a.VehicleID = v.VehicleID AND a.ReleasedAt IS NULL
            LEFT JOIN dbo.Drivers AS d ON d.DriverID = a.DriverID
            WHERE @Keyword = N'' OR v.VehicleCode LIKE @Pattern OR v.LicensePlate LIKE @Pattern
               OR v.VehicleType LIKE @Pattern OR v.MakeModel LIKE @Pattern OR d.FullName LIKE @Pattern
            ORDER BY v.VehicleCode;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        AddKeyword(command, keyword);
        connection.Open();

        using var reader = command.ExecuteReader();
        var result = new List<Vehicle>();
        while (reader.Read()) result.Add(MapVehicle(reader));
        return result.AsReadOnly();
    }

    public int AddVehicle(Vehicle vehicle)
    {
        const string sql = """
            INSERT INTO dbo.Vehicles
                (VehicleCode, LicensePlate, VehicleType, MakeModel, CapacityKg, OdometerKm, Status, Notes)
            OUTPUT INSERTED.VehicleID
            VALUES (@VehicleCode, @LicensePlate, @VehicleType, @MakeModel, @CapacityKg, @OdometerKm, @Status, @Notes);
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        AddVehicleParameters(command, vehicle);
        connection.Open();
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void UpdateVehicle(Vehicle vehicle)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            const string vehicleLockSql = "SELECT OdometerKm FROM dbo.Vehicles WITH (UPDLOCK, HOLDLOCK) WHERE VehicleID = @VehicleID;";
            decimal currentOdometer;
            using (var vehicleLock = new SqlCommand(vehicleLockSql, connection, transaction))
            {
                vehicleLock.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicle.Id;
                var value = vehicleLock.ExecuteScalar();
                if (value is null or DBNull)
                    throw new KeyNotFoundException($"Không tìm thấy phương tiện có mã {vehicle.Id}.");
                currentOdometer = Convert.ToDecimal(value);
            }

            if (vehicle.OdometerKm < currentOdometer)
                throw new InvalidOperationException("Số km đã đi không thể thấp hơn số km đã ghi nhận trước đó.");

            const string assignmentSql = """
                SELECT COUNT(1) FROM dbo.DriverVehicleAssignments WITH (UPDLOCK, HOLDLOCK)
                WHERE VehicleID = @VehicleID AND ReleasedAt IS NULL;
                """;
            using (var assignment = new SqlCommand(assignmentSql, connection, transaction))
            {
                assignment.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicle.Id;
                if (Convert.ToInt32(assignment.ExecuteScalar()) > 0 && vehicle.Status != VehicleStatus.Available)
                    throw new InvalidOperationException("Hãy thu hồi phân công tài xế trước khi đưa xe vào bảo trì hoặc ngừng hoạt động.");
            }

            const string maintenanceSql = """
                SELECT COUNT(1) FROM dbo.VehicleMaintenances WITH (UPDLOCK, HOLDLOCK)
                WHERE VehicleID = @VehicleID AND Status = N'Scheduled';
                """;
            using (var maintenance = new SqlCommand(maintenanceSql, connection, transaction))
            {
                maintenance.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicle.Id;
                if (Convert.ToInt32(maintenance.ExecuteScalar()) > 0 && vehicle.Status != VehicleStatus.Maintenance)
                    throw new InvalidOperationException("Xe còn phiếu bảo trì đang chờ. Hãy hoàn tất bảo trì trước khi đổi trạng thái xe.");
            }

            const string sql = """
                UPDATE dbo.Vehicles
                SET VehicleCode = @VehicleCode,
                    LicensePlate = @LicensePlate,
                    VehicleType = @VehicleType,
                    MakeModel = @MakeModel,
                    CapacityKg = @CapacityKg,
                    OdometerKm = @OdometerKm,
                    Status = @Status,
                    Notes = @Notes
                WHERE VehicleID = @VehicleID;
                """;
            using var command = new SqlCommand(sql, connection, transaction);
            AddVehicleParameters(command, vehicle);
            command.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicle.Id;
            if (command.ExecuteNonQuery() == 0)
                throw new KeyNotFoundException($"Không tìm thấy phương tiện có mã {vehicle.Id}.");

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

}
