using LogisticsDesktop.DTO.Interfaces;

namespace LogisticsDesktop.DTO.Models;

/// <summary>
/// Nhân viên cơ sở. Các lớp vai trò tính lương bằng cách override phương thức.
/// </summary>
public abstract class Staff : Person, ISalaryCalculable
{
    protected Staff(StaffRole role)
    {
        Role = role;
    }

    public string StaffCode { get; set; } = string.Empty;

    public StaffRole Role { get; protected set; }

    public string Department { get; set; } = string.Empty;

    public WorkStatus WorkStatus { get; set; } = WorkStatus.Active;

    public decimal BaseSalary { get; set; }

    public DateTime HireDate { get; set; } = DateTime.Today;

    /// <summary>Tương thích với cột Drivers.IsActive hiện đang được DAL sử dụng.</summary>
    public bool IsActive
    {
        get => WorkStatus == WorkStatus.Active;
        set => WorkStatus = value ? WorkStatus.Active : WorkStatus.Resigned;
    }

    public int YearsOfService(DateTime? referenceDate = null)
    {
        var date = (referenceDate ?? DateTime.Today).Date;
        var years = date.Year - HireDate.Year;
        if (HireDate.Date > date.AddYears(-years))
        {
            years--;
        }

        return Math.Max(years, 0);
    }

    public void TakeLeave() => WorkStatus = WorkStatus.OnLeave;

    public void ReturnToWork() => WorkStatus = WorkStatus.Active;

    public void Resign() => WorkStatus = WorkStatus.Resigned;

    public abstract decimal CalculateSalary();

    public virtual string GetSalaryBreakdown() =>
        $"{FullName}: lương cơ bản {BaseSalary:N0} VNĐ; tổng {CalculateSalary():N0} VNĐ.";
}

public enum StaffRole
{
    Driver,
    Admin,
    Dispatcher,
    WarehouseStaff
}

public enum WorkStatus
{
    Active,
    OnLeave,
    Resigned
}
