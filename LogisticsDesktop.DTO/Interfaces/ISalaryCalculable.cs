namespace LogisticsDesktop.DTO.Interfaces;

/// <summary>
/// Hợp đồng tính lương đa hình cho từng vai trò nhân sự.
/// </summary>
public interface ISalaryCalculable
{
    /// <summary>Tính lương theo cách triển khai của từng loại nhân sự.</summary>
    decimal CalculateSalary();

    /// <summary>Trả về diễn giải các thành phần của tiền lương.</summary>
    string GetSalaryBreakdown();
}
