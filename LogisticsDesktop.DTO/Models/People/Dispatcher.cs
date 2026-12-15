namespace LogisticsDesktop.DTO.Models;

public sealed class Dispatcher : Staff
{
    public Dispatcher() : base(StaffRole.Dispatcher)
    {
    }

    public string ManagedRegion { get; set; } = string.Empty;

    public decimal RegionAllowance { get; set; }

    public decimal KpiBonus { get; set; }

    /// <summary>Cộng lương cơ bản, phụ cấp khu vực và thưởng KPI.</summary>
    public override decimal CalculateSalary() => BaseSalary + RegionAllowance + KpiBonus;

    public override string GetSalaryBreakdown() =>
        $"Điều phối viên {FullName}: lương cơ bản {BaseSalary:N0} VNĐ, " +
        $"phụ cấp khu vực {RegionAllowance:N0} VNĐ, thưởng KPI {KpiBonus:N0} VNĐ; " +
        $"tổng {CalculateSalary():N0} VNĐ.";
}
