using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.GUI.Helpers;
using LogisticsDesktop.DTO.Models;
using System.ComponentModel;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmCustomer : Form
{
    private const int PageSize = 50;
    private readonly ICustomerService _customerService = null!;
    private int _currentPage = 1;
    private string _currentKeyword = string.Empty;

    public FrmCustomer()
    {
        InitializeComponent();
        TextBoxCueBanner.Set(txtSearch, "Tên, SĐT, email hoặc địa chỉ");
        ConfigureGrid();
    }

    public FrmCustomer(ICustomerService customerService)
        : this()
    {
        _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
    }

    private bool IsDesignTime => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    /// <summary>Nạp dữ liệu ban đầu cho màn hình khách hàng.</summary>
    private void FrmCustomer_Load(object? sender, EventArgs e)
    {
        if (IsDesignTime || _customerService is null)
        {
            return;
        }

        RunSafely(() =>
        {
            LoadCustomers();
            ClearInputs();
        });
    }

    /// <summary>Đọc Form, gọi service thêm khách hàng và tải lại danh sách.</summary>
    private void btnAdd_Click(object? sender, EventArgs e)
    {
        var customer = BuildCustomer();
        if (ShowValidationErrors(_customerService.Validate(customer)))
        {
            return;
        }

        RunSafely(() =>
        {
            _currentPage = 1;
            var customerId = _customerService.Add(customer);
            LoadCustomers();
            ClearInputs();
            MessageBox.Show($"Đã thêm khách hàng mã {customerId}.", "Thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    /// <summary>Cập nhật khách hàng đang chọn sau khi kiểm tra đầu vào.</summary>
    private void btnEdit_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtCustomerId.Text, out var customerId) || customerId <= 0)
        {
            ShowInputMessage("Chọn khách hàng cần sửa trong danh sách.");
            return;
        }

        var customer = BuildCustomer();
        customer.Id = customerId;
        if (ShowValidationErrors(_customerService.Validate(customer)))
        {
            return;
        }

        RunSafely(() =>
        {
            _currentPage = 1;
            _customerService.Update(customer);
            LoadCustomers();
            ClearInputs();
            MessageBox.Show("Đã cập nhật khách hàng.", "Thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    /// <summary>Xóa khách hàng đang chọn sau khi xác nhận.</summary>
    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtCustomerId.Text, out var customerId) || customerId <= 0)
        {
            ShowInputMessage("Chọn khách hàng cần xóa trong danh sách.");
            return;
        }

        var result = MessageBox.Show(
            "Bạn có chắc muốn xóa khách hàng này? Đơn hàng liên quan sẽ ngăn thao tác xóa.",
            "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (result != DialogResult.Yes)
        {
            return;
        }

        RunSafely(() =>
        {
            _customerService.Delete(customerId);
            _currentPage = 1;
            LoadCustomers();
            ClearInputs();
        });
    }

    /// <summary>Tìm khách hàng theo từ khóa đang nhập.</summary>
    private void btnSearch_Click(object? sender, EventArgs e)
    {
        RunSafely(() =>
        {
            _currentKeyword = txtSearch.Text.Trim();
            _currentPage = 1;
            LoadCustomers();
        });
    }

    private void txtSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
        {
            return;
        }

        e.SuppressKeyPress = true;
        btnSearch.PerformClick();
    }

    /// <summary>Xóa bộ lọc và tải lại danh sách khách hàng.</summary>
    private void btnRefresh_Click(object? sender, EventArgs e)
    {
        RunSafely(() =>
        {
            txtSearch.Clear();
            _currentKeyword = string.Empty;
            _currentPage = 1;
            LoadCustomers();
            dgvCustomers.ClearSelection();
            ClearInputs();
        });
    }

    /// <summary>Chuyển về trang khách hàng trước.</summary>
    private void btnPreviousPage_Click(object? sender, EventArgs e)
    {
        if (_currentPage <= 1)
        {
            return;
        }

        _currentPage--;
        RunSafely(LoadCustomers);
    }

    /// <summary>Chuyển tới trang khách hàng tiếp theo.</summary>
    private void btnNextPage_Click(object? sender, EventArgs e)
    {
        _currentPage++;
        RunSafely(LoadCustomers);
    }

}
