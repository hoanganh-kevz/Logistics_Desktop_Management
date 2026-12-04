using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.DAL.Interfaces;

/// <summary>Các thao tác lưu trạng thái thanh toán bằng ADO.NET.</summary>
public interface IPaymentRepository
{
    Payment? GetLatestForOrder(int orderId);

    /// <summary>Tạo hoặc trả lại lần thanh toán Pending duy nhất của đơn hàng.</summary>
    Payment GetOrCreatePending(Payment payment);

    void SaveCheckoutDetails(int paymentId, string qrPayload, string? payUrl, int resultCode);

    void UpdateStatus(int paymentId, PaymentStatus status, string? transactionId, int? resultCode);
}
