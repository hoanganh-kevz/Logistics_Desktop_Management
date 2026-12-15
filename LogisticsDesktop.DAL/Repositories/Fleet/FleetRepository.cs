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

    /// <summary>Lấy danh sách xe, có thể lọc theo từ khóa.</summary>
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

    /// <summary>Tạo xe mới và trả về mã được cấp.</summary>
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

    /// <summary>Cập nhật thông tin phương tiện.</summary>
    public void UpdateVehicle(Vehicle vehicle)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            var currentOdometer = GetLockedOdometer(connection, transaction, vehicle.Id);
            if (vehicle.OdometerKm < currentOdometer)
                throw new InvalidOperationException("Số km đã đi không thể thấp hơn số km đã ghi nhận trước đó.");
            EnsureAssignmentAllowsVehicleStatus(connection, transaction, vehicle);
            EnsureMaintenanceAllowsVehicleStatus(connection, transaction, vehicle);
            UpdateVehicleRow(connection, transaction, vehicle);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

}
