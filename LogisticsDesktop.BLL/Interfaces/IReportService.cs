using LogisticsDesktop.DTO.Reports;

namespace LogisticsDesktop.BLL.Interfaces;

public interface IReportService
{
    IReadOnlyList<CustomerActivityReportRow> GetCustomerActivity(
        DateTime fromDate, DateTime throughDate, string? keyword = null);

    IReadOnlyList<DriverWorkloadReportRow> GetDriverWorkload(
        DateTime fromDate, DateTime throughDate, string? keyword = null);

    IReadOnlyList<OrderStatusReportRow> GetOrderStatusSummary(
        DateTime fromDate, DateTime throughDate);

    IReadOnlyList<OrderHistoryReportRow> GetOrderStatusHistory(
        DateTime fromDate, DateTime throughDate, string? keyword = null);

    IReadOnlyList<UnpaidShippingReportRow> GetUnpaidShippingFees(
        DateTime fromDate, DateTime throughDate, string? keyword = null);
}
