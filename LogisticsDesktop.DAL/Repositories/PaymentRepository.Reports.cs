using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using LogisticsDesktop.DTO.Reports;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class PaymentRepository
{
    public void UpdateStatus(int paymentId, PaymentStatus status, string? transactionId, int? resultCode)
    {
        if (status == PaymentStatus.Unpaid)
        {
            throw new ArgumentOutOfRangeException(nameof(status), "Lần thanh toán không được chuyển về trạng thái Unpaid.");
        }

        const string sql = """
            UPDATE dbo.Payments
            SET PaymentStatus = @PaymentStatus, TransactionID = @TransactionID,
                ResultCode = @ResultCode, UpdatedAt = SYSUTCDATETIME(),
                PaidAt = CASE WHEN @PaymentStatus = N'Paid' THEN SYSUTCDATETIME() ELSE PaidAt END
            WHERE PaymentID = @PaymentID AND PaymentStatus = N'Pending';
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@PaymentStatus", SqlDbType.NVarChar, 20).Value = status.ToString();
        command.Parameters.Add("@TransactionID", SqlDbType.NVarChar, 50).Value = (object?)transactionId ?? DBNull.Value;
        command.Parameters.Add("@ResultCode", SqlDbType.Int).Value = (object?)resultCode ?? DBNull.Value;
        command.Parameters.Add("@PaymentID", SqlDbType.Int).Value = paymentId;
        connection.Open();
        // Trạng thái cuối giữ nguyên khi phản hồi truy vấn khác đến muộn.
        command.ExecuteNonQuery();
    }

    public IReadOnlyList<PaymentReportRow> GetPaidPayments(DateTime fromUtc, DateTime untilUtc, string? orderCode)
    {
        const string sql = """
            SELECT o.OrderCode, p.Amount, p.PaidAt, p.TransactionID
            FROM dbo.Payments AS p
            INNER JOIN dbo.Orders AS o ON o.OrderID = p.OrderID
            WHERE p.PaymentStatus = N'Paid' AND p.Provider = N'MoMo'
              AND p.PaidAt >= @FromUtc AND p.PaidAt < @UntilUtc
              AND (@OrderCode IS NULL OR CHARINDEX(@OrderCode, o.OrderCode) > 0)
            ORDER BY p.PaidAt DESC, p.PaymentID DESC;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@FromUtc", SqlDbType.DateTime2).Value = fromUtc;
        command.Parameters.Add("@UntilUtc", SqlDbType.DateTime2).Value = untilUtc;
        command.Parameters.Add("@OrderCode", SqlDbType.NVarChar, 50).Value = (object?)orderCode ?? DBNull.Value;
        var rows = new List<PaymentReportRow>();
        try
        {
            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                rows.Add(new PaymentReportRow(reader.GetString(0), reader.GetDecimal(1),
                    DateTime.SpecifyKind(reader.GetDateTime(2), DateTimeKind.Utc),
                    reader.IsDBNull(3) ? null : reader.GetString(3)));
            }
        }
        catch (SqlException exception) when (exception.Number == 208)
        {
            throw new InvalidOperationException(
                "Không tìm thấy bảng dbo.Payments trong database đang kết nối. " +
                "Hãy chạy Database/CreateDatabase.sql trên đúng database; nếu có LOGISTICS_SQLSERVER_CONNECTION_STRING, " +
                "hãy kiểm tra phần Database=... đang trỏ đến LogisticsDesktopDB.",
                exception);
        }

        return rows.AsReadOnly();
    }

    private static void AddAmountParameter(SqlCommand command, decimal amount)
    {
        var parameter = command.Parameters.Add("@Amount", SqlDbType.Decimal);
        parameter.Precision = 18;
        parameter.Scale = 2;
        parameter.Value = amount;
    }

    private static Payment MapPayment(SqlDataReader reader)
    {
        var statusText = reader.GetString(reader.GetOrdinal("PaymentStatus"));
        if (!Enum.TryParse<PaymentStatus>(statusText, true, out var status) || !Enum.IsDefined(status))
        {
            throw new InvalidOperationException($"Trạng thái thanh toán '{statusText}' không hợp lệ.");
        }

        var qrOrdinal = reader.GetOrdinal("QrPayload");
        var payUrlOrdinal = reader.GetOrdinal("PayUrl");
        var transactionOrdinal = reader.GetOrdinal("TransactionID");
        var resultOrdinal = reader.GetOrdinal("ResultCode");
        var updatedOrdinal = reader.GetOrdinal("UpdatedAt");

        return new Payment
        {
            Id = reader.GetInt32(reader.GetOrdinal("PaymentID")),
            OrderId = reader.GetInt32(reader.GetOrdinal("OrderID")),
            Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
            Status = status,
            Provider = reader.GetString(reader.GetOrdinal("Provider")),
            MomoOrderId = reader.GetString(reader.GetOrdinal("MomoOrderID")),
            RequestId = reader.GetString(reader.GetOrdinal("RequestID")),
            QrPayload = reader.IsDBNull(qrOrdinal) ? null : reader.GetString(qrOrdinal),
            PayUrl = reader.IsDBNull(payUrlOrdinal) ? null : reader.GetString(payUrlOrdinal),
            TransactionId = reader.IsDBNull(transactionOrdinal) ? null : reader.GetString(transactionOrdinal),
            ResultCode = reader.IsDBNull(resultOrdinal) ? null : reader.GetInt32(resultOrdinal),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
            UpdatedAt = reader.IsDBNull(updatedOrdinal) ? null : reader.GetDateTime(updatedOrdinal)
        };
    }
}
