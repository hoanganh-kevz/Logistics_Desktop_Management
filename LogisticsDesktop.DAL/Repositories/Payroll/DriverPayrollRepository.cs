using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LogisticsDesktop.DAL.Repositories;

public sealed class DriverPayrollRepository : IDriverPayrollRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public DriverPayrollRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory
            ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    /// <summary>Lấy thông tin tài xế và số đơn giao thành công trong khoảng UTC.</summary>
    public IReadOnlyList<Driver> GetDriversForPayroll(DateTime fromUtc, DateTime untilUtcExclusive)
    {
        const string sql = """
            SELECT d.DriverID, d.FullName, d.PhoneNumber, d.LicenseNumber, d.IsActive,
                   d.BaseSalary, d.FuelAllowance, d.BonusPerDelivery,
                   COUNT(DISTINCT history.OrderID) AS CompletedDeliveryCount
            FROM dbo.Drivers AS d
            LEFT JOIN dbo.Orders AS orderRow ON orderRow.DriverID = d.DriverID
            LEFT JOIN dbo.OrderStatusHistory AS history
                ON history.OrderID = orderRow.OrderID
               AND history.NewStatus = N'Delivered'
               AND history.ChangedAt >= @FromUtc
               AND history.ChangedAt < @UntilUtcExclusive
            GROUP BY d.DriverID, d.FullName, d.PhoneNumber, d.LicenseNumber, d.IsActive,
                     d.BaseSalary, d.FuelAllowance, d.BonusPerDelivery
            ORDER BY d.FullName, d.DriverID;
            """;

        var drivers = new List<Driver>();

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@FromUtc", SqlDbType.DateTime2).Value = fromUtc;
        command.Parameters.Add("@UntilUtcExclusive", SqlDbType.DateTime2).Value = untilUtcExclusive;

        connection.Open();
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            drivers.Add(new Driver
            {
                Id = reader.GetInt32(reader.GetOrdinal("DriverID")),
                FullName = reader.GetString(reader.GetOrdinal("FullName")),
                PhoneNumber = reader.GetString(reader.GetOrdinal("PhoneNumber")),
                LicenseNumber = reader.GetString(reader.GetOrdinal("LicenseNumber")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                BaseSalary = reader.GetDecimal(reader.GetOrdinal("BaseSalary")),
                FuelAllowance = reader.GetDecimal(reader.GetOrdinal("FuelAllowance")),
                BonusPerDelivery = reader.GetDecimal(reader.GetOrdinal("BonusPerDelivery")),
                CompletedDeliveryCount = reader.GetInt32(reader.GetOrdinal("CompletedDeliveryCount"))
            });
        }

        return drivers.AsReadOnly();
    }
}
