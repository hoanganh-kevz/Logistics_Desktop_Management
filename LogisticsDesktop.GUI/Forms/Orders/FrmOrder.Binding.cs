using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Models;
using LogisticsDesktop.GUI.Helpers;
using System.ComponentModel;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmOrder
{
    private Order BuildOrder(Customer customer)
    {
        return new Order
        {
            CustomerId = customer.Id,
            CustomerName = customer.FullName,
            DriverId = cboTaiXe.SelectedValue is int driverId && driverId > 0 ? driverId : null,
            DriverName = cboTaiXe.SelectedItem is DriverChoice driverChoice ? driverChoice.Label : string.Empty,
            OrderDate = DateTime.Now,
            PickupAddress = customer.Address,
            DeliveryAddress = txtDiaChiGiao.Text.Trim(),
            RecipientName = txtNguoiNhan.Text.Trim(),
            RecipientPhone = txtSDT.Text.Trim(),
            WeightKg = nudTrongLuong.Value,
            ShippingFee = nudPhiVanChuyen.Value,
            ServiceType = cboServiceType.SelectedValue is ShippingServiceType serviceType
                ? serviceType
                : ShippingServiceType.Standard,
            Status = cboTrangThai.SelectedValue is OrderStatus selectedStatus
                ? selectedStatus
                : OrderStatus.Pending
        };
    }

    private void ConfigureGrid()
    {
        dgvDonHang.AutoGenerateColumns = false;
        dgvDonHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDonHang.MultiSelect = false;
        dgvDonHang.ReadOnly = true;
        dgvDonHang.AllowUserToAddRows = false;
        dgvDonHang.AllowUserToDeleteRows = false;
    }

    private void LoadCustomers()
    {
        var customers = _customerService.GetAll().ToList();
        cboKhachHang.DataSource = null;
        cboKhachHang.DisplayMember = nameof(Customer.FullName);
        cboKhachHang.ValueMember = nameof(Customer.Id);
        cboKhachHang.DataSource = customers;

        cboTrangThai.DataSource = null;
        cboTrangThai.DisplayMember = nameof(StatusChoice.Label);
        cboTrangThai.ValueMember = nameof(StatusChoice.Value);
        cboTrangThai.DataSource = new[]
        {
            new StatusChoice(OrderStatus.Pending, "Chờ xử lý"),
            new StatusChoice(OrderStatus.Confirmed, "Đã xác nhận"),
            new StatusChoice(OrderStatus.InTransit, "Đang giao"),
            new StatusChoice(OrderStatus.Delivered, "Đã giao"),
            new StatusChoice(OrderStatus.Cancelled, "Đã hủy")
        };
        cboTrangThai.SelectedValue = OrderStatus.Pending;
    }

    private void LoadShippingServiceTypes()
    {
        cboServiceType.DataSource = new[]
        {
            new ServiceTypeChoice(ShippingServiceType.Standard, "Tiêu chuẩn"),
            new ServiceTypeChoice(ShippingServiceType.Express, "Nhanh"),
            new ServiceTypeChoice(ShippingServiceType.Instant, "Hỏa tốc")
        };
        cboServiceType.DisplayMember = nameof(ServiceTypeChoice.Label);
        cboServiceType.ValueMember = nameof(ServiceTypeChoice.Value);
        cboServiceType.SelectedValue = ShippingServiceType.Standard;
    }

    private void LoadDrivers(int? selectedDriverId = null)
    {
        var choices = new List<DriverChoice> { new(null, "Chưa phân công") };
        choices.AddRange(_driverService.GetAll()
            .Where(driver => driver.IsActive || driver.Id == selectedDriverId)
            .Select(driver => new DriverChoice(driver.Id, driver.IsActive
                ? driver.FullName
                : $"{driver.FullName} (ngừng hoạt động)")));

        cboTaiXe.DataSource = null;
        cboTaiXe.DisplayMember = nameof(DriverChoice.Label);
        cboTaiXe.ValueMember = nameof(DriverChoice.Id);
        cboTaiXe.DataSource = choices;
        if (selectedDriverId.HasValue)
        {
            cboTaiXe.SelectedValue = selectedDriverId.Value;
        }
        else
        {
            cboTaiXe.SelectedIndex = 0;
        }
    }

    private void LoadOrders()
    {
        var totalCount = _orderService.GetCount(_currentKeyword);
        var pageCount = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
        _currentPage = NumericRangeHelper.Clamp(_currentPage, 1, pageCount);
        BindOrders(_orderService.GetPage(_currentKeyword, _currentPage, PageSize));
        lblOrderPageInfo.Text = $"Trang {_currentPage}/{pageCount} · {totalCount} đơn hàng";
        btnPreviousOrderPage.Enabled = _currentPage > 1;
        btnNextOrderPage.Enabled = _currentPage < pageCount;
    }

    private void BindOrders(IReadOnlyList<Order> orders)
    {
        dgvDonHang.DataSource = null;
        dgvDonHang.DataSource = orders.ToList();
    }

    private void ClearInput()
    {
        _selectedOrderId = null;
        cboKhachHang.SelectedIndex = -1;
        LoadDrivers();
        txtNguoiNhan.Clear();
        txtSDT.Clear();
        txtDiaChiGiao.Clear();
        nudTrongLuong.Value = nudTrongLuong.Minimum;
        nudPhiVanChuyen.Value = nudPhiVanChuyen.Minimum;
        cboTrangThai.SelectedValue = OrderStatus.Pending;
        cboServiceType.SelectedValue = ShippingServiceType.Standard;
        txtTimKiem.Clear();
        _currentKeyword = string.Empty;
        _currentPage = 1;
        txtGhiChuTrangThai.Clear();
        dgvDonHang.ClearSelection();
    }

    private bool ShowValidationErrors(IReadOnlyList<string> errors)
    {
        if (errors.Count == 0)
        {
            return false;
        }

        MessageBox.Show(string.Join(Environment.NewLine, errors), "Dữ liệu chưa hợp lệ",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return true;
    }

    private static string GetServiceTypeName(ShippingServiceType serviceType) => serviceType switch
    {
        ShippingServiceType.Standard => "Tiêu chuẩn",
        ShippingServiceType.Express => "Nhanh",
        ShippingServiceType.Instant => "Hỏa tốc",
        _ => serviceType.ToString()
    };

    private void RunSafely(Action action)
    {
        try
        {
            action();
        }
        catch (Exception exception)
        {
            MessageBox.Show(exception.Message, "Không thể hoàn tất thao tác",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ShowInputMessage(string message)
    {
        MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

}
