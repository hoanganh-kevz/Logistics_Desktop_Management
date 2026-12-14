using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using LogisticsDesktop.DTO.Reports;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LogisticsDesktop.DAL.Repositories;

/// <summary>
/// Lưu các lần thanh toán bằng ADO.NET. Tất cả câu lệnh đều dùng tham số và cập nhật trạng thái
/// trong SQL để không phụ thuộc dữ liệu hiển thị ở giao diện.
/// </summary>
public sealed class PaymentRepository : IPaymentRepository
{
    private const string SelectColumns = """
        SELECT PaymentID, OrderID, Amount, PaymentStatus, Provider, MomoOrderID, RequestID,
               QrPayload, PayUrl, TransactionID, ResultCode, CreatedAt, UpdatedAt
        FROM dbo.Payments
        """;

    private readonly DbConnectionFactory _connectionFactory;

    public PaymentRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public Payment? GetLatestForOrder(int orderId)
    {
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(
            $"{SelectColumns} WHERE OrderID = @OrderID ORDER BY PaymentID DESC;", connection);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        connection.Open();
        using var reader = command.ExecuteReader();
        return reader.Read() ? MapPayment(reader) : null;
    }

    /// <summary>
    /// Chỉ cho phép một lần thanh toán Pending cho mỗi đơn hàng. Khóa hàng Orders tuần tự hóa
    /// các lần bấm gần như đồng thời; chỉ mục lọc trong SQL là lớp bảo vệ bổ sung.
    /// </summary>
    public Payment GetOrCreateActive(Payment payment)
    {
        ArgumentNullException.ThrowIfNull(payment);

        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        using (var orderLock = new SqlCommand(
                   "SELECT ShippingFee FROM dbo.Orders WITH (UPDLOCK, HOLDLOCK) WHERE OrderID = @OrderID;",
                   connection, transaction))
        {
            orderLock.Parameters.Add("@OrderID", SqlDbType.Int).Value = payment.OrderId;
            if (orderLock.ExecuteScalar() is not decimal shippingFee)
            {
                throw new KeyNotFoundException($"Không tìm thấy đơn hàng có mã {payment.OrderId}.");
            }

            if (shippingFee != payment.Amount)
            {
                throw new InvalidOperationException("Phí vận chuyển vừa thay đổi. Hãy tải lại đơn hàng.");
            }
        }

        using (var pendingCommand = new SqlCommand(
                   $"""
                   {SelectColumns}
                   WHERE OrderID = @OrderID AND PaymentStatus IN (N'Pending', N'Paid')
                   ORDER BY CASE WHEN PaymentStatus = N'Paid' THEN 0 ELSE 1 END, PaymentID DESC;
                   """,
                   connection, transaction))
        {
            pendingCommand.Parameters.Add("@OrderID", SqlDbType.Int).Value = payment.OrderId;
            using var reader = pendingCommand.ExecuteReader();
            if (reader.Read())
            {
                var existing = MapPayment(reader);
                reader.Close();
                transaction.Commit();
                if (existing.Status == PaymentStatus.Pending && existing.Amount != payment.Amount)
                {
                    throw new InvalidOperationException(
                        "Đơn hàng đang có một yêu cầu MoMo chưa hoàn tất với số tiền khác. Hãy kiểm tra hoặc hoàn tất yêu cầu cũ trước.");
                }

                return existing;
            }
        }

        const string insertSql = """
            INSERT INTO dbo.Payments
                (OrderID, Amount, PaymentStatus, Provider, MomoOrderID, RequestID)
            OUTPUT INSERTED.PaymentID, INSERTED.CreatedAt
            VALUES
                (@OrderID, @Amount, N'Pending', @Provider, @MomoOrderID, @RequestID);
            """;

        using (var insert = new SqlCommand(insertSql, connection, transaction))
        {
            insert.Parameters.Add("@OrderID", SqlDbType.Int).Value = payment.OrderId;
            AddAmountParameter(insert, payment.Amount);
            insert.Parameters.Add("@Provider", SqlDbType.NVarChar, 30).Value = payment.Provider;
            insert.Parameters.Add("@MomoOrderID", SqlDbType.NVarChar, 200).Value = payment.MomoOrderId;
            insert.Parameters.Add("@RequestID", SqlDbType.NVarChar, 50).Value = payment.RequestId;
            using var reader = insert.ExecuteReader();
            if (!reader.Read())
            {
                throw new InvalidOperationException("Không thể tạo lần thanh toán MoMo trong cơ sở dữ liệu.");
            }

            payment.Id = reader.GetInt32(0);
            payment.CreatedAt = reader.GetDateTime(1);
        }

        transaction.Commit();
        return payment;
    }

    public void SaveCheckoutDetails(int paymentId, string qrPayload, string? payUrl, int resultCode)
    {
        const string sql = """
            UPDATE dbo.Payments
            SET QrPayload = @QrPayload, PayUrl = @PayUrl, ResultCode = COALESCE(ResultCode, @ResultCode),
                UpdatedAt = SYSUTCDATETIME()
            WHERE PaymentID = @PaymentID AND PaymentStatus = N'Pending' AND QrPayload IS NULL;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@QrPayload", SqlDbType.NVarChar, -1).Value = qrPayload;
        command.Parameters.Add("@PayUrl", SqlDbType.NVarChar, 1000).Value = (object?)payUrl ?? DBNull.Value;
        command.Parameters.Add("@ResultCode", SqlDbType.Int).Value = resultCode;
        command.Parameters.Add("@PaymentID", SqlDbType.Int).Value = paymentId;
        connection.Open();
        // Máy khác có thể vừa lưu cùng QR hoặc đã xác nhận giao dịch. BLL đọc lại bản ghi sau khi cập nhật.
        command.ExecuteNonQuery();
    }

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
