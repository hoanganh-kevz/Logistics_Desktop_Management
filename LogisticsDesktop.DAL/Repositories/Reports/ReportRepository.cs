using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using LogisticsDesktop.DTO.Reports;
using System.Data.SqlClient;
using System.Data;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class ReportRepository : IReportRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public ReportRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory
            ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    /// <summary>Tổng hợp hoạt động đặt đơn theo khách hàng trong khoảng ngày.</summary>
    public IReadOnlyList<CustomerActivityReportRow> GetCustomerActivity(
        DateTime fromDate, DateTime throughDate, string? keyword)
    {
        const string sql = """
            SELECT c.CustomerID, c.CustomerName, c.Phone,
                   COUNT(o.OrderID) AS TotalOrders,
                   SUM(CASE WHEN o.Status = N'Delivered' THEN 1 ELSE 0 END) AS DeliveredOrders,
                   SUM(CASE WHEN o.Status = N'Cancelled' THEN 1 ELSE 0 END) AS CancelledOrders,
                   COALESCE(SUM(o.ShippingFee), 0) AS TotalShippingFee,
                   MAX(o.OrderDate) AS LastOrderDate
            FROM dbo.Customers AS c
            LEFT JOIN dbo.Orders AS o
                ON o.CustomerID = c.CustomerID
               AND o.OrderDate >= @FromDate
               AND o.OrderDate < @EndDateExclusive
            WHERE (@Keyword IS NULL OR c.CustomerName LIKE @Keyword OR c.Phone LIKE @Keyword)
            GROUP BY c.CustomerID, c.CustomerName, c.Phone
            ORDER BY TotalOrders DESC, c.CustomerName;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = CreateDateRangeCommand(sql, connection, fromDate, throughDate);
        AddKeyword(command, keyword);
        connection.Open();

        var rows = new List<CustomerActivityReportRow>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var lastOrderOrdinal = reader.GetOrdinal("LastOrderDate");
            rows.Add(new CustomerActivityReportRow
            {
                CustomerId = reader.GetInt32(reader.GetOrdinal("CustomerID")),
                CustomerName = reader.GetString(reader.GetOrdinal("CustomerName")),
                Phone = reader.GetString(reader.GetOrdinal("Phone")),
                TotalOrders = reader.GetInt32(reader.GetOrdinal("TotalOrders")),
                DeliveredOrders = reader.GetInt32(reader.GetOrdinal("DeliveredOrders")),
                CancelledOrders = reader.GetInt32(reader.GetOrdinal("CancelledOrders")),
                TotalShippingFee = reader.GetDecimal(reader.GetOrdinal("TotalShippingFee")),
                LastOrderDate = reader.IsDBNull(lastOrderOrdinal) ? null : reader.GetDateTime(lastOrderOrdinal)
            });
        }

        return rows.AsReadOnly();
    }

    /// <summary>Tổng hợp khối lượng đơn được giao cho tài xế trong khoảng ngày.</summary>
    public IReadOnlyList<DriverWorkloadReportRow> GetDriverWorkload(
        DateTime fromDate, DateTime throughDate, string? keyword)
    {
        const string sql = """
            SELECT d.DriverID, d.FullName, d.PhoneNumber,
                   COUNT(o.OrderID) AS AssignedOrders,
                   SUM(CASE WHEN o.Status IN (N'Pending', N'Confirmed', N'InTransit') THEN 1 ELSE 0 END) AS InProgressOrders,
                   SUM(CASE WHEN o.Status = N'Delivered' THEN 1 ELSE 0 END) AS DeliveredOrders,
                   SUM(CASE WHEN o.Status = N'Cancelled' THEN 1 ELSE 0 END) AS CancelledOrders
            FROM dbo.Drivers AS d
            LEFT JOIN dbo.Orders AS o
                ON o.DriverID = d.DriverID
               AND o.OrderDate >= @FromDate
               AND o.OrderDate < @EndDateExclusive
            WHERE (@Keyword IS NULL OR d.FullName LIKE @Keyword OR d.PhoneNumber LIKE @Keyword)
            GROUP BY d.DriverID, d.FullName, d.PhoneNumber
            ORDER BY AssignedOrders DESC, d.FullName;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = CreateDateRangeCommand(sql, connection, fromDate, throughDate);
        AddKeyword(command, keyword);
        connection.Open();

        var rows = new List<DriverWorkloadReportRow>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            rows.Add(new DriverWorkloadReportRow
            {
                DriverId = reader.GetInt32(reader.GetOrdinal("DriverID")),
                DriverName = reader.GetString(reader.GetOrdinal("FullName")),
                PhoneNumber = reader.GetString(reader.GetOrdinal("PhoneNumber")),
                AssignedOrders = reader.GetInt32(reader.GetOrdinal("AssignedOrders")),
                InProgressOrders = reader.GetInt32(reader.GetOrdinal("InProgressOrders")),
                DeliveredOrders = reader.GetInt32(reader.GetOrdinal("DeliveredOrders")),
                CancelledOrders = reader.GetInt32(reader.GetOrdinal("CancelledOrders"))
            });
        }

        return rows.AsReadOnly();
    }

    /// <summary>Đếm đơn và tổng hợp phí vận chuyển theo trạng thái.</summary>
    public IReadOnlyList<OrderStatusReportRow> GetOrderStatusSummary(
        DateTime fromDate, DateTime throughDate)
    {
        const string sql = """
            SELECT Status, COUNT(*) AS OrderCount, SUM(ShippingFee) AS TotalShippingFee
            FROM dbo.Orders
            WHERE OrderDate >= @FromDate AND OrderDate < @EndDateExclusive
            GROUP BY Status
            ORDER BY CASE Status
                WHEN N'Pending' THEN 1
                WHEN N'Confirmed' THEN 2
                WHEN N'InTransit' THEN 3
                WHEN N'Delivered' THEN 4
                WHEN N'Cancelled' THEN 5
                ELSE 6
            END;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = CreateDateRangeCommand(sql, connection, fromDate, throughDate);
        connection.Open();

        var rows = new List<OrderStatusReportRow>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            if (!Enum.TryParse<OrderStatus>(reader.GetString(reader.GetOrdinal("Status")), true, out var status)
                || !Enum.IsDefined(typeof(OrderStatus), status))
            {
                throw new InvalidOperationException("Cơ sở dữ liệu chứa trạng thái đơn hàng không hợp lệ.");
            }

            rows.Add(new OrderStatusReportRow
            {
                Status = status,
                OrderCount = reader.GetInt32(reader.GetOrdinal("OrderCount")),
                TotalShippingFee = reader.GetDecimal(reader.GetOrdinal("TotalShippingFee"))
            });
        }

        return rows.AsReadOnly();
    }

}
