namespace LogisticsDesktop.DTO.Models;

public sealed class Admin : Staff
{
    public Admin() : base(StaffRole.Admin)
    {
    }

    public decimal ManagementAllowance { get; set; }

    public override decimal CalculateSalary() => BaseSalary + ManagementAllowance;

    public override string GetSalaryBreakdown() =>
        $"Quản trị viên {FullName}: lương cơ bản {BaseSalary:N0} VNĐ, " +
        $"phụ cấp quản lý {ManagementAllowance:N0} VNĐ; tổng {CalculateSalary():N0} VNĐ.";
}
