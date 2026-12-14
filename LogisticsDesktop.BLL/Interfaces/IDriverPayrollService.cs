using LogisticsDesktop.DTO.Reports;

namespace LogisticsDesktop.BLL.Interfaces;

public interface IDriverPayrollService
{
    IReadOnlyList<DriverPayrollRow> GetPayroll(DateTime month);
}
