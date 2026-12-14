using LogisticsDesktop.BLL.Interfaces;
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
        ConfigureGrid();
    }

    public FrmCustomer(ICustomerService customerService)
        : this()
    {
        _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
    }

    private bool IsDesignTime => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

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

    private void btnPreviousPage_Click(object? sender, EventArgs e)
    {
        if (_currentPage <= 1)
        {
            return;
        }

        _currentPage--;
        RunSafely(LoadCustomers);
    }

    private void btnNextPage_Click(object? sender, EventArgs e)
    {
        _currentPage++;
        RunSafely(LoadCustomers);
    }

    private void dgvCustomers_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvCustomers.Rows[e.RowIndex].DataBoundItem is not Customer customer)
        {
            return;
        }

        txtCustomerId.Text = customer.Id.ToString();
        txtFullName.Text = customer.FullName;
        txtPhone.Text = customer.PhoneNumber;
        txtEmail.Text = customer.Email ?? string.Empty;
        txtAddress.Text = customer.Address;
    }

    private Customer BuildCustomer()
    {
        return new Customer
        {
            FullName = txtFullName.Text.Trim(),
            PhoneNumber = txtPhone.Text.Trim(),
            Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
            Address = txtAddress.Text.Trim()
        };
    }

    private void ConfigureGrid()
    {
        txtCustomerId.ReadOnly = true;
        dgvCustomers.AutoGenerateColumns = false;
        dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCustomers.MultiSelect = false;
        dgvCustomers.ReadOnly = true;
        dgvCustomers.AllowUserToAddRows = false;
        dgvCustomers.AllowUserToDeleteRows = false;
        colCustomerId.DataPropertyName = nameof(Customer.Id);
        colFullName.DataPropertyName = nameof(Customer.FullName);
        colPhone.DataPropertyName = nameof(Customer.PhoneNumber);
        colEmail.DataPropertyName = nameof(Customer.Email);
        colAddress.DataPropertyName = nameof(Customer.Address);
    }

    private void LoadCustomers()
    {
        var totalCount = _customerService.GetCount(_currentKeyword);
        var pageCount = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
        _currentPage = Math.Clamp(_currentPage, 1, pageCount);
        BindCustomers(_customerService.GetPage(_currentKeyword, _currentPage, PageSize));
        lblPageInfo.Text = $"Trang {_currentPage}/{pageCount} · {totalCount} khách hàng";
        btnPreviousPage.Enabled = _currentPage > 1;
        btnNextPage.Enabled = _currentPage < pageCount;
    }

    private void BindCustomers(IReadOnlyList<Customer> customers)
    {
        dgvCustomers.DataSource = null;
        dgvCustomers.DataSource = customers.ToList();
    }

    private void ClearInputs()
    {
        txtCustomerId.Clear();
        txtFullName.Clear();
        txtPhone.Clear();
        txtEmail.Clear();
        txtAddress.Clear();
        txtCustomerId.ReadOnly = true;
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
}
