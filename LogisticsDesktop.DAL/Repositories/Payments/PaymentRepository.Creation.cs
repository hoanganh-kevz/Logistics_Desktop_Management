using System.Data;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class PaymentRepository
{
    private static void EnsureOrderAmountMatches(SqlConnection connection, SqlTransaction transaction, Payment payment)
    {
        const string sql = "SELECT ShippingFee FROM dbo.Orders WITH (UPDLOCK, HOLDLOCK) WHERE OrderID = @OrderID;";
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = payment.OrderId;
        if (command.ExecuteScalar() is not decimal shippingFee)
            throw new KeyNotFoundException($"Không tìm thấy đơn hàng có mã {payment.OrderId}.");
        if (shippingFee != payment.Amount)
            throw new InvalidOperationException("Phí vận chuyển vừa thay đổi. Hãy tải lại đơn hàng.");
    }

    private static Payment? FindActivePayment(SqlConnection connection, SqlTransaction transaction, int orderId)
    {
        using var command = new SqlCommand(
            $"""
            {SelectColumns}
            WHERE OrderID = @OrderID AND PaymentStatus IN (N'Pending', N'Paid')
            ORDER BY CASE WHEN PaymentStatus = N'Paid' THEN 0 ELSE 1 END, PaymentID DESC;
            """, connection, transaction);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        using var reader = command.ExecuteReader();
        return reader.Read() ? MapPayment(reader) : null;
    }

    private static void InsertPendingPayment(SqlConnection connection, SqlTransaction transaction, Payment payment)
    {
        const string sql = """
            INSERT INTO dbo.Payments
                (OrderID, Amount, PaymentStatus, Provider, MomoOrderID, RequestID)
            OUTPUT INSERTED.PaymentID, INSERTED.CreatedAt
            VALUES
                (@OrderID, @Amount, N'Pending', @Provider, @MomoOrderID, @RequestID);
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = payment.OrderId;
        AddAmountParameter(command, payment.Amount);
        command.Parameters.Add("@Provider", SqlDbType.NVarChar, 30).Value = payment.Provider;
        command.Parameters.Add("@MomoOrderID", SqlDbType.NVarChar, 200).Value = payment.MomoOrderId;
        command.Parameters.Add("@RequestID", SqlDbType.NVarChar, 50).Value = payment.RequestId;
        using var reader = command.ExecuteReader();
        if (!reader.Read())
            throw new InvalidOperationException("Không thể tạo lần thanh toán MoMo trong cơ sở dữ liệu.");
        payment.Id = reader.GetInt32(0);
        payment.CreatedAt = reader.GetDateTime(1);
    }
}
