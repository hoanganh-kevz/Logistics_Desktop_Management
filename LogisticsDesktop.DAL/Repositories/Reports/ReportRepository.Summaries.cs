using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using LogisticsDesktop.DTO.Reports;
using System.Data.SqlClient;
using System.Data;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class ReportRepository
{
    /// <summary>Truy vấn lịch sử trạng thái trong khoảng UTC nửa mở và theo từ khóa.</summary>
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
        if (!Enum.TryParse<OrderStatus>(value, true, out var status) || !Enum.IsDefined(typeof(OrderStatus), status))
        {
            throw new InvalidOperationException($"Trạng thái đơn hàng '{value}' không hợp lệ trong cơ sở dữ liệu.");
        }

        return status;
    }
}
