using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using LogisticsDesktop.DTO.Reports;

namespace LogisticsDesktop.BLL.Services;

public sealed class ReportService : IReportService
{
    private readonly IReportRepository _reportRepository;

    public ReportService(IReportRepository reportRepository)
    {
        _reportRepository = reportRepository
            ?? throw new ArgumentNullException(nameof(reportRepository));
    }

    /// <summary>Tổng hợp hoạt động đặt đơn theo khách hàng trong khoảng ngày.</summary>
    public IReadOnlyList<CustomerActivityReportRow> GetCustomerActivity(
        DateTime fromDate, DateTime throughDate, string? keyword = null)
    {
        ValidateDateRange(fromDate, throughDate);
        return _reportRepository.GetCustomerActivity(fromDate.Date, throughDate.Date, NormalizeKeyword(keyword));
    }

    /// <summary>Tổng hợp khối lượng đơn được giao cho tài xế trong khoảng ngày.</summary>
    public IReadOnlyList<DriverWorkloadReportRow> GetDriverWorkload(
        DateTime fromDate, DateTime throughDate, string? keyword = null)
    {
        ValidateDateRange(fromDate, throughDate);
        return _reportRepository.GetDriverWorkload(fromDate.Date, throughDate.Date, NormalizeKeyword(keyword));
    }

    /// <summary>Đếm đơn và tổng hợp phí vận chuyển theo trạng thái.</summary>
    public IReadOnlyList<OrderStatusReportRow> GetOrderStatusSummary(
        DateTime fromDate, DateTime throughDate)
    {
        ValidateDateRange(fromDate, throughDate);
        return _reportRepository.GetOrderStatusSummary(fromDate.Date, throughDate.Date);
    }

    /// <summary>Lấy lịch sử đổi trạng thái đơn theo khoảng ngày và từ khóa.</summary>
    public IReadOnlyList<OrderHistoryReportRow> GetOrderStatusHistory(
        DateTime fromDate, DateTime throughDate, string? keyword = null)
    {
        ValidateDateRange(fromDate, throughDate);
        var fromLocal = DateTime.SpecifyKind(fromDate.Date, DateTimeKind.Local);
        var untilLocal = DateTime.SpecifyKind(throughDate.Date.AddDays(1), DateTimeKind.Local);
        return _reportRepository.GetOrderStatusHistory(
            fromLocal.ToUniversalTime(), untilLocal.ToUniversalTime(), NormalizeKeyword(keyword));
    }

    private static string? NormalizeKeyword(string? keyword)
    {
        var normalized = keyword?.Trim();
        return string.IsNullOrEmpty(normalized) ? null : normalized;
    }

    private static void ValidateDateRange(DateTime fromDate, DateTime throughDate)
    {
        if (fromDate.Date > throughDate.Date)
        {
            throw new ArgumentException("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
        }

        if (throughDate.Date == DateTime.MaxValue.Date)
        {
            throw new ArgumentOutOfRangeException(nameof(throughDate), "Ngày kết thúc vượt quá giới hạn hỗ trợ.");
        }
    }
}
