namespace LogisticsDesktop.DTO.Models;

public sealed record PaymentReportRow(string OrderCode, decimal Amount, DateTime PaidAtUtc, string? TransactionId);
