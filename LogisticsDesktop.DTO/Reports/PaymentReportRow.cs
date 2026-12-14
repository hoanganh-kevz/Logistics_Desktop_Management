namespace LogisticsDesktop.DTO.Reports;

public sealed record PaymentReportRow(string OrderCode, decimal Amount, DateTime PaidAtUtc, string? TransactionId);
