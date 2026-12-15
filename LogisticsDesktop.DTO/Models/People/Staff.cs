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

    /// <summary>Tính số năm làm việc tròn tại ngày tham chiếu.</summary>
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

    /// <summary>Chuyển nhân viên sang trạng thái nghỉ phép.</summary>
    public void TakeLeave() => WorkStatus = WorkStatus.OnLeave;

    /// <summary>Đánh dấu nhân viên đã quay lại làm việc.</summary>
    public void ReturnToWork() => WorkStatus = WorkStatus.Active;

    /// <summary>Đánh dấu nhân viên đã nghỉ việc.</summary>
    public void Resign() => WorkStatus = WorkStatus.Resigned;

    /// <summary>Yêu cầu từng vai trò tự tính lương theo phụ cấp và thưởng của mình.</summary>
    public abstract decimal CalculateSalary();

    /// <summary>Tạo diễn giải lương cơ bản; lớp con có thể bổ sung phụ cấp và thưởng.</summary>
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
