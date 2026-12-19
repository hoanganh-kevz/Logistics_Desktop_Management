namespace LogisticsDesktop.DTO.Models;

/// <summary>
/// Thông tin dùng chung cho khách hàng và nhân viên trong hệ thống.
/// </summary>
public abstract class Person
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string Address { get; set; } = string.Empty;

    public DateTime? BirthDate { get; set; }

    public Gender Gender { get; set; } = Gender.Unspecified;

    /// <summary>Tính tuổi tại ngày tham chiếu; trả về null khi chưa có ngày sinh.</summary>
    public int? GetAge(DateTime? referenceDate = null)
    {
        if (BirthDate is not DateTime birthDate)
        {
            return null;
        }

        var date = (referenceDate ?? DateTime.Today).Date;
        var age = date.Year - birthDate.Year;
        if (birthDate.Date > date.AddYears(-age))
        {
            age--;
        }

        return age;
    }

    /// <summary>Chuẩn hóa và cập nhật số điện thoại, email, địa chỉ.</summary>
    public void UpdateContact(string phoneNumber, string? email, string address)
    {
        PhoneNumber = phoneNumber?.Trim() ?? string.Empty;
        Email = email is null || email.Trim().Length == 0 ? null : email.Trim();
        Address = address?.Trim() ?? string.Empty;
    }
}

public enum Gender
{
    Unspecified,
    Male,
    Female,
    Other
}
