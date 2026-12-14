using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Models;
using System.ComponentModel;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmOrder : Form
{
    private const int PageSize = 50;
    private readonly ICustomerService _customerService = null!;
    private readonly IOrderService _orderService = null!;
    private readonly IPaymentService _paymentService = null!;
    private readonly IDriverService _driverService = null!;
    private readonly IOrderPackageService _orderPackageService = null!;
    private readonly IShippingFeeCalculator _shippingFeeCalculator = null!;
    private int? _selectedOrderId;
    private int _currentPage = 1;
    private string _currentKeyword = string.Empty;

    public FrmOrder()
    {
        InitializeComponent();
        Load += FrmOrder_Load;
    }

    public FrmOrder(
        ICustomerService customerService,
        IOrderService orderService,
        IPaymentService paymentService,
        IDriverService driverService,
        IOrderPackageService orderPackageService,
        IShippingFeeCalculator shippingFeeCalculator)
        : this()
    {
        _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
        _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
        _paymentService = paymentService ?? throw new ArgumentNullException(nameof(paymentService));
        _driverService = driverService ?? throw new ArgumentNullException(nameof(driverService));
        _orderPackageService = orderPackageService ?? throw new ArgumentNullException(nameof(orderPackageService));
        _shippingFeeCalculator = shippingFeeCalculator ?? throw new ArgumentNullException(nameof(shippingFeeCalculator));
        if (!IsDesignTime)
        {
            ConfigureGrid();
        }
    }

    private bool IsDesignTime => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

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

    private void btnTimKiem_Click(object? sender, EventArgs e)
    {
        RunSafely(() =>
        {
            _currentKeyword = txtTimKiem.Text.Trim();
            _currentPage = 1;
            LoadOrders();
        });
    }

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

    private void btnPreviousOrderPage_Click(object? sender, EventArgs e)
    {
        if (_currentPage <= 1)
        {
            return;
        }

        _currentPage--;
        RunSafely(LoadOrders);
    }

    private void btnNextOrderPage_Click(object? sender, EventArgs e)
    {
        _currentPage++;
        RunSafely(LoadOrders);
    }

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
        _currentPage = Math.Clamp(_currentPage, 1, pageCount);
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

    private void label1_Click(object? sender, EventArgs e)
    {

    }

    private void label2_Click(object? sender, EventArgs e)
    {

    }

    private sealed record StatusChoice(OrderStatus Value, string Label);

    private sealed record ServiceTypeChoice(ShippingServiceType Value, string Label);

    private sealed record DriverChoice(int? Id, string Label);
}
