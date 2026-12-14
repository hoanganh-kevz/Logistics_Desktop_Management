using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.DAL.Interfaces;

public interface IInventoryRepository
{
    IReadOnlyList<Warehouse> GetWarehouses(bool activeOnly = false);

    int AddWarehouse(Warehouse warehouse);

    void UpdateWarehouse(Warehouse warehouse);

    IReadOnlyList<InventoryItem> GetItems(string? keyword = null, bool activeOnly = false);

    int AddItem(InventoryItem item);

    void UpdateItem(InventoryItem item);

    IReadOnlyList<InventoryBalance> GetBalances(int warehouseId, string? keyword = null);

    IReadOnlyList<InventoryMovement> GetMovements(int? warehouseId = null, int? itemId = null);

    int RecordMovement(InventoryMovement movement);
}
