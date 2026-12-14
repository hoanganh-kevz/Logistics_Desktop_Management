using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using LogisticsDesktop.DTO.Reports;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LogisticsDesktop.DAL.Repositories;

public sealed class ReportRepository : IReportRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public ReportRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory
            ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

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
                || !Enum.IsDefined(status))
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

    public IReadOnlyList<OrderHistoryReportRow> GetOrderStatusHistory(
        DateTime fromUtc, DateTime untilUtcExclusive, string? keyword)
    {
        const string sql = """
            SELECT o.OrderCode, c.CustomerName, h.PreviousStatus, h.NewStatus, h.ChangedAt, h.Note
            FROM dbo.OrderStatusHistory AS h
            INNER JOIN dbo.Orders AS o ON o.OrderID = h.OrderID
            INNER JOIN dbo.Customers AS c ON c.CustomerID = o.CustomerID
            WHERE h.ChangedAt >= @FromDate
              AND h.ChangedAt < @EndDateExclusive
              AND (@Keyword IS NULL OR o.OrderCode LIKE @Keyword OR c.CustomerName LIKE @Keyword)
            ORDER BY h.ChangedAt DESC, h.HistoryID DESC;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@FromDate", SqlDbType.DateTime2).Value = fromUtc;
        command.Parameters.Add("@EndDateExclusive", SqlDbType.DateTime2).Value = untilUtcExclusive;
        AddKeyword(command, keyword);
        connection.Open();

        var rows = new List<OrderHistoryReportRow>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var previousStatusOrdinal = reader.GetOrdinal("PreviousStatus");
            var previousStatus = reader.IsDBNull(previousStatusOrdinal)
                ? (OrderStatus?)null
                : ParseOrderStatus(reader.GetString(previousStatusOrdinal));
            var noteOrdinal = reader.GetOrdinal("Note");
            rows.Add(new OrderHistoryReportRow
            {
                OrderCode = reader.GetString(reader.GetOrdinal("OrderCode")),
                CustomerName = reader.GetString(reader.GetOrdinal("CustomerName")),
                PreviousStatus = previousStatus,
                NewStatus = ParseOrderStatus(reader.GetString(reader.GetOrdinal("NewStatus"))),
                ChangedAt = DateTime.SpecifyKind(
                    reader.GetDateTime(reader.GetOrdinal("ChangedAt")), DateTimeKind.Utc).ToLocalTime(),
                Note = reader.IsDBNull(noteOrdinal) ? null : reader.GetString(noteOrdinal)
            });
        }

        return rows.AsReadOnly();
    }

    public IReadOnlyList<UnpaidShippingReportRow> GetUnpaidShippingFees(
        DateTime fromDate, DateTime throughDate, string? keyword)
    {
        const string sql = """
            SELECT o.OrderID, o.OrderCode, c.CustomerName, o.OrderDate, o.ShippingFee,
                   COALESCE(latestPayment.PaymentStatus, N'Unpaid') AS PaymentStatus
            FROM dbo.Orders AS o
            INNER JOIN dbo.Customers AS c ON c.CustomerID = o.CustomerID
            OUTER APPLY
            (
                SELECT TOP (1) p.PaymentStatus
                FROM dbo.Payments AS p
                WHERE p.OrderID = o.OrderID
                ORDER BY p.PaymentID DESC
            ) AS latestPayment
            WHERE o.Status <> N'Cancelled'
              AND o.ShippingFee > 0
              AND o.OrderDate >= @FromDate
              AND o.OrderDate < @EndDateExclusive
              AND NOT EXISTS
              (
                  SELECT 1 FROM dbo.Payments AS paid
                  WHERE paid.OrderID = o.OrderID AND paid.PaymentStatus = N'Paid'
              )
              AND (@Keyword IS NULL OR o.OrderCode LIKE @Keyword OR c.CustomerName LIKE @Keyword)
            ORDER BY o.OrderDate DESC, o.OrderID DESC;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = CreateDateRangeCommand(sql, connection, fromDate, throughDate);
        AddKeyword(command, keyword);
        connection.Open();

        var rows = new List<UnpaidShippingReportRow>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var paymentStatusText = reader.GetString(reader.GetOrdinal("PaymentStatus"));
            if (!Enum.TryParse<PaymentStatus>(paymentStatusText, true, out var paymentStatus)
                || !Enum.IsDefined(paymentStatus))
            {
                paymentStatus = PaymentStatus.Unpaid;
            }

            rows.Add(new UnpaidShippingReportRow
            {
                OrderId = reader.GetInt32(reader.GetOrdinal("OrderID")),
                OrderCode = reader.GetString(reader.GetOrdinal("OrderCode")),
                CustomerName = reader.GetString(reader.GetOrdinal("CustomerName")),
                OrderDate = reader.GetDateTime(reader.GetOrdinal("OrderDate")),
                ShippingFee = reader.GetDecimal(reader.GetOrdinal("ShippingFee")),
                PaymentStatus = paymentStatus
            });
        }

        return rows.AsReadOnly();
    }

    private static SqlCommand CreateDateRangeCommand(
        string sql, SqlConnection connection, DateTime fromDate, DateTime throughDate)
    {
        var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@FromDate", SqlDbType.DateTime2).Value = fromDate.Date;
        command.Parameters.Add("@EndDateExclusive", SqlDbType.DateTime2).Value = throughDate.Date.AddDays(1);
        return command;
    }

    private static void AddKeyword(SqlCommand command, string? keyword)
    {
        var parameter = command.Parameters.Add("@Keyword", SqlDbType.NVarChar, 255);
        parameter.Value = string.IsNullOrWhiteSpace(keyword) ? DBNull.Value : $"%{keyword}%";
    }

    private static OrderStatus ParseOrderStatus(string value)
    {
        if (!Enum.TryParse<OrderStatus>(value, true, out var status) || !Enum.IsDefined(status))
        {
            throw new InvalidOperationException($"Trạng thái đơn hàng '{value}' không hợp lệ trong cơ sở dữ liệu.");
        }

        return status;
    }
}
