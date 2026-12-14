using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.DAL.Interfaces;

public interface IDriverPayrollRepository
{
    IReadOnlyList<Driver> GetDriversForPayroll(DateTime fromUtc, DateTime untilUtcExclusive);
}
