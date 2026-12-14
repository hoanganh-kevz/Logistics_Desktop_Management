namespace LogisticsDesktop.DTO.Models;

public class Driver : Staff
{
    public Driver() : base(StaffRole.Driver)
    {
    }

    public string LicenseNumber { get; set; } = string.Empty;

    public string LicenseType { get; set; } = string.Empty;

    public DateTime? LicenseExpiryDate { get; set; }

    public int CompletedDeliveryCount { get; set; }

    public decimal BonusPerDelivery { get; set; }

    public decimal FuelAllowance { get; set; }

    public override decimal CalculateSalary() =>
        BaseSalary + FuelAllowance + (CompletedDeliveryCount * BonusPerDelivery);

    public override string GetSalaryBreakdown() =>
        $"Tài xế {FullName}: lương cơ bản {BaseSalary:N0} VNĐ, " +
        $"phụ cấp nhiên liệu {FuelAllowance:N0} VNĐ, " +
        $"thưởng giao hàng {CompletedDeliveryCount * BonusPerDelivery:N0} VNĐ; " +
        $"tổng {CalculateSalary():N0} VNĐ.";
}
