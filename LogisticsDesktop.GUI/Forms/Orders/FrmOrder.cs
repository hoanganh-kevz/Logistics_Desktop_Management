using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.GUI.Helpers;
using LogisticsDesktop.DTO.Models;
using System.ComponentModel;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmOrder : Form
{
    private const int PageSize = 50;
    private readonly ICustomerService _customerService = null!;
    private readonly IOrderService _orderService = null!;
    private readonly IDriverService _driverService = null!;
    private readonly IOrderPackageService _orderPackageService = null!;
    private readonly IShippingFeeCalculator _shippingFeeCalculator = null!;
    private int? _selectedOrderId;
    private int _currentPage = 1;
    private string _currentKeyword = string.Empty;

    public FrmOrder()
    {
        InitializeComponent();
        TextBoxCueBanner.Set(txtMaVanDon, "Tự tạo khi thêm đơn hàng");
        TextBoxCueBanner.Set(txtTimKiem, "Mã đơn, khách hàng, người nhận...");
        TextBoxCueBanner.Set(txtGhiChuTrangThai, "Ghi chú lưu cùng lịch sử khi đổi trạng thái");
        Load += FrmOrder_Load;
    }

    public FrmOrder(
        ICustomerService customerService,
        IOrderService orderService,
        IDriverService driverService,
        IOrderPackageService orderPackageService,
        IShippingFeeCalculator shippingFeeCalculator)
        : this()
    {
        _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
        _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
        _driverService = driverService ?? throw new ArgumentNullException(nameof(driverService));
        _orderPackageService = orderPackageService ?? throw new ArgumentNullException(nameof(orderPackageService));
        _shippingFeeCalculator = shippingFeeCalculator ?? throw new ArgumentNullException(nameof(shippingFeeCalculator));
        if (!IsDesignTime)
        {
            ConfigureGrid();
        }
    }

    private bool IsDesignTime => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    /// <summary>Nạp dữ liệu ban đầu cho màn hình đơn hàng.</summary>
    private void FrmOrder_Load(object? sender, EventArgs e)
    {
        if (IsDesignTime || _orderService is null)
        {
            return;
        }

        RunSafely(() =>
        {
            LoadCustomers();
            LoadShippingServiceTypes();
            ClearInput();
            LoadOrders();
        });
    }

    /// <summary>Đọc dữ liệu trên Form và tạo đơn hàng.</summary>
    private void btnThem_Click(object? sender, EventArgs e)
    {
        if (cboKhachHang.SelectedItem is not Customer customer)
        {
            ShowInputMessage("Vui lòng chọn khách hàng.");
            cboKhachHang.Focus();
            return;
        }

        var order = BuildOrder(customer);
        if (ShowValidationErrors(_orderService.ValidateForCreate(order)))
        {
            return;
        }

        RunSafely(() =>
        {
            var orderId = _orderService.Add(order);
            ClearInput();
            LoadOrders();
            MessageBox.Show($"Đã thêm đơn hàng {order.OrderCode} (ID: {orderId}).", "Thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    /// <summary>Cập nhật đơn hàng và ghi chú đổi trạng thái nếu có.</summary>
    private void btnSua_Click(object? sender, EventArgs e)
    {
        if (_selectedOrderId is not int selectedOrderId ||
            dgvDonHang.CurrentRow?.DataBoundItem is not Order selectedOrder ||
            selectedOrder.Id != selectedOrderId)
        {
            ShowInputMessage("Chọn đơn hàng cần sửa trong danh sách.");
            return;
        }

        if (cboKhachHang.SelectedItem is not Customer customer)
        {
            ShowInputMessage("Vui lòng chọn khách hàng.");
            cboKhachHang.Focus();
            return;
        }

        var order = BuildOrder(customer);
        order.Id = selectedOrder.Id;
        order.OrderCode = selectedOrder.OrderCode;
        order.OrderDate = selectedOrder.OrderDate;
        if (ShowValidationErrors(_orderService.Validate(order)))
        {
            return;
        }

        RunSafely(() =>
        {
            _orderService.Update(order, txtGhiChuTrangThai.Text);
            ClearInput();
            LoadOrders();
            MessageBox.Show("Đã cập nhật đơn hàng.", "Thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    /// <summary>Xóa đơn đang chọn sau khi xác nhận.</summary>
    private void btnXoa_Click(object? sender, EventArgs e)
    {
        if (dgvDonHang.CurrentRow?.DataBoundItem is not Order selectedOrder)
        {
            ShowInputMessage("Chọn đơn hàng cần xóa trong danh sách.");
            return;
        }

        var result = MessageBox.Show("Bạn có chắc muốn xóa đơn hàng này?", "Xác nhận xóa",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (result != DialogResult.Yes)
        {
            return;
        }

        RunSafely(() =>
        {
            _orderService.Delete(selectedOrder.Id);
            ClearInput();
            LoadOrders();
        });
    }

    /// <summary>Tìm đơn theo từ khóa và nạp trang đầu.</summary>
    private void btnTimKiem_Click(object? sender, EventArgs e)
    {
        RunSafely(() =>
        {
            _currentKeyword = txtTimKiem.Text.Trim();
            _currentPage = 1;
            LoadOrders();
        });
    }

    /// <summary>Xóa bộ lọc và tải lại danh sách đơn.</summary>
    private void btnLamMoi_Click(object? sender, EventArgs e)
    {
        RunSafely(() =>
        {
            LoadCustomers();
            LoadDrivers();
            ClearInput();
            LoadOrders();
            dgvDonHang.ClearSelection();
        });
    }

    /// <summary>Chuyển về trang đơn hàng trước.</summary>
    private void btnPreviousOrderPage_Click(object? sender, EventArgs e)
    {
        if (_currentPage <= 1)
        {
            return;
        }

        _currentPage--;
        RunSafely(LoadOrders);
    }

    /// <summary>Chuyển tới trang đơn hàng tiếp theo.</summary>
    private void btnNextOrderPage_Click(object? sender, EventArgs e)
    {
        _currentPage++;
        RunSafely(LoadOrders);
    }

    private sealed record StatusChoice(OrderStatus Value, string Label);

    private sealed record ServiceTypeChoice(ShippingServiceType Value, string Label);

    private sealed record DriverChoice(int? Id, string Label);
}
