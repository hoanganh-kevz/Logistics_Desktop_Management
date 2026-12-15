using LogisticsDesktop.DTO.Reports;

namespace LogisticsDesktop.BLL.Interfaces;

public interface IDriverPayrollService
{
    /// <summary>Tính bảng lương tài xế của tháng được chọn.</summary>
    IReadOnlyList<DriverPayrollRow> GetPayroll(DateTime month);
}
