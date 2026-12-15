using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.DAL.Interfaces;

public interface IDriverPayrollRepository
{
    /// <summary>Lấy thông tin tài xế và số đơn giao thành công trong khoảng UTC.</summary>
    IReadOnlyList<Driver> GetDriversForPayroll(DateTime fromUtc, DateTime untilUtcExclusive);
}
