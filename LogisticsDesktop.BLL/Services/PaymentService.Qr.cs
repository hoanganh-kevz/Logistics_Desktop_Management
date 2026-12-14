using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Services;

public sealed partial class PaymentService
{
    private Payment CreatePendingPayment(Order order)
    {
        // Lưu trước khi gọi MoMo để lần bấm lại dùng đúng mã yêu cầu nếu mạng gián đoạn.
        var payment = _paymentRepository.GetOrCreateActive(new Payment
        {
            OrderId = order.Id,
            OrderCode = order.OrderCode,
            Amount = order.ShippingFee,
            Status = PaymentStatus.Pending,
            Provider = "MoMo",
            MomoOrderId = $"LD{order.Id}-{Guid.NewGuid():N}",
            RequestId = Guid.NewGuid().ToString("N")
        });
        payment.OrderCode = order.OrderCode;
        return payment;
    }

    private async Task<Payment> CompleteQrRequestAsync(Order order, Payment payment, CancellationToken cancellationToken)
    {
        MomoCreateResult result;
        try
        {
            result = await _momoGateway.CreateQrAsync(payment, cancellationToken);
        }
        catch (HttpRequestException)
        {
            return GetStoredPayment(order);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return GetStoredPayment(order);
        }

        return SaveQrResult(order, payment, result);
    }

    private Payment SaveQrResult(Order order, Payment payment, MomoCreateResult result)
    {
        if (result.ResultCode == 0)
        {
            _paymentRepository.SaveCheckoutDetails(payment.Id, result.QrPayload!, result.PayUrl, result.ResultCode);
            return GetStoredPayment(order);
        }

        if (IsFinalFailure(result.ResultCode))
        {
            _paymentRepository.UpdateStatus(payment.Id, PaymentStatus.Failed, null, result.ResultCode);
            return GetStoredPayment(order);
        }

        if (result.ResultCode is 40 or 41 or 43 or 7000 or 7002)
            return GetStoredPayment(order);

        throw new InvalidOperationException($"MoMo không tạo được mã thanh toán (mã {result.ResultCode}): {result.Message}");
    }
}
