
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

    public IReadOnlyList<Driver> GetAll()
    {
        const string sql = """
            SELECT DriverID, FullName, PhoneNumber, LicenseNumber, IsActive,
                   BaseSalary, FuelAllowance, BonusPerDelivery
            FROM dbo.Drivers
            ORDER BY FullName;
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

    public IReadOnlyList<Driver> Search(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return GetAll();
        }

        const string sql = """
            SELECT DriverID, FullName, PhoneNumber, LicenseNumber, IsActive,
                   BaseSalary, FuelAllowance, BonusPerDelivery
            FROM dbo.Drivers
            WHERE FullName LIKE @Keyword
               OR PhoneNumber LIKE @Keyword
               OR LicenseNumber LIKE @Keyword
            ORDER BY FullName;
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

    public int Add(Driver driver)
    {
        ArgumentNullException.ThrowIfNull(driver);
        ValidateDriver(driver);
        EnsureLicenseNumberNotExists(driver.LicenseNumber);

        const string sql = """
            INSERT INTO dbo.Drivers
                (FullName, PhoneNumber, LicenseNumber, IsActive)
            OUTPUT INSERTED.DriverID
            VALUES
                (@FullName, @PhoneNumber, @LicenseNumber, @IsActive);
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);

        AddDriverParameters(command, driver);

        connection.Open();

        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void Update(Driver driver)
    {
        ArgumentNullException.ThrowIfNull(driver);
        ValidateDriver(driver);

        EnsureLicenseNumberNotExists(
            driver.LicenseNumber,
            driver.Id);

        const string sql = """
            UPDATE dbo.Drivers
            SET FullName = @FullName,
                PhoneNumber = @PhoneNumber,
                LicenseNumber = @LicenseNumber,
                IsActive = @IsActive
            WHERE DriverID = @DriverID;
            """;

        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            const string lockDriverSql = "SELECT DriverID FROM dbo.Drivers WITH (UPDLOCK, HOLDLOCK) WHERE DriverID = @DriverID;";
            using (var lockDriver = new SqlCommand(lockDriverSql, connection, transaction))
            {
                lockDriver.Parameters.Add("@DriverID", SqlDbType.Int).Value = driver.Id;
                if (lockDriver.ExecuteScalar() is null)
                    throw new KeyNotFoundException($"Không tìm thấy tài xế có mã {driver.Id}.");
            }

            if (!driver.IsActive)
            {
                const string activeAssignmentSql = """
                    SELECT COUNT(1)
                    FROM dbo.DriverVehicleAssignments WITH (UPDLOCK, HOLDLOCK)
                    WHERE DriverID = @DriverID AND ReleasedAt IS NULL;
                    """;
                using var activeAssignment = new SqlCommand(activeAssignmentSql, connection, transaction);
                activeAssignment.Parameters.Add("@DriverID", SqlDbType.Int).Value = driver.Id;
                if (Convert.ToInt32(activeAssignment.ExecuteScalar()) > 0)
                    throw new InvalidOperationException("Hãy thu hồi phân công xe trước khi ngừng hoạt động tài xế.");
            }

            using var command = new SqlCommand(sql, connection, transaction);
            AddDriverParameters(command, driver);
            command.Parameters.Add("@DriverID", SqlDbType.Int).Value = driver.Id;
            command.ExecuteNonQuery();
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void Delete(int driverId)
    {
        EnsureDriverHasNoReferences(driverId);

        const string sql = """
            DELETE FROM dbo.Drivers
            WHERE DriverID = @DriverID;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);

        command.Parameters.Add("@DriverID", SqlDbType.Int)
            .Value = driverId;

        connection.Open();

        if (command.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException(
                $"Không tìm thấy tài xế có mã {driverId}.");
        }
    }

    private void EnsureDriverHasNoReferences(int driverId)
    {
        const string sql = """
            SELECT
                (SELECT COUNT(1) FROM dbo.Orders WHERE DriverID = @DriverID) +
                (SELECT COUNT(1) FROM dbo.UserAccounts WHERE DriverID = @DriverID) +
                (SELECT COUNT(1) FROM dbo.DriverVehicleAssignments WHERE DriverID = @DriverID);
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@DriverID", SqlDbType.Int).Value = driverId;
        connection.Open();

        if (Convert.ToInt32(command.ExecuteScalar()) > 0)
        {
            throw new InvalidOperationException(
                "Tài xế đã liên kết với đơn hàng, tài khoản hoặc lịch sử phân công. Hãy ngừng hoạt động thay vì xóa để giữ dữ liệu lịch sử.");
        }
    }

    private void EnsureLicenseNumberNotExists(
        string licenseNumber,
        int? excludeDriverId = null)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM dbo.Drivers
            WHERE LicenseNumber = @LicenseNumber
              AND (@DriverID IS NULL OR DriverID <> @DriverID);
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);

        command.Parameters.Add("@LicenseNumber", SqlDbType.NVarChar, 50)
            .Value = licenseNumber.Trim();

        command.Parameters.Add("@DriverID", SqlDbType.Int)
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

    private static void ValidateDriver(Driver driver)
    {
        if (string.IsNullOrWhiteSpace(driver.FullName))
            throw new ArgumentException("Tên tài xế không được để trống.");

        if (string.IsNullOrWhiteSpace(driver.PhoneNumber))
            throw new ArgumentException("Số điện thoại không được để trống.");

        if (string.IsNullOrWhiteSpace(driver.LicenseNumber))
            throw new ArgumentException("Số bằng lái không được để trống.");
    }

    private static void AddDriverParameters(
        SqlCommand command,
        Driver driver)
    {
        command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100)
            .Value = driver.FullName.Trim();

        command.Parameters.Add("@PhoneNumber", SqlDbType.NVarChar, 20)
            .Value = driver.PhoneNumber.Trim();

        command.Parameters.Add("@LicenseNumber", SqlDbType.NVarChar, 50)
            .Value = driver.LicenseNumber.Trim();

        command.Parameters.Add("@IsActive", SqlDbType.Bit)
            .Value = driver.IsActive;
    }

    private static Driver MapDriver(SqlDataReader reader)
    {
        return new Driver
        {
            Id = reader.GetInt32(reader.GetOrdinal("DriverID")),
            FullName = reader.GetString(reader.GetOrdinal("FullName")),
            PhoneNumber = reader.GetString(reader.GetOrdinal("PhoneNumber")),
            LicenseNumber = reader.GetString(reader.GetOrdinal("LicenseNumber")),
            IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
            BaseSalary = reader.GetDecimal(reader.GetOrdinal("BaseSalary")),
            FuelAllowance = reader.GetDecimal(reader.GetOrdinal("FuelAllowance")),
            BonusPerDelivery = reader.GetDecimal(reader.GetOrdinal("BonusPerDelivery"))
        };
    }
}
