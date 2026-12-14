using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Interfaces;

public interface IInventoryService
{
    IReadOnlyList<Warehouse> GetWarehouses(bool activeOnly = false);

    IReadOnlyList<string> ValidateWarehouse(Warehouse? warehouse);

    int AddWarehouse(Warehouse warehouse);

    void UpdateWarehouse(Warehouse warehouse);

    IReadOnlyList<InventoryItem> GetItems(string? keyword = null, bool activeOnly = false);

    IReadOnlyList<string> ValidateItem(InventoryItem? item);

    int AddItem(InventoryItem item);

    void UpdateItem(InventoryItem item);

    IReadOnlyList<InventoryBalance> GetBalances(int warehouseId, string? keyword = null);

    IReadOnlyList<InventoryMovement> GetMovements(int? warehouseId = null, int? itemId = null);

    IReadOnlyList<string> ValidateMovement(InventoryMovement? movement);

    int RecordMovement(InventoryMovement movement);
}
