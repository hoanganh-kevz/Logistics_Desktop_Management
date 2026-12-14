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

    public void UpdateContact(string phoneNumber, string? email, string address)
    {
        PhoneNumber = phoneNumber?.Trim() ?? string.Empty;
        Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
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
