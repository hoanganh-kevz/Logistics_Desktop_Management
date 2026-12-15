using LogisticsDesktop.DTO.Reports;

namespace LogisticsDesktop.DAL.Interfaces;

public interface IReportRepository
{
    /// <summary>Tổng hợp hoạt động đặt đơn theo khách hàng trong khoảng ngày.</summary>
    IReadOnlyList<CustomerActivityReportRow> GetCustomerActivity(
        DateTime fromDate, DateTime throughDate, string? keyword);

    /// <summary>Tổng hợp khối lượng đơn được giao cho tài xế trong khoảng ngày.</summary>
    IReadOnlyList<DriverWorkloadReportRow> GetDriverWorkload(
        DateTime fromDate, DateTime throughDate, string? keyword);

    /// <summary>Đếm đơn và tổng hợp phí vận chuyển theo trạng thái.</summary>
    IReadOnlyList<OrderStatusReportRow> GetOrderStatusSummary(
        DateTime fromDate, DateTime throughDate);

    /// <summary>Truy vấn lịch sử trạng thái trong khoảng UTC nửa mở và theo từ khóa.</summary>
    IReadOnlyList<OrderHistoryReportRow> GetOrderStatusHistory(
        DateTime fromUtc, DateTime untilUtcExclusive, string? keyword);
}
