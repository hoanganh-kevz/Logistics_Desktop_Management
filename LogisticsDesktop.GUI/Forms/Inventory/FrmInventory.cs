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

}
