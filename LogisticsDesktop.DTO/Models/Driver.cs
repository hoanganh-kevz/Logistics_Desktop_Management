namespace LogisticsDesktop.DTO.Models;

public class Driver
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string LicenseNumber { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}
