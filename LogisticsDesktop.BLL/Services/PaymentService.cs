using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using LogisticsDesktop.DTO.Reports;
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
        var latest = _paymentRepository.GetLatestForOrder(orderId);
        if (latest?.Status == PaymentStatus.Paid)
        {
            return AddOrderCode(latest, order.OrderCode);
        }

        ValidateAmount(order.ShippingFee);
        _momoGateway.ValidateConfiguration();

        // Ghi lần thanh toán vào DB trước khi gọi MoMo. Nếu mạng ngắt giữa chừng, lần bấm lại
        // sẽ dùng lại đúng OrderId/RequestId để MoMo áp dụng cơ chế idempotency.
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

        if (payment.Status == PaymentStatus.Paid || !string.IsNullOrWhiteSpace(payment.QrPayload))
        {
            return payment;
        }

        MomoCreateResult createResult;
        try
        {
            createResult = await _momoGateway.CreateQrAsync(payment, cancellationToken);
        }
        catch (HttpRequestException)
        {
            // Có thể MoMo đã nhận yêu cầu. Giữ mã đã lưu để truy vấn hoặc gửi lại cùng yêu cầu.
            return GetStoredPayment(order);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return GetStoredPayment(order);
        }

        if (createResult.ResultCode != 0)
        {
            if (IsFinalFailure(createResult.ResultCode))
            {
                _paymentRepository.UpdateStatus(payment.Id, PaymentStatus.Failed, null, createResult.ResultCode);
                return GetStoredPayment(order);
            }

            if (createResult.ResultCode is 40 or 41 or 43 or 7000 or 7002)
            {
                return GetStoredPayment(order);
            }

            throw new InvalidOperationException(
                $"MoMo không tạo được mã thanh toán (mã {createResult.ResultCode}): {createResult.Message}");
        }

        _paymentRepository.SaveCheckoutDetails(
            payment.Id,
            createResult.QrPayload!,
            createResult.PayUrl,
            createResult.ResultCode);
        return GetStoredPayment(order);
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

        var queryResult = await _momoGateway.QueryAsync(payment, cancellationToken);
        var status = queryResult.ResultCode switch
        {
            // captureWallet bật autoCapture, do đó resultCode 9000 là thành công một bước theo MoMo.
            0 or 9000 => PaymentStatus.Paid,
            _ when IsFinalFailure(queryResult.ResultCode) => PaymentStatus.Failed,
            _ => PaymentStatus.Pending
        };

        if (status == PaymentStatus.Paid && string.IsNullOrWhiteSpace(queryResult.TransactionId))
        {
            throw new InvalidOperationException("MoMo chưa trả mã giao dịch để đối soát. Vui lòng kiểm tra lại.");
        }

        _paymentRepository.UpdateStatus(payment.Id, status, queryResult.TransactionId, queryResult.ResultCode);
        return GetStoredPayment(order);
    }

    public IReadOnlyList<PaymentReportRow> GetPaidPayments(DateOnly from, DateOnly through, string? orderCode)
    {
        if (from > through || through == DateOnly.MaxValue)
        {
            throw new ValidationException("Khoảng ngày báo cáo không hợp lệ.");
        }

        var keyword = orderCode?.Trim();
        if (keyword?.Length > 50)
        {
            throw new ValidationException("Mã vận đơn không được vượt quá 50 ký tự.");
        }

        // Bộ lọc gồm cả ngày cuối theo giờ trên máy, trong khi thời điểm xác nhận lưu theo UTC.
        var fromUtc = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();
        var untilUtc = through.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();
        return _paymentRepository.GetPaidPayments(fromUtc, untilUtc, string.IsNullOrEmpty(keyword) ? null : keyword);
    }

    // Chỉ mã lỗi kết thúc đã biết mới cho phép tạo một giao dịch mới. Mã mới hoặc lỗi hệ thống giữ lần cũ.
    private static bool IsFinalFailure(int resultCode) =>
        resultCode is 98 or 1001 or 1002 or 1003 or 1004 or 1005 or 1006 or 1007 or 1017 or 1026 or 2019
            or 4001 or 4002 or 4100;

    private Payment GetStoredPayment(Order order) =>
        AddOrderCode(_paymentRepository.GetLatestForOrder(order.Id)
            ?? throw new InvalidOperationException("Không tìm thấy dữ liệu thanh toán đã lưu."), order.OrderCode);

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
