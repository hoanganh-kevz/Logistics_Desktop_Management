using System.ComponentModel;
using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmInventory
{
    private void ConfigureGrids()
    {
        ConfigureGrid(dgvWarehouses);
        ConfigureGrid(dgvItems);
        ConfigureGrid(dgvBalances);
        ConfigureGrid(dgvMovements);
        colWarehouseId.DataPropertyName = nameof(Warehouse.Id);
        colWarehouseCode.DataPropertyName = nameof(Warehouse.Code);
        colWarehouseName.DataPropertyName = nameof(Warehouse.Name);
        colWarehouseAddress.DataPropertyName = nameof(Warehouse.Address);
        colWarehouseActive.DataPropertyName = nameof(Warehouse.IsActive);
        colItemId.DataPropertyName = nameof(InventoryItem.Id);
        colSku.DataPropertyName = nameof(InventoryItem.SKU);
        colItemName.DataPropertyName = nameof(InventoryItem.Name);
        colCategory.DataPropertyName = nameof(InventoryItem.Category);
        colUnit.DataPropertyName = nameof(InventoryItem.Unit);
        colReorder.DataPropertyName = nameof(InventoryItem.ReorderLevel);
        colItemActive.DataPropertyName = nameof(InventoryItem.IsActive);
        colBalanceSku.DataPropertyName = nameof(InventoryBalance.SKU);
        colBalanceName.DataPropertyName = nameof(InventoryBalance.ItemName);
        colBalanceCategory.DataPropertyName = nameof(InventoryBalance.Category);
        colBalanceUnit.DataPropertyName = nameof(InventoryBalance.Unit);
        colBalanceQuantity.DataPropertyName = nameof(InventoryBalance.Quantity);
        colBalanceReorder.DataPropertyName = nameof(InventoryBalance.ReorderLevel);
        colBalanceStatus.DataPropertyName = nameof(InventoryBalance.StockStatus);
        colMovementReference.DataPropertyName = nameof(InventoryMovement.ReferenceNumber);
        colMovementItem.DataPropertyName = nameof(InventoryMovement.ItemName);
        colMovementWarehouse.DataPropertyName = nameof(InventoryMovement.WarehouseName);
        colMovementType.DataPropertyName = nameof(InventoryMovement.TypeName);
        colMovementQuantity.DataPropertyName = nameof(InventoryMovement.Quantity);
        colMovementCost.DataPropertyName = nameof(InventoryMovement.UnitCost);
        colMovementCreatedBy.DataPropertyName = nameof(InventoryMovement.CreatedBy);
        colMovementCreatedAt.DataPropertyName = nameof(InventoryMovement.CreatedAt);
    }

    private static void ConfigureGrid(DataGridView grid)
    {
        grid.AutoGenerateColumns = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly = true;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.RowHeadersVisible = false;
    }

    private static void Bind<T>(DataGridView grid, IEnumerable<T> rows)
    {
        grid.DataSource = null;
        grid.DataSource = rows.ToList();
    }

    private static void BindCombo<T>(ComboBox combo, IReadOnlyList<T> items, string displayMember, string valueMember)
    {
        combo.DataSource = null;
        combo.DisplayMember = displayMember;
        combo.ValueMember = valueMember;
        combo.DataSource = items.ToList();
    }

    private static int SelectedId(ComboBox combo) =>
        combo.SelectedValue is null ? 0 : int.TryParse(combo.SelectedValue.ToString(), out var id) ? id : 0;

    private void BindMovementTypes()
    {
        cboMovementType.DisplayMember = nameof(MovementTypeOption.Name);
        cboMovementType.ValueMember = nameof(MovementTypeOption.Value);
        cboMovementType.DataSource = new[]
        {
            new MovementTypeOption("Nhập kho", InventoryMovementType.Inbound),
            new MovementTypeOption("Xuất kho", InventoryMovementType.Outbound)
        };
    }

    private void SelectWarehouse(int id)
    {
        foreach (DataGridViewRow row in dgvWarehouses.Rows)
        {
            if (row.DataBoundItem is Warehouse warehouse && warehouse.Id == id)
            {
                row.Selected = true;
                dgvWarehouses.CurrentCell = row.Cells[0];
                break;
            }
        }
    }

    private void SelectItem(int id)
    {
        foreach (DataGridViewRow row in dgvItems.Rows)
        {
            if (row.DataBoundItem is InventoryItem item && item.Id == id)
            {
                row.Selected = true;
                dgvItems.CurrentCell = row.Cells[0];
                break;
            }
        }
    }

    private void ClearWarehouseInputs()
    {
        txtWarehouseId.Clear();
        txtWarehouseCode.Clear();
        txtWarehouseName.Clear();
        txtWarehouseAddress.Clear();
        chkWarehouseActive.Checked = true;
        dgvWarehouses.ClearSelection();
    }

    private void ClearItemInputs()
    {
        txtItemId.Clear();
        txtSku.Clear();
        txtItemName.Clear();
        txtCategory.Clear();
        txtUnit.Text = "Cái";
        numReorderLevel.Value = 0;
        chkItemActive.Checked = true;
        dgvItems.ClearSelection();
    }

    private static bool ShowValidationErrors(IReadOnlyList<string> errors)
    {
        if (errors.Count == 0) return false;
        MessageBox.Show(string.Join(Environment.NewLine, errors), "Dữ liệu chưa hợp lệ",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return true;
    }

    private void RunSafely(Action action)
    {
        try { action(); }
        catch (Exception exception)
        {
            MessageBox.Show(this, exception.Message, "Không thể hoàn tất thao tác",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ShowInputMessage(string message) =>
        MessageBox.Show(this, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

    private sealed record MovementTypeOption(string Name, InventoryMovementType Value);
}
