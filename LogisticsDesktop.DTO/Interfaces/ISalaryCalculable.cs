namespace LogisticsDesktop.DTO.Interfaces;

/// <summary>
/// Hợp đồng tính lương đa hình cho từng vai trò nhân sự.
/// </summary>
public interface ISalaryCalculable
{
    decimal CalculateSalary();

    string GetSalaryBreakdown();
}
