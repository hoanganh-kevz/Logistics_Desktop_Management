namespace LogisticsDesktop.DTO.Models;

/// <summary>Một giao dịch nhập hoặc xuất kho.</summary>
public sealed class InventoryMovement
{
    public int Id { get; set; }

    public string ReferenceNumber { get; set; } = string.Empty;

    public int WarehouseId { get; set; }

    public string WarehouseName { get; set; } = string.Empty;

    public int ItemId { get; set; }

    public string SKU { get; set; } = string.Empty;

    public string ItemName { get; set; } = string.Empty;

    public InventoryMovementType Type { get; set; }

    public string TypeName => Type == InventoryMovementType.Inbound ? "Nhập kho" : "Xuất kho";

    public decimal Quantity { get; set; }

    public decimal UnitCost { get; set; }

    public string Note { get; set; } = string.Empty;

    public string CreatedBy { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}

public enum InventoryMovementType
{
    Inbound,
    Outbound
}
