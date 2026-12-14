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
public sealed partial class PaymentRepository : IPaymentRepository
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
        EnsureOrderAmountMatches(connection, transaction, payment);
        var existing = FindActivePayment(connection, transaction, payment.OrderId);
        if (existing is not null)
        {
            transaction.Commit();
            if (existing.Status == PaymentStatus.Pending && existing.Amount != payment.Amount)
                throw new InvalidOperationException(
                    "Đơn hàng đang có một yêu cầu MoMo chưa hoàn tất với số tiền khác. Hãy kiểm tra hoặc hoàn tất yêu cầu cũ trước.");
            return existing;
        }
        InsertPendingPayment(connection, transaction, payment);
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

}
