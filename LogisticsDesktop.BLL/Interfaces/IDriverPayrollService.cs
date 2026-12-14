using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Interfaces;

public interface IDriverPayrollService
{
    IReadOnlyList<DriverPayrollRow> GetPayroll(DateTime month);
}
