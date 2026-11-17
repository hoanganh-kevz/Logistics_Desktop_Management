using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.BLL.Services;
using LogisticsDesktop.DTO.Models;
using System.ComponentModel;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmOrder : Form
{
    private readonly ICustomerService _customerService;
    private readonly IOrderService _orderService;

    public FrmOrder()
        : this(ServiceFactory.CreateServices())
    {
    }

    private FrmOrder((ICustomerService CustomerService, IOrderService OrderService) services)
        : this(services.CustomerService, services.OrderService)
    {
    }

    public FrmOrder(ICustomerService customerService, IOrderService orderService)
    {
        InitializeComponent();
        _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
        _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
        if (!IsDesignTime)
        {
            ConfigureGrid();
        }

        Load += FrmOrder_Load;
    }

    private bool IsDesignTime => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void FrmOrder_Load(object? sender, EventArgs e)
    {
        if (IsDesignTime)
        {
            return;
        }

        RunSafely(() =>
        {
            LoadCustomers();
            LoadOrders();
            ClearInput();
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
        if (ShowValidationErrors(_orderService.Validate(order)))
        {
            return;
        }

        RunSafely(() =>
        {
            var orderId = _orderService.Add(order);
            LoadOrders();
            ClearInput();
            MessageBox.Show($"Đã thêm đơn hàng mã {orderId}.", "Thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    private void btnSua_Click(object? sender, EventArgs e)
    {
        if (dgvDonHang.CurrentRow?.DataBoundItem is not Order selectedOrder)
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
            _orderService.Update(order);
            LoadOrders();
            ClearInput();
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
            LoadOrders();
            ClearInput();
        });
    }

    private void btnTimKiem_Click(object? sender, EventArgs e)
    {
        RunSafely(() => BindOrders(_orderService.Search(txtTimKiem.Text.Trim())));
    }

    private void btnLamMoi_Click(object? sender, EventArgs e)
    {
        RunSafely(() =>
        {
            LoadCustomers();
            LoadOrders();
            ClearInput();
            dgvDonHang.ClearSelection();
        });
    }

    private void dgvDonHang_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvDonHang.Rows[e.RowIndex].DataBoundItem is not Order order)
        {
            return;
        }

        cboKhachHang.SelectedValue = order.CustomerId;
        txtNguoiNhan.Text = order.RecipientName;
        txtSDT.Text = order.RecipientPhone;
        txtDiaChiGiao.Text = order.DeliveryAddress;
        nudTrongLuong.Value = order.WeightKg.HasValue
            ? Math.Clamp(order.WeightKg.Value, nudTrongLuong.Minimum, nudTrongLuong.Maximum)
            : nudTrongLuong.Minimum;
        cboTrangThai.SelectedValue = order.Status;
    }

    private Order BuildOrder(Customer customer)
    {
        return new Order
        {
            CustomerId = customer.Id,
            CustomerName = customer.FullName,
            OrderDate = DateTime.Now,
            PickupAddress = customer.Address,
            DeliveryAddress = txtDiaChiGiao.Text.Trim(),
            RecipientName = txtNguoiNhan.Text.Trim(),
            RecipientPhone = txtSDT.Text.Trim(),
            WeightKg = nudTrongLuong.Value,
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
        dgvDonHang.Columns.Clear();
        AddGridColumn(nameof(Order.Id), "Mã đơn");
        AddGridColumn(nameof(Order.OrderCode), "Mã tham chiếu");
        AddGridColumn(nameof(Order.CustomerName), "Khách hàng");
        AddGridColumn(nameof(Order.RecipientName), "Người nhận");
        AddGridColumn(nameof(Order.RecipientPhone), "SĐT");
        AddGridColumn(nameof(Order.DeliveryAddress), "Địa chỉ giao");
        AddGridColumn(nameof(Order.WeightKg), "Khối lượng (kg)");
        AddGridColumn(nameof(Order.Status), "Trạng thái");
    }

    private void AddGridColumn(string propertyName, string headerText)
    {
        dgvDonHang.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = propertyName,
            HeaderText = headerText,
            Name = propertyName,
            ReadOnly = true,
            SortMode = DataGridViewColumnSortMode.Automatic
        });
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

    private void LoadOrders() => BindOrders(_orderService.GetAll());

    private void BindOrders(IReadOnlyList<Order> orders)
    {
        dgvDonHang.DataSource = null;
        dgvDonHang.DataSource = orders.ToList();
    }

    private void ClearInput()
    {
        cboKhachHang.SelectedIndex = -1;
        txtNguoiNhan.Clear();
        txtSDT.Clear();
        txtDiaChiGiao.Clear();
        nudTrongLuong.Value = nudTrongLuong.Minimum;
        cboTrangThai.SelectedValue = OrderStatus.Pending;
        txtTimKiem.Clear();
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

    private void label1_Click(object sender, EventArgs e)
    {

    }

    private void label2_Click(object sender, EventArgs e)
    {

    }

    private sealed record StatusChoice(OrderStatus Value, string Label);
}
