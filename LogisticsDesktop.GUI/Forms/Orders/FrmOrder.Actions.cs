using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Models;
using LogisticsDesktop.GUI.Helpers;
using System.ComponentModel;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmOrder
{
    /// <summary>Mở lịch sử trạng thái của đơn đang chọn.</summary>
    private void btnXemLichSu_Click(object? sender, EventArgs e)
    {
        if (dgvDonHang.CurrentRow?.DataBoundItem is not Order selectedOrder)
        {
            ShowInputMessage("Chọn đơn hàng cần xem lịch sử.");
            return;
        }

        RunSafely(() =>
        {
            var history = _orderService.GetStatusHistory(selectedOrder.Id);
            using var dialog = new FrmOrderHistory(selectedOrder.OrderCode, history);
            dialog.ShowDialog(this);
        });
    }

    /// <summary>Mở màn hình quản lý kiện của đơn.</summary>
    private void btnManagePackages_Click(object? sender, EventArgs e)
    {
        if (_selectedOrderId is not int selectedOrderId ||
            dgvDonHang.CurrentRow?.DataBoundItem is not Order selectedOrder ||
            selectedOrder.Id != selectedOrderId)
        {
            ShowInputMessage("Hãy lưu và chọn một đơn hàng trước khi quản lý kiện hàng.");
            return;
        }

        try
        {
            using var dialog = new FrmOrderPackages(selectedOrder, _orderPackageService);
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            var packages = _orderPackageService.GetPackages(selectedOrder.Id);
            if (packages.Count == 0)
            {
                ShowInputMessage("Đơn hàng hiện chưa có kiện. Phí vẫn có thể tính theo trọng lượng tổng của đơn.");
                return;
            }

            nudTrongLuong.Value = NumericRangeHelper.Clamp(
                packages.Sum(package => package.ActualWeightKg),
                nudTrongLuong.Minimum,
                nudTrongLuong.Maximum);
            if (cboKhachHang.SelectedItem is Customer customer)
            {
                nudPhiVanChuyen.Value = NumericRangeHelper.Clamp(
                    _orderService.CalculateShippingFee(BuildOrder(customer), packages),
                    nudPhiVanChuyen.Minimum,
                    nudPhiVanChuyen.Maximum);
            }

            ShowInputMessage("Đã cập nhật danh sách kiện. Trọng lượng và phí trên biểu mẫu là giá trị gợi ý; nhấn Sửa để lưu vào đơn.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Không thể cập nhật phí vận chuyển",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Tính lại phí vận chuyển của đơn và các kiện.</summary>
    private void btnCalculateFee_Click(object? sender, EventArgs e)
    {
        if (cboKhachHang.SelectedItem is not Customer customer)
        {
            ShowInputMessage("Vui lòng chọn khách hàng trước khi tính phí.");
            return;
        }

        RunSafely(() =>
        {
            IReadOnlyCollection<Package> packages = _selectedOrderId is int selectedOrderId
                ? _orderPackageService.GetPackages(selectedOrderId)
                : Array.Empty<Package>();
            var calculatedFee = _orderService.CalculateShippingFee(BuildOrder(customer), packages);
            nudPhiVanChuyen.Value = NumericRangeHelper.Clamp(calculatedFee, nudPhiVanChuyen.Minimum, nudPhiVanChuyen.Maximum);
        });
    }

    private void dgvDonHang_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvDonHang.Rows[e.RowIndex].DataBoundItem is not Order order)
        {
            return;
        }

        _selectedOrderId = order.Id;

        txtMaVanDon.Text = order.OrderCode;
        cboKhachHang.SelectedValue = order.CustomerId;
        txtNguoiNhan.Text = order.RecipientName;
        txtSDT.Text = order.RecipientPhone;
        txtDiaChiGiao.Text = order.DeliveryAddress;
        txtGhiChuTrangThai.Clear();
        nudTrongLuong.Value = order.WeightKg.HasValue
            ? NumericRangeHelper.Clamp(order.WeightKg.Value, nudTrongLuong.Minimum, nudTrongLuong.Maximum)
            : nudTrongLuong.Minimum;
        nudPhiVanChuyen.Value = NumericRangeHelper.Clamp(order.ShippingFee, nudPhiVanChuyen.Minimum, nudPhiVanChuyen.Maximum);
        cboTrangThai.SelectedValue = order.Status;
        cboServiceType.SelectedValue = order.ServiceType;
        LoadDrivers(order.DriverId);
    }

    /// <summary>Định dạng trạng thái và loại dịch vụ khi hiển thị đơn hàng.</summary>
    private void dgvDonHang_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex >= 0
            && dgvDonHang.Columns[e.ColumnIndex].DataPropertyName == nameof(Order.ServiceType)
            && e.Value is ShippingServiceType serviceType)
        {
            e.Value = GetServiceTypeName(serviceType);
            e.FormattingApplied = true;
        }
    }

}
