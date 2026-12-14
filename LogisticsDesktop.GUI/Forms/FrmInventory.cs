using System.ComponentModel;
using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmInventory : Form
{
    private readonly IInventoryService? _inventoryService;
    private readonly UserAccount? _currentUser;

    // Constructor mặc định để Windows Forms Designer có thể mở Form.
    public FrmInventory()
    {
        InitializeComponent();
        ConfigureGrids();
        BindMovementTypes();
    }

    public FrmInventory(IInventoryService inventoryService, UserAccount currentUser)
        : this()
    {
        _inventoryService = inventoryService ?? throw new ArgumentNullException(nameof(inventoryService));
        _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
    }

    private bool IsDesignTime => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private IInventoryService Service =>
        _inventoryService ?? throw new InvalidOperationException("FrmInventory chưa được cung cấp IInventoryService.");

    private void FrmInventory_Load(object? sender, EventArgs e)
    {
        if (IsDesignTime || _inventoryService is null)
            return;

        RunSafely(LoadAllData);
    }

    private void btnWarehouseAdd_Click(object? sender, EventArgs e)
    {
        var warehouse = BuildWarehouse();
        if (ShowValidationErrors(Service.ValidateWarehouse(warehouse))) return;

        RunSafely(() =>
        {
            var id = Service.AddWarehouse(warehouse);
            LoadAllData();
            SelectWarehouse(id);
            MessageBox.Show(this, "Đã thêm kho mới.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    private void btnWarehouseUpdate_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtWarehouseId.Text, out var id) || id <= 0)
        {
            ShowInputMessage("Chọn kho cần cập nhật trong danh sách.");
            return;
        }

        var warehouse = BuildWarehouse();
        warehouse.Id = id;
        if (ShowValidationErrors(Service.ValidateWarehouse(warehouse))) return;

        RunSafely(() =>
        {
            Service.UpdateWarehouse(warehouse);
            LoadAllData();
            SelectWarehouse(id);
            MessageBox.Show(this, "Đã cập nhật thông tin kho.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    private void btnWarehouseClear_Click(object? sender, EventArgs e) => ClearWarehouseInputs();

    private void dgvWarehouses_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvWarehouses.Rows[e.RowIndex].DataBoundItem is not Warehouse warehouse) return;
        txtWarehouseId.Text = warehouse.Id.ToString();
        txtWarehouseCode.Text = warehouse.Code;
        txtWarehouseName.Text = warehouse.Name;
        txtWarehouseAddress.Text = warehouse.Address;
        chkWarehouseActive.Checked = warehouse.IsActive;
    }

    private void btnItemAdd_Click(object? sender, EventArgs e)
    {
        var item = BuildItem();
        if (ShowValidationErrors(Service.ValidateItem(item))) return;

        RunSafely(() =>
        {
            var id = Service.AddItem(item);
            LoadAllData();
            SelectItem(id);
            MessageBox.Show(this, "Đã thêm mặt hàng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    private void btnItemUpdate_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtItemId.Text, out var id) || id <= 0)
        {
            ShowInputMessage("Chọn mặt hàng cần cập nhật trong danh sách.");
            return;
        }

        var item = BuildItem();
        item.Id = id;
        if (ShowValidationErrors(Service.ValidateItem(item))) return;

        RunSafely(() =>
        {
            Service.UpdateItem(item);
            LoadAllData();
            SelectItem(id);
            MessageBox.Show(this, "Đã cập nhật mặt hàng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    private void btnItemClear_Click(object? sender, EventArgs e) => ClearItemInputs();

    private void dgvItems_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvItems.Rows[e.RowIndex].DataBoundItem is not InventoryItem item) return;
        txtItemId.Text = item.Id.ToString();
        txtSku.Text = item.SKU;
        txtItemName.Text = item.Name;
        txtCategory.Text = item.Category;
        txtUnit.Text = item.Unit;
        numReorderLevel.Value = Math.Min(numReorderLevel.Maximum, item.ReorderLevel);
        chkItemActive.Checked = item.IsActive;
    }

    private void btnBalanceSearch_Click(object? sender, EventArgs e) => RunSafely(LoadBalances);

    private void btnBalanceRefresh_Click(object? sender, EventArgs e)
    {
        txtBalanceSearch.Clear();
        RunSafely(LoadBalances);
    }

    private void cboBalanceWarehouse_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!IsDesignTime && _inventoryService is not null && cboBalanceWarehouse.SelectedValue is int)
            RunSafely(LoadBalances);
    }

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

    private void btnMovementRefresh_Click(object? sender, EventArgs e) => RunSafely(LoadMovements);

    private void cboMovementWarehouse_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!IsDesignTime && _inventoryService is not null && cboMovementWarehouse.SelectedValue is int)
            RunSafely(LoadMovements);
    }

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
