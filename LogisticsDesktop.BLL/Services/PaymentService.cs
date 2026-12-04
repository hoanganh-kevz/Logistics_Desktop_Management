using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using System.ComponentModel.DataAnnotations;

namespace LogisticsDesktop.BLL.Services;

/// <summary>
/// Điều phối thanh toán: kiểm tra đơn và số tiền, giữ lần thanh toán trong DAL,
/// gọi MoMo, rồi chỉ cập nhật Paid sau khi API truy vấn xác nhận resultCode thành công.
/// </summary>
public sealed class PaymentService : IPaymentService
{
    private const decimal MinimumMomoAmount = 1_000m;
    private const decimal MaximumMomoAmount = 50_000_000m;
    private readonly IOrderRepository _orderRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly MomoGateway _momoGateway = new();

    public PaymentService(IOrderRepository orderRepository, IPaymentRepository paymentRepository)
    {
        _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
        _paymentRepository = paymentRepository ?? throw new ArgumentNullException(nameof(paymentRepository));
    }

    public async Task<Payment> CreateOrGetQrPaymentAsync(
        int orderId,
        CancellationToken cancellationToken = default)
    {
        var order = GetOrder(orderId);
        ValidateAmount(order.ShippingFee);

        var latest = _paymentRepository.GetLatestForOrder(orderId);
        if (latest?.Status == PaymentStatus.Paid)
        {
            return AddOrderCode(latest, order.OrderCode);
        }

        if (latest is { Status: PaymentStatus.Pending, QrPayload.Length: > 0 })
        {
            if (latest.Amount != order.ShippingFee)
            {
                throw new InvalidOperationException("Phí vận chuyển đã thay đổi sau khi tạo QR. Hãy kiểm tra yêu cầu thanh toán đang chờ trước.");
            }

            return AddOrderCode(latest, order.OrderCode);
        }

        // Ghi lần thanh toán vào DB trước khi gọi MoMo. Nếu mạng ngắt giữa chừng, lần bấm lại
        // sẽ dùng lại đúng OrderId/RequestId để MoMo áp dụng cơ chế idempotency.
        var payment = _paymentRepository.GetOrCreatePending(new Payment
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

        if (!string.IsNullOrWhiteSpace(payment.QrPayload))
        {
            return payment;
        }

        var createResult = await _momoGateway.CreateQrAsync(payment, cancellationToken);
        if (createResult.ResultCode != 0)
        {
            _paymentRepository.UpdateStatus(payment.Id, PaymentStatus.Failed, null, createResult.ResultCode);
            throw new InvalidOperationException(
                $"MoMo không tạo được mã thanh toán (mã {createResult.ResultCode}): {createResult.Message}");
        }

        _paymentRepository.SaveCheckoutDetails(
            payment.Id,
            createResult.QrPayload!,
            createResult.PayUrl,
            createResult.ResultCode);
        payment.QrPayload = createResult.QrPayload;
        payment.PayUrl = createResult.PayUrl;
        payment.ResultCode = createResult.ResultCode;
        return payment;
    }

    public async Task<Payment> RefreshStatusAsync(
        int orderId,
        CancellationToken cancellationToken = default)
    {
        var order = GetOrder(orderId);
        var payment = _paymentRepository.GetLatestForOrder(orderId);
        if (payment is null)
        {
            return new Payment
            {
                OrderId = order.Id,
                OrderCode = order.OrderCode,
                Amount = order.ShippingFee,
                Status = PaymentStatus.Unpaid
            };
        }

        payment.OrderCode = order.OrderCode;
        if (payment.Status is PaymentStatus.Paid or PaymentStatus.Failed)
        {
            return payment;
        }

        if (string.IsNullOrWhiteSpace(payment.QrPayload))
        {
            throw new InvalidOperationException("Lần thanh toán này chưa có mã QR. Hãy tạo mã QR trước rồi kiểm tra lại.");
        }

        var queryResult = await _momoGateway.QueryAsync(payment, cancellationToken);
        var status = queryResult.ResultCode switch
        {
            // captureWallet bật autoCapture, do đó resultCode 9000 là thành công một bước theo MoMo.
            0 or 9000 => PaymentStatus.Paid,
            // Các mã có thể tiếp tục xử lý hoặc chờ người dùng theo danh sách mã MoMo.
            10 or 11 or 12 or 13 or 20 or 21 or 22 or 40 or 41 or 42 or 43 or 45 or 47
                or 1000 or 7000 or 7002 => PaymentStatus.Pending,
            _ => PaymentStatus.Failed
        };

        _paymentRepository.UpdateStatus(payment.Id, status, queryResult.TransactionId, queryResult.ResultCode);
        payment.Status = status;
        payment.TransactionId = queryResult.TransactionId;
        payment.ResultCode = queryResult.ResultCode;
        payment.UpdatedAt = DateTime.UtcNow;
        return payment;
    }

    private Order GetOrder(int orderId)
    {
        if (orderId <= 0)
        {
            throw new ValidationException("Mã đơn hàng phải lớn hơn 0.");
        }

        return _orderRepository.GetById(orderId)
               ?? throw new KeyNotFoundException($"Không tìm thấy đơn hàng có mã {orderId}.");
    }

    private static void ValidateAmount(decimal amount)
    {
        if (amount != decimal.Truncate(amount))
        {
            throw new ValidationException("Phí vận chuyển thanh toán MoMo phải là số nguyên đồng Việt Nam.");
        }

        if (amount < MinimumMomoAmount || amount > MaximumMomoAmount)
        {
            throw new ValidationException(
                $"Số tiền thanh toán MoMo phải từ {MinimumMomoAmount:N0} đến {MaximumMomoAmount:N0} VNĐ.");
        }
    }

    private static Payment AddOrderCode(Payment payment, string orderCode)
    {
        payment.OrderCode = orderCode;
        return payment;
    }
}
