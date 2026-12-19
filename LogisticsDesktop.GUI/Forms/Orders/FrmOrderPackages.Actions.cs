using System.ComponentModel;
using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Models;
using LogisticsDesktop.GUI.Helpers;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmOrderPackages
{
    /// <summary>Tạo kiện mới cho đơn đang mở.</summary>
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

    /// <summary>Cập nhật kiện đang chọn.</summary>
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

    /// <summary>Xóa kiện đang chọn khỏi đơn.</summary>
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

    /// <summary>Xóa các ô nhập thông tin kiện.</summary>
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
        nudUnitPrice.Value = NumericRangeHelper.Clamp(detail.UnitPrice, nudUnitPrice.Minimum, nudUnitPrice.Maximum);
        UpdateLineTotal();
    }

}
