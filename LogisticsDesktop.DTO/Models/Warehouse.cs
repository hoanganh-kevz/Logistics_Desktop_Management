namespace LogisticsDesktop.DTO.Models;

/// <summary>Kho lưu trữ hàng hóa của hệ thống.</summary>
public sealed class Warehouse
{
    public int Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}
