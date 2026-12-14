namespace LogisticsDesktop.DTO.Reports;

/// <summary>Kết quả tính lương tài xế cho một kỳ báo cáo.</summary>
public sealed class DriverPayrollRow
{
    public int DriverId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string LicenseNumber { get; set; } = string.Empty;

    public int CompletedDeliveryCount { get; set; }

    public decimal BaseSalary { get; set; }

    public decimal FuelAllowance { get; set; }

    public decimal BonusPerDelivery { get; set; }

    public decimal DeliveryBonus { get; set; }

    public decimal TotalSalary { get; set; }
}
