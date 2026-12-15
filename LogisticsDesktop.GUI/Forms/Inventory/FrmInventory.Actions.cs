using System.ComponentModel;
using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmInventory
{
    /// <summary>Kiểm tra và ghi phiếu nhập hoặc xuất kho.</summary>
    private void btnMovementRecord_Click(object? sender, EventArgs e)
    {
        var movement = BuildMovement();
        if (ShowValidationErrors(Service.ValidateMovement(movement))) return;

        RunSafely(() =>
        {
            var id = Service.RecordMovement(movement);
            LoadBalances();
            LoadMovements();
            MessageBox.Show(this, $"Đã ghi nhận phiếu kho #{id}; số tồn đã được cập nhật.",
                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            numMovementQuantity.Value = 1;
            numMovementUnitCost.Value = 0;
            txtMovementNote.Clear();
        });
    }

    /// <summary>Tải lại lịch sử nhập xuất.</summary>
    private void btnMovementRefresh_Click(object? sender, EventArgs e) => RunSafely(LoadMovements);

    /// <summary>Cập nhật dữ liệu nhập xuất theo kho được chọn.</summary>
    private void cboMovementWarehouse_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!IsDesignTime && _inventoryService is not null && cboMovementWarehouse.SelectedValue is int)
            RunSafely(LoadMovements);
    }

    /// <summary>Điều chỉnh ô nhập theo loại phiếu.</summary>
    private void cboMovementType_SelectedIndexChanged(object? sender, EventArgs e)
    {
        var isInbound = cboMovementType.SelectedValue is InventoryMovementType type &&
                        type == InventoryMovementType.Inbound;
        numMovementUnitCost.Enabled = isInbound;
        if (!isInbound)
            numMovementUnitCost.Value = 0;
    }

    private void dgvBalances_RowPrePaint(object? sender, DataGridViewRowPrePaintEventArgs e)
    {
        if (e.RowIndex < 0 || dgvBalances.Rows[e.RowIndex].DataBoundItem is not InventoryBalance balance)
            return;

        dgvBalances.Rows[e.RowIndex].DefaultCellStyle.BackColor = balance.IsLowStock
            ? Color.FromArgb(255, 244, 214)
            : Color.White;
    }

    private Warehouse BuildWarehouse() => new()
    {
        Code = txtWarehouseCode.Text,
        Name = txtWarehouseName.Text,
        Address = txtWarehouseAddress.Text,
        IsActive = chkWarehouseActive.Checked
    };

    private InventoryItem BuildItem() => new()
    {
        SKU = txtSku.Text,
        Name = txtItemName.Text,
        Category = txtCategory.Text,
        Unit = txtUnit.Text,
        ReorderLevel = numReorderLevel.Value,
        IsActive = chkItemActive.Checked
    };

    private InventoryMovement BuildMovement() => new()
    {
        WarehouseId = SelectedId(cboMovementWarehouse),
        ItemId = SelectedId(cboMovementItem),
        Type = cboMovementType.SelectedValue is InventoryMovementType type ? type : InventoryMovementType.Inbound,
        Quantity = numMovementQuantity.Value,
        UnitCost = numMovementUnitCost.Value,
        Note = txtMovementNote.Text,
        CreatedBy = _currentUser?.DisplayName ?? string.Empty
    };

    private void LoadAllData()
    {
        var warehouses = Service.GetWarehouses();
        var activeWarehouses = warehouses.Where(item => item.IsActive).ToList();
        var items = Service.GetItems(activeOnly: false);
        var activeItems = items.Where(item => item.IsActive).ToList();

        Bind(dgvWarehouses, warehouses);
        Bind(dgvItems, items);
        BindCombo(cboBalanceWarehouse, activeWarehouses, nameof(Warehouse.Name), nameof(Warehouse.Id));
        BindCombo(cboMovementWarehouse, activeWarehouses, nameof(Warehouse.Name), nameof(Warehouse.Id));
        BindCombo(cboMovementItem, activeItems, nameof(InventoryItem.Name), nameof(InventoryItem.Id));

        if (cboBalanceWarehouse.Items.Count > 0) LoadBalances();
        else Bind(dgvBalances, Array.Empty<InventoryBalance>());
        if (cboMovementWarehouse.Items.Count > 0) LoadMovements();
        else Bind(dgvMovements, Array.Empty<InventoryMovement>());
    }

    private void LoadBalances()
    {
        var warehouseId = SelectedId(cboBalanceWarehouse);
        if (warehouseId <= 0)
        {
            Bind(dgvBalances, Array.Empty<InventoryBalance>());
            return;
        }

        Bind(dgvBalances, Service.GetBalances(warehouseId, txtBalanceSearch.Text));
    }

    private void LoadMovements()
    {
        var warehouseId = SelectedId(cboMovementWarehouse);
        Bind(dgvMovements, Service.GetMovements(warehouseId > 0 ? warehouseId : null));
    }

}
