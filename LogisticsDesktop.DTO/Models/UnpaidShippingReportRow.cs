using System;
using System.Collections.Generic;
using System.Text;

namespace LogisticsDesktop.DTO.Models;

public sealed class UnpaidShippingReportRow
{
    public int OrderId { get; set; }

    public string OrderCode { get; set; } = string.Empty;

    public string CustomerName { get; set; } = string.Empty;

    public DateTime OrderDate { get; set; }

    public decimal ShippingFee { get; set; }

    public PaymentStatus PaymentStatus { get; set; }

    public string PaymentStatusText => PaymentStatus switch
    {
        PaymentStatus.Unpaid => "Chưa thanh toán",
        PaymentStatus.Pending => "Đang chờ thanh toán",
        PaymentStatus.Failed => "Thanh toán thất bại",
        PaymentStatus.Paid => "Đã thanh toán",
        _ => PaymentStatus.ToString()
    };
}
