namespace LogisticsDesktop.DTO.Models;

public sealed class WarehouseStaff : Staff
{
    public WarehouseStaff() : base(StaffRole.WarehouseStaff)
    {
    }

    public int? WarehouseId { get; set; }

    public string Shift { get; set; } = string.Empty;

    public decimal ShiftAllowance { get; set; }

    public decimal HeavyDutyAllowance { get; set; }

    /// <summary>Cộng lương cơ bản, phụ cấp ca và phụ cấp công việc nặng.</summary>
    public override decimal CalculateSalary() => BaseSalary + ShiftAllowance + HeavyDutyAllowance;

    public override string GetSalaryBreakdown() =>
        $"Nhân viên kho {FullName}: lương cơ bản {BaseSalary:N0} VNĐ, " +
        $"phụ cấp ca {ShiftAllowance:N0} VNĐ, phụ cấp công việc nặng {HeavyDutyAllowance:N0} VNĐ; " +
        $"tổng {CalculateSalary():N0} VNĐ.";
}
