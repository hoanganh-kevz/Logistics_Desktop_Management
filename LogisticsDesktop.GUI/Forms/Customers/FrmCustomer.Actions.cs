using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Models;
using LogisticsDesktop.GUI.Helpers;
using System.ComponentModel;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmCustomer
{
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
        _currentPage = NumericRangeHelper.Clamp(_currentPage, 1, pageCount);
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
