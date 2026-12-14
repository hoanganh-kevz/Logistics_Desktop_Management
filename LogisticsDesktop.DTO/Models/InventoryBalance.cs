namespace LogisticsDesktop.DTO.Models;

/// <summary>Số lượng một mặt hàng tại một kho.</summary>
public sealed class InventoryBalance
{
    public int WarehouseId { get; set; }

    public string WarehouseCode { get; set; } = string.Empty;

    public string WarehouseName { get; set; } = string.Empty;

    public int ItemId { get; set; }

    public string SKU { get; set; } = string.Empty;

    public string ItemName { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public string Unit { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal ReorderLevel { get; set; }

    public bool IsLowStock => Quantity <= ReorderLevel;

    public string StockStatus => IsLowStock ? "Sắp hết hàng" : "Đủ hàng";
}
