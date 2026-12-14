namespace LogisticsDesktop.DTO.Models;

/// <summary>Trạng thái thanh toán được lưu độc lập với trạng thái vận chuyển của đơn hàng.</summary>
public enum PaymentStatus
{
    Unpaid,
    Pending,
    Paid,
    Failed
}

/// <summary>
/// DTO cho một lần thanh toán phí vận chuyển qua MoMo. DTO chỉ mang dữ liệu giữa các lớp,
/// không chứa khóa bí mật hay logic gọi HTTP.
/// </summary>
public sealed class Payment
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public string Provider { get; set; } = "MoMo";
    public string MomoOrderId { get; set; } = string.Empty;
    public string RequestId { get; set; } = string.Empty;
    public string? QrPayload { get; set; }
    public string? PayUrl { get; set; }
    public string? TransactionId { get; set; }
    public int? ResultCode { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
