using LogisticsDesktop.DTO.Reports;

namespace LogisticsDesktop.BLL.Interfaces;

public interface IReportService
{
    /// <summary>Tổng hợp hoạt động đặt đơn theo khách hàng trong khoảng ngày.</summary>
    IReadOnlyList<CustomerActivityReportRow> GetCustomerActivity(
        DateTime fromDate, DateTime throughDate, string? keyword = null);

    /// <summary>Tổng hợp khối lượng đơn được giao cho tài xế trong khoảng ngày.</summary>
    IReadOnlyList<DriverWorkloadReportRow> GetDriverWorkload(
        DateTime fromDate, DateTime throughDate, string? keyword = null);

    /// <summary>Đếm đơn và tổng hợp phí vận chuyển theo trạng thái.</summary>
    IReadOnlyList<OrderStatusReportRow> GetOrderStatusSummary(
        DateTime fromDate, DateTime throughDate);

    /// <summary>Lấy lịch sử đổi trạng thái đơn theo khoảng ngày và từ khóa.</summary>
    IReadOnlyList<OrderHistoryReportRow> GetOrderStatusHistory(
        DateTime fromDate, DateTime throughDate, string? keyword = null);
}
