using System.ComponentModel;
using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmOrderPackages
{
    /// <summary>Thêm dòng hàng hóa cho đơn.</summary>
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

    /// <summary>Cập nhật dòng hàng hóa đang chọn.</summary>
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

    /// <summary>Xóa dòng hàng hóa đang chọn.</summary>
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

    /// <summary>Xóa các ô nhập thông tin hàng hóa.</summary>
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

    /// <summary>Đóng màn hình kiện hàng.</summary>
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
