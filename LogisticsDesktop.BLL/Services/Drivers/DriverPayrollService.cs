using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using LogisticsDesktop.DTO.Reports;

namespace LogisticsDesktop.BLL.Services;

public sealed class DriverPayrollService : IDriverPayrollService
{
    private readonly IDriverPayrollRepository _payrollRepository;

    public DriverPayrollService(IDriverPayrollRepository payrollRepository)
    {
        _payrollRepository = payrollRepository
            ?? throw new ArgumentNullException(nameof(payrollRepository));
    }

    /// <summary>Tính bảng lương tài xế của tháng được chọn.</summary>
    public IReadOnlyList<DriverPayrollRow> GetPayroll(DateTime month)
    {
        if (month == DateTime.MinValue ||
            (month.Year == DateTime.MaxValue.Year && month.Month == DateTime.MaxValue.Month))
        {
            throw new ArgumentOutOfRangeException(nameof(month), "Tháng báo cáo không hợp lệ.");
        }

        var fromLocal = DateTime.SpecifyKind(
            new DateTime(month.Year, month.Month, 1), DateTimeKind.Local);
        var untilLocal = fromLocal.AddMonths(1);
        var drivers = _payrollRepository.GetDriversForPayroll(
            fromLocal.ToUniversalTime(),
            untilLocal.ToUniversalTime());

        var rows = new List<DriverPayrollRow>(drivers.Count);
        foreach (var driver in drivers)
        {
            rows.Add(new DriverPayrollRow
            {
                DriverId = driver.Id,
                FullName = driver.FullName,
                LicenseNumber = driver.LicenseNumber,
                CompletedDeliveryCount = driver.CompletedDeliveryCount,
                BaseSalary = driver.BaseSalary,
                FuelAllowance = driver.FuelAllowance,
                BonusPerDelivery = driver.BonusPerDelivery,
                DeliveryBonus = driver.CompletedDeliveryCount * driver.BonusPerDelivery,
                TotalSalary = driver.CalculateSalary()
            });
        }

        return rows.AsReadOnly();
    }
}
