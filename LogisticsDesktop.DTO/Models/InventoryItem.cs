namespace LogisticsDesktop.DTO.Models;

/// <summary>Mặt hàng được theo dõi tồn kho.</summary>
public sealed class InventoryItem
{
    public int Id { get; set; }

    public string SKU { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public string Unit { get; set; } = "Cái";

    public decimal ReorderLevel { get; set; }

    public bool IsActive { get; set; } = true;
}
