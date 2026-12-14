using LogisticsDesktop.DTO.Models;
using LogisticsDesktop.DTO.Reports;

namespace LogisticsDesktop.BLL.Interfaces;

/// <summary>Luồng nghiệp vụ tạo mã QR và xác nhận kết quả thanh toán MoMo.</summary>
public interface IPaymentService
{
    Task<Payment> CreateOrGetQrPaymentAsync(int orderId, CancellationToken cancellationToken = default);

    Task<Payment> RefreshStatusAsync(int orderId, CancellationToken cancellationToken = default);

    IReadOnlyList<PaymentReportRow> GetPaidPayments(DateOnly from, DateOnly through, string? orderCode);
}
