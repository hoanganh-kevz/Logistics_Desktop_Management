
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class DriverRepository : IDriverRepository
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

}
