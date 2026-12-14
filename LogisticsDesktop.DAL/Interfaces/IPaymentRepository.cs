using LogisticsDesktop.DTO.Models;
using LogisticsDesktop.DTO.Reports;

namespace LogisticsDesktop.DAL.Interfaces;

/// <summary>Các thao tác lưu trạng thái thanh toán bằng ADO.NET.</summary>
public interface IPaymentRepository
{
    Payment? GetLatestForOrder(int orderId);

    /// <summary>Tạo yêu cầu mới hoặc trả lại giao dịch đang chờ hay đã thanh toán.</summary>
    Payment GetOrCreateActive(Payment payment);

    void SaveCheckoutDetails(int paymentId, string qrPayload, string? payUrl, int resultCode);

    void UpdateStatus(int paymentId, PaymentStatus status, string? transactionId, int? resultCode);

    IReadOnlyList<PaymentReportRow> GetPaidPayments(DateTime fromUtc, DateTime untilUtc, string? orderCode);
}
