using System.ComponentModel;
using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmOrderPackages : Form
{
    private IOrderPackageService? _packageService;
    private Order? _order;
    private bool _hasChanges;

    public FrmOrderPackages()
    {
        InitializeComponent();
    }

    public FrmOrderPackages(Order order, IOrderPackageService packageService) : this()
    {
        _order = order ?? throw new ArgumentNullException(nameof(order));
        _packageService = packageService ?? throw new ArgumentNullException(nameof(packageService));
        lblOrder.Text = $"Đơn {order.OrderCode} · {order.CustomerName}";
        Load += FrmOrderPackages_Load;
        FormClosing += (_, _) =>
        {
            if (_hasChanges && DialogResult == DialogResult.None)
            {
                DialogResult = DialogResult.OK;
            }
        };
    }

    private void FrmOrderPackages_Load(object? sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime ||
            _order is null || _packageService is null)
        {
            return;
        }

        ConfigureGrids();
        LoadPackages();
        LoadDetails();
        UpdateLineTotal();
    }

    private void ConfigureGrids()
    {
        foreach (var grid in new[] { dgvPackages, dgvDetails })
        {
            grid.AutoGenerateColumns = true;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
        }
    }

    private void LoadPackages()
    {
        if (_order is null || _packageService is null) return;
        var rows = _packageService.GetPackages(_order.Id).Select(package => new PackageGridRow(
            package.Id,
            package.Description,
            package.ActualWeightKg,
            package.Dimensions,
            package.VolumeWeightKg,
            package.ChargeableWeightKg,
            package.IsFragile ? "Có" : "Không",
            package.DeclaredValue,
            package.ItemCategory,
            package.Status.ToString())).ToList();

        dgvPackages.DataSource = rows;
        SetHeader(dgvPackages, nameof(PackageGridRow.Id), "Mã");
        SetHeader(dgvPackages, nameof(PackageGridRow.Description), "Kiện hàng");
        SetHeader(dgvPackages, nameof(PackageGridRow.ActualWeightKg), "Khối lượng thực (kg)");
        SetHeader(dgvPackages, nameof(PackageGridRow.Dimensions), "Kích thước");
        SetHeader(dgvPackages, nameof(PackageGridRow.VolumeWeightKg), "Khối lượng quy đổi");
        SetHeader(dgvPackages, nameof(PackageGridRow.ChargeableWeightKg), "Khối lượng tính cước");
        SetHeader(dgvPackages, nameof(PackageGridRow.Fragile), "Dễ vỡ");
        SetHeader(dgvPackages, nameof(PackageGridRow.DeclaredValue), "Giá trị khai báo");
        SetHeader(dgvPackages, nameof(PackageGridRow.ItemCategory), "Nhóm hàng");
        SetHeader(dgvPackages, nameof(PackageGridRow.Status), "Trạng thái");
    }

    private void LoadDetails()
    {
        if (_order is null || _packageService is null) return;
        var rows = _packageService.GetDetails(_order.Id).Select(detail => new DetailGridRow(
            detail.Id,
            detail.ProductName,
            detail.Quantity,
            detail.UnitPrice,
            detail.LineTotal)).ToList();

        dgvDetails.DataSource = rows;
        SetHeader(dgvDetails, nameof(DetailGridRow.Id), "Mã");
        SetHeader(dgvDetails, nameof(DetailGridRow.ProductName), "Hàng hóa");
        SetHeader(dgvDetails, nameof(DetailGridRow.Quantity), "Số lượng");
        SetHeader(dgvDetails, nameof(DetailGridRow.UnitPrice), "Đơn giá (VNĐ)");
        SetHeader(dgvDetails, nameof(DetailGridRow.LineTotal), "Thành tiền (VNĐ)");
    }

    private static void SetHeader(DataGridView grid, string columnName, string headerText)
    {
        if (grid.Columns[columnName] is DataGridViewColumn column)
        {
            column.HeaderText = headerText;
        }
    }

    private void dgvPackages_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvPackages.Rows[e.RowIndex].DataBoundItem is not PackageGridRow row ||
            _order is null || _packageService is null)
        {
            return;
        }

        var package = _packageService.GetPackages(_order.Id).FirstOrDefault(item => item.Id == row.Id);
        if (package is null) return;

        txtPackageDescription.Text = package.Description;
        nudPackageWeight.Value = package.ActualWeightKg;
        nudLength.Value = package.LengthCm;
        nudWidth.Value = package.WidthCm;
        nudHeight.Value = package.HeightCm;
        chkFragile.Checked = package.IsFragile;
        nudDeclaredValue.Value = Math.Clamp(package.DeclaredValue, nudDeclaredValue.Minimum, nudDeclaredValue.Maximum);
        txtCategory.Text = package.ItemCategory;
        txtHandling.Text = package.HandlingInstructions;
        txtPackageId.Text = package.Id.ToString();
    }

    private void btnAddPackage_Click(object? sender, EventArgs e)
    {
        if (_order is null || _packageService is null) return;
        RunPackageOperation(() =>
        {
            _packageService.AddPackage(BuildPackage());
            _hasChanges = true;
            LoadPackages();
            ClearPackageInputs();
        });
    }

    private void btnUpdatePackage_Click(object? sender, EventArgs e)
    {
        if (_order is null || _packageService is null || !int.TryParse(txtPackageId.Text, out var packageId))
        {
            ShowMessage("Chọn kiện hàng cần cập nhật.");
            return;
        }

        RunPackageOperation(() =>
        {
            var package = BuildPackage();
            package.Id = packageId;
            _packageService.UpdatePackage(package);
            _hasChanges = true;
            LoadPackages();
        });
    }

    private void btnDeletePackage_Click(object? sender, EventArgs e)
    {
        if (_order is null || _packageService is null || !int.TryParse(txtPackageId.Text, out var packageId))
        {
            ShowMessage("Chọn kiện hàng cần xóa.");
            return;
        }

        if (MessageBox.Show(this, "Xóa kiện hàng đã chọn?", "Xác nhận", MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }

        RunPackageOperation(() =>
        {
            _packageService.DeletePackage(_order.Id, packageId);
            _hasChanges = true;
            LoadPackages();
            ClearPackageInputs();
        });
    }

    private void btnClearPackage_Click(object? sender, EventArgs e) => ClearPackageInputs();

    private Package BuildPackage() => new()
    {
        OrderId = _order?.Id ?? 0,
        Description = txtPackageDescription.Text.Trim(),
        ActualWeightKg = nudPackageWeight.Value,
        LengthCm = nudLength.Value,
        WidthCm = nudWidth.Value,
        HeightCm = nudHeight.Value,
        IsFragile = chkFragile.Checked,
        DeclaredValue = nudDeclaredValue.Value,
        ItemCategory = txtCategory.Text.Trim(),
        HandlingInstructions = txtHandling.Text.Trim(),
        Status = PackageStatus.Created
    };

    private void ClearPackageInputs()
    {
        txtPackageId.Clear();
        txtPackageDescription.Clear();
        nudPackageWeight.Value = nudPackageWeight.Minimum;
        nudLength.Value = nudLength.Minimum;
        nudWidth.Value = nudWidth.Minimum;
        nudHeight.Value = nudHeight.Minimum;
        chkFragile.Checked = false;
        nudDeclaredValue.Value = nudDeclaredValue.Minimum;
        txtCategory.Text = "Hàng hóa";
        txtHandling.Clear();
        dgvPackages.ClearSelection();
    }

    private void dgvDetails_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvDetails.Rows[e.RowIndex].DataBoundItem is not DetailGridRow row ||
            _order is null || _packageService is null)
        {
            return;
        }

        var detail = _packageService.GetDetails(_order.Id).FirstOrDefault(item => item.Id == row.Id);
        if (detail is null) return;

        txtDetailId.Text = detail.Id.ToString();
        txtProductName.Text = detail.ProductName;
        nudQuantity.Value = detail.Quantity;
        nudUnitPrice.Value = Math.Clamp(detail.UnitPrice, nudUnitPrice.Minimum, nudUnitPrice.Maximum);
        UpdateLineTotal();
    }

    private void btnAddDetail_Click(object? sender, EventArgs e)
    {
        if (_order is null || _packageService is null) return;
        RunPackageOperation(() =>
        {
            _packageService.AddDetail(BuildDetail());
            _hasChanges = true;
            LoadDetails();
            ClearDetailInputs();
        });
    }

    private void btnUpdateDetail_Click(object? sender, EventArgs e)
    {
        if (_order is null || _packageService is null || !int.TryParse(txtDetailId.Text, out var detailId))
        {
            ShowMessage("Chọn dòng hàng cần cập nhật.");
            return;
        }

        RunPackageOperation(() =>
        {
            var detail = BuildDetail();
            detail.Id = detailId;
            _packageService.UpdateDetail(detail);
            _hasChanges = true;
            LoadDetails();
        });
    }

    private void btnDeleteDetail_Click(object? sender, EventArgs e)
    {
        if (_order is null || _packageService is null || !int.TryParse(txtDetailId.Text, out var detailId))
        {
            ShowMessage("Chọn dòng hàng cần xóa.");
            return;
        }

        if (MessageBox.Show(this, "Xóa dòng hàng đã chọn?", "Xác nhận", MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }

        RunPackageOperation(() =>
        {
            _packageService.DeleteDetail(_order.Id, detailId);
            _hasChanges = true;
            LoadDetails();
            ClearDetailInputs();
        });
    }

    private void btnClearDetail_Click(object? sender, EventArgs e) => ClearDetailInputs();

    private OrderDetail BuildDetail() => new()
    {
        OrderId = _order?.Id ?? 0,
        ProductName = txtProductName.Text.Trim(),
        Quantity = decimal.ToInt32(nudQuantity.Value),
        UnitPrice = nudUnitPrice.Value
    };

    private void ClearDetailInputs()
    {
        txtDetailId.Clear();
        txtProductName.Clear();
        nudQuantity.Value = nudQuantity.Minimum;
        nudUnitPrice.Value = nudUnitPrice.Minimum;
        lblLineTotal.Text = "Thành tiền: 0 VNĐ";
        dgvDetails.ClearSelection();
    }

    private void UpdateLineTotal() =>
        lblLineTotal.Text = $"Thành tiền: {(nudQuantity.Value * nudUnitPrice.Value):N0} VNĐ";

    private void nudLineTotal_ValueChanged(object? sender, EventArgs e) => UpdateLineTotal();

    private void btnClose_Click(object? sender, EventArgs e)
    {
        DialogResult = _hasChanges ? DialogResult.OK : DialogResult.Cancel;
        Close();
    }

    private void RunPackageOperation(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            ShowMessage(ex.Message, MessageBoxIcon.Warning);
        }
    }

    private void ShowMessage(string message, MessageBoxIcon icon = MessageBoxIcon.Information) =>
        MessageBox.Show(this, message, "Kiện hàng và hàng hóa", MessageBoxButtons.OK, icon);

    private sealed record PackageGridRow(
        int Id,
        string Description,
        decimal ActualWeightKg,
        string Dimensions,
        decimal VolumeWeightKg,
        decimal ChargeableWeightKg,
        string Fragile,
        decimal DeclaredValue,
        string ItemCategory,
        string Status);

    private sealed record DetailGridRow(
        int Id,
        string ProductName,
        int Quantity,
        decimal UnitPrice,
        decimal LineTotal);
}
