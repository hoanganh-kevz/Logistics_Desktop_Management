using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Models;
using System.ComponentModel;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmDriver
{
    private void dgvDrivers_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvDrivers.Rows[e.RowIndex].DataBoundItem is not Driver driver)
        {
            return;
        }

        txtDriverId.Text = driver.Id.ToString();
        txtFullName.Text = driver.FullName;
        txtPhoneNumber.Text = driver.PhoneNumber;
        txtLicenseNumber.Text = driver.LicenseNumber;
        chkIsActive.Checked = driver.IsActive;
    }

    // Hiển thị cột trạng thái bằng chữ thay vì True/False.
    private void dgvDrivers_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvDrivers.Columns[e.ColumnIndex] != colStatus)
        {
            return;
        }

        if (e.Value is bool isActive)
        {
            e.Value = isActive ? "Đang hoạt động" : "Ngừng hoạt động";
            e.FormattingApplied = true;
        }
    }

    private Driver BuildDriver()
    {
        return new Driver
        {
            FullName = txtFullName.Text.Trim(),
            PhoneNumber = txtPhoneNumber.Text.Trim(),
            LicenseNumber = txtLicenseNumber.Text.Trim(),
            IsActive = chkIsActive.Checked
        };
    }

    private void ConfigureGrid()
    {
        txtDriverId.ReadOnly = true;
        dgvDrivers.AutoGenerateColumns = false;
        dgvDrivers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDrivers.MultiSelect = false;
        dgvDrivers.ReadOnly = true;
        dgvDrivers.AllowUserToAddRows = false;
        dgvDrivers.AllowUserToDeleteRows = false;
        colDriverId.DataPropertyName = nameof(Driver.Id);
        colFullName.DataPropertyName = nameof(Driver.FullName);
        colPhoneNumber.DataPropertyName = nameof(Driver.PhoneNumber);
        colLicenseNumber.DataPropertyName = nameof(Driver.LicenseNumber);
        colStatus.DataPropertyName = nameof(Driver.IsActive);
    }

    private void LoadDrivers() => BindDrivers(Service.GetAll());

    private void BindDrivers(IReadOnlyList<Driver> drivers)
    {
        dgvDrivers.DataSource = null;
        dgvDrivers.DataSource = drivers.ToList();
    }

    private void ClearInputs()
    {
        txtDriverId.Clear();
        txtFullName.Clear();
        txtPhoneNumber.Clear();
        txtLicenseNumber.Clear();
        chkIsActive.Checked = true;
        txtDriverId.ReadOnly = true;
    }

    private void SetActionsEnabled(bool enabled)
    {
        btnAdd.Enabled = enabled;
        btnEdit.Enabled = enabled;
        btnDelete.Enabled = enabled;
        btnSearch.Enabled = enabled;
        btnRefresh.Enabled = enabled;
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
