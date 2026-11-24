
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LogisticsDesktop.DAL.Repositories;

public sealed class DriverRepository : IDriverRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public DriverRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory
            ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    // 1. GET ALL DRIVERS
    public IReadOnlyList<Driver> GetAll()
    {
        const string sql = """
            SELECT DriverId, DriverName, Phone, LicenseNumber, IsActive
            FROM dbo.Drivers
            ORDER BY DriverName;
            """;

        var drivers = new List<Driver>();

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);

        connection.Open();

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            drivers.Add(MapDriver(reader));
        }

        return drivers.AsReadOnly();
    }

    // 2. SEARCH DRIVERS
    public IReadOnlyList<Driver> Search(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return GetAll();

        const string sql = """
            SELECT DriverId, DriverName, Phone, LicenseNumber, IsActive
            FROM dbo.Drivers
            WHERE DriverName LIKE @Keyword
               OR Phone LIKE @Keyword
               OR LicenseNumber LIKE @Keyword
            ORDER BY DriverName;
            """;

        var drivers = new List<Driver>();

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);

        command.Parameters.Add("@Keyword", SqlDbType.NVarChar, 100)
            .Value = $"%{keyword.Trim()}%";

        connection.Open();

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            drivers.Add(MapDriver(reader));
        }

        return drivers.AsReadOnly();
    }

    // 3. ADD DRIVER
    public int Add(Driver driver)
    {
        ArgumentNullException.ThrowIfNull(driver);
        ValidateDriver(driver);
        EnsureLicenseNumberNotExists(driver.LicenseNumber);

        const string sql = """
            INSERT INTO dbo.Drivers
                (DriverName, Phone, LicenseNumber, IsActive)
            OUTPUT INSERTED.DriverId
            VALUES
                (@DriverName, @Phone, @LicenseNumber, @IsActive);
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);

        AddDriverParameters(command, driver);

        connection.Open();

        return Convert.ToInt32(command.ExecuteScalar());
    }

    // 4. UPDATE DRIVER
    public void Update(Driver driver)
    {
        ArgumentNullException.ThrowIfNull(driver);
        ValidateDriver(driver);

        EnsureLicenseNumberNotExists(
            driver.LicenseNumber,
            driver.Id);

        const string sql = """
            UPDATE dbo.Drivers
            SET DriverName = @DriverName,
                Phone = @Phone,
                LicenseNumber = @LicenseNumber,
                IsActive = @IsActive
            WHERE DriverId = @DriverId;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);

        AddDriverParameters(command, driver);

        command.Parameters.Add("@DriverId", SqlDbType.Int)
            .Value = driver.Id;

        connection.Open();

        if (command.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException(
                $"Không tìm thấy tài xế có mã {driver.Id}.");
        }
    }

    // 5. DELETE DRIVER
    public void Delete(int driverId)
    {
        const string sql = """
            DELETE FROM dbo.Drivers
            WHERE DriverId = @DriverId;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);

        command.Parameters.Add("@DriverId", SqlDbType.Int)
            .Value = driverId;

        connection.Open();

        if (command.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException(
                $"Không tìm thấy tài xế có mã {driverId}.");
        }
    }

    // CHECK DUPLICATE LICENSE NUMBER
    private void EnsureLicenseNumberNotExists(
        string licenseNumber,
        int? excludeDriverId = null)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM dbo.Drivers
            WHERE LicenseNumber = @LicenseNumber
              AND (@DriverId IS NULL OR DriverId <> @DriverId);
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);

        command.Parameters.Add("@LicenseNumber", SqlDbType.NVarChar, 50)
            .Value = licenseNumber.Trim();

        command.Parameters.Add("@DriverId", SqlDbType.Int)
            .Value = excludeDriverId.HasValue
                ? excludeDriverId.Value
                : DBNull.Value;

        connection.Open();

        int count = Convert.ToInt32(command.ExecuteScalar());

        if (count > 0)
        {
            throw new InvalidOperationException(
                $"Số bằng lái {licenseNumber} đã tồn tại.");
        }
    }

    // VALIDATE INPUT
    private static void ValidateDriver(Driver driver)
    {
        if (string.IsNullOrWhiteSpace(driver.FullName))
            throw new ArgumentException("Tên tài xế không được để trống.");

        if (string.IsNullOrWhiteSpace(driver.PhoneNumber))
            throw new ArgumentException("Số điện thoại không được để trống.");

        if (string.IsNullOrWhiteSpace(driver.LicenseNumber))
            throw new ArgumentException("Số bằng lái không được để trống.");
    }

    // ADD SQL PARAMETERS
    private static void AddDriverParameters(
        SqlCommand command,
        Driver driver)
    {
        command.Parameters.Add("@DriverName", SqlDbType.NVarChar, 100)
            .Value = driver.FullName.Trim();

        command.Parameters.Add("@Phone", SqlDbType.NVarChar, 20)
            .Value = driver.PhoneNumber.Trim();

        command.Parameters.Add("@LicenseNumber", SqlDbType.NVarChar, 50)
            .Value = driver.LicenseNumber.Trim();

        command.Parameters.Add("@IsActive", SqlDbType.Bit)
            .Value = driver.IsActive;
    }

    // MAP SQL DATA TO DRIVER MODEL
    private static Driver MapDriver(SqlDataReader reader)
    {
        return new Driver
        {
            Id = reader.GetInt32(reader.GetOrdinal("DriverId")),
            FullName = reader.GetString(reader.GetOrdinal("DriverName")),
            PhoneNumber = reader.GetString(reader.GetOrdinal("Phone")),
            LicenseNumber = reader.GetString(reader.GetOrdinal("LicenseNumber")),
            IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
        };
    }
}
