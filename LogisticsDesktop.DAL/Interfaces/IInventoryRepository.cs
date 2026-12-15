using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.DAL.Interfaces;

public interface IInventoryRepository
{
    /// <summary>Lấy danh sách kho; activeOnly chỉ lấy kho đang hoạt động.</summary>
    IReadOnlyList<Warehouse> GetWarehouses(bool activeOnly = false);

    /// <summary>Tạo kho và trả về mã được cấp.</summary>
    int AddWarehouse(Warehouse warehouse);

    /// <summary>Cập nhật thông tin kho.</summary>
    void UpdateWarehouse(Warehouse warehouse);

    /// <summary>Lấy mặt hàng theo từ khóa và trạng thái hoạt động.</summary>
    IReadOnlyList<InventoryItem> GetItems(string? keyword = null, bool activeOnly = false);

    /// <summary>Tạo mặt hàng và trả về mã được cấp.</summary>
    int AddItem(InventoryItem item);

    /// <summary>Cập nhật thông tin mặt hàng.</summary>
    void UpdateItem(InventoryItem item);

    /// <summary>Lấy số dư tồn kho của một kho theo từ khóa mặt hàng.</summary>
    IReadOnlyList<InventoryBalance> GetBalances(int warehouseId, string? keyword = null);

    /// <summary>Lấy lịch sử nhập xuất, có thể lọc theo kho và mặt hàng.</summary>
    IReadOnlyList<InventoryMovement> GetMovements(int? warehouseId = null, int? itemId = null);

    /// <summary>Ghi phiếu nhập xuất và cập nhật số dư tồn kho.</summary>
    int RecordMovement(InventoryMovement movement);
}
