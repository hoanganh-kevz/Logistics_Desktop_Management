using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Models;
using System.ComponentModel;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmOrder
{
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

            nudTrongLuong.Value = Math.Clamp(
                packages.Sum(package => package.ActualWeightKg),
                nudTrongLuong.Minimum,
                nudTrongLuong.Maximum);
            if (cboKhachHang.SelectedItem is Customer customer)
            {
                nudPhiVanChuyen.Value = Math.Clamp(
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
            nudPhiVanChuyen.Value = Math.Clamp(calculatedFee, nudPhiVanChuyen.Minimum, nudPhiVanChuyen.Maximum);
        });
    }

    /// <summary>Mở QR MoMo cho phí vận chuyển của đơn hàng đang chọn.</summary>
    private async void btnThanhToanMomo_Click(object? sender, EventArgs e)
    {
        if (dgvDonHang.CurrentRow?.DataBoundItem is not Order selectedOrder)
        {
            ShowInputMessage("Chọn đơn hàng cần thanh toán trong danh sách.");
            return;
        }

        if (selectedOrder.PaymentStatus == PaymentStatus.Paid)
        {
            ShowInputMessage("Đơn hàng này đã thanh toán phí vận chuyển qua MoMo.");
            return;
        }

        btnThanhToanMomo.Enabled = false;
        btnThanhToanMomo.Text = "Đang mở giao dịch...";
        try
        {
            var payment = await _paymentService.CreateOrGetQrPaymentAsync(selectedOrder.Id);
            if (IsDisposed)
            {
                return;
            }

            using var dialog = new FrmPayment(_paymentService, payment);
            dialog.ShowDialog(this);
        }
        catch (Exception exception)
        {
            if (!IsDisposed)
            {
                MessageBox.Show(this, exception.Message, "Không thể mở thanh toán MoMo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        finally
        {
            if (!IsDisposed)
            {
                btnThanhToanMomo.Text = "Thanh toán MoMo";
                btnThanhToanMomo.Enabled = true;
                RunSafely(LoadOrders);
            }
        }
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
            ? Math.Clamp(order.WeightKg.Value, nudTrongLuong.Minimum, nudTrongLuong.Maximum)
            : nudTrongLuong.Minimum;
        nudPhiVanChuyen.Value = Math.Clamp(order.ShippingFee, nudPhiVanChuyen.Minimum, nudPhiVanChuyen.Maximum);
        cboTrangThai.SelectedValue = order.Status;
        cboServiceType.SelectedValue = order.ServiceType;
        LoadDrivers(order.DriverId);
    }

    private void dgvDonHang_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex >= 0
            && dgvDonHang.Columns[e.ColumnIndex].DataPropertyName == nameof(Order.PaymentStatus)
            && e.Value is PaymentStatus paymentStatus)
        {
            e.Value = paymentStatus switch
            {
                PaymentStatus.Unpaid => "Chưa thanh toán",
                PaymentStatus.Pending => "Đang chờ",
                PaymentStatus.Paid => "Đã thanh toán",
                PaymentStatus.Failed => "Thất bại",
                _ => "Không rõ"
            };
            e.FormattingApplied = true;
        }

        if (e.ColumnIndex >= 0
            && dgvDonHang.Columns[e.ColumnIndex].DataPropertyName == nameof(Order.ServiceType)
            && e.Value is ShippingServiceType serviceType)
        {
            e.Value = GetServiceTypeName(serviceType);
            e.FormattingApplied = true;
        }
    }

}
