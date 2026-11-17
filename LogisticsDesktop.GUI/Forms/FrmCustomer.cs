using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.BLL.Services;
using LogisticsDesktop.DTO.Models;
using System.ComponentModel;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmCustomer : Form
{
    private readonly ICustomerService _customerService;

    public FrmCustomer()
        : this(ServiceFactory.CreateServices().CustomerService)
    {
    }

    public FrmCustomer(ICustomerService customerService)
    {
        InitializeComponent();
        _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
        ConfigureGrid();
    }

    private bool IsDesignTime => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void FrmCustomer_Load(object? sender, EventArgs e)
    {
        if (IsDesignTime)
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
            LoadCustomers();
            ClearInputs();
        });
    }

    private void btnSearch_Click(object? sender, EventArgs e)
    {
        RunSafely(() => BindCustomers(_customerService.Search(txtSearch.Text.Trim())));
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
            LoadCustomers();
            dgvCustomers.ClearSelection();
            ClearInputs();
        });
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

    private void LoadCustomers() => BindCustomers(_customerService.GetAll());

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
