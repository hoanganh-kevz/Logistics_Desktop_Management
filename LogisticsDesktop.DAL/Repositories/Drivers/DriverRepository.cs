
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using System.Data.SqlClient;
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

    /// <summary>Lấy toàn bộ tài xế để tra cứu.</summary>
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

    /// <summary>Tìm tài xế theo từ khóa.</summary>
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

    /// <summary>Lưu tài xế mới; trả về mã được cấp.</summary>
    public int Add(Driver driver)
    {
        if (driver is null) throw new ArgumentNullException(nameof(driver));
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

    /// <summary>Cập nhật tài xế.</summary>
    public void Update(Driver driver)
    {
        if (driver is null) throw new ArgumentNullException(nameof(driver));
        ValidateDriver(driver);

        EnsureLicenseNumberNotExists(
            driver.LicenseNumber,
            driver.Id);

        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            LockDriverForUpdate(connection, transaction, driver.Id);
            if (!driver.IsActive)
                EnsureDriverHasNoActiveAssignment(connection, transaction, driver.Id);
            UpdateDriverRow(connection, transaction, driver);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

}
