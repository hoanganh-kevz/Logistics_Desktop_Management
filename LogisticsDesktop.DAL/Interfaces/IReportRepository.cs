using LogisticsDesktop.DTO.Reports;

namespace LogisticsDesktop.DAL.Interfaces;

public interface IReportRepository
{
    IReadOnlyList<CustomerActivityReportRow> GetCustomerActivity(
        DateTime fromDate, DateTime throughDate, string? keyword);

    IReadOnlyList<DriverWorkloadReportRow> GetDriverWorkload(
        DateTime fromDate, DateTime throughDate, string? keyword);

    IReadOnlyList<OrderStatusReportRow> GetOrderStatusSummary(
        DateTime fromDate, DateTime throughDate);

    IReadOnlyList<OrderHistoryReportRow> GetOrderStatusHistory(
        DateTime fromUtc, DateTime untilUtcExclusive, string? keyword);

    IReadOnlyList<UnpaidShippingReportRow> GetUnpaidShippingFees(
        DateTime fromDate, DateTime throughDate, string? keyword);
}
