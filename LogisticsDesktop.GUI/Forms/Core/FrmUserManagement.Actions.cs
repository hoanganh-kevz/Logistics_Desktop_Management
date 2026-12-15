using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Models;
using System.ComponentModel;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmUserManagement
{
    /// <summary>Đổi trạng thái hoạt động của tài khoản được chọn.</summary>
    private void btnToggleActive_Click(object? sender, EventArgs e)
    {
        if (GetSelectedRow() is not AccountGridRow row)
        {
            MessageBox.Show("Chọn một tài khoản trước.", "Quản lý tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            if (_userAccountService is null || _requester is null)
            {
                throw new InvalidOperationException("Chưa cấu hình dịch vụ tài khoản.");
            }

            var currentlyActive = row.Status == "Đang hoạt động";
            _userAccountService.SetAccountActive(_requester, row.Id, !currentlyActive);
            LoadAccounts();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    /// <summary>Đặt lại mật khẩu tạm cho tài khoản được chọn.</summary>
    private void btnResetPassword_Click(object? sender, EventArgs e)
    {
        if (GetSelectedRow() is not AccountGridRow row)
        {
            MessageBox.Show("Chọn một tài khoản trước.", "Quản lý tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            if (_userAccountService is null || _requester is null)
            {
                throw new InvalidOperationException("Chưa cấu hình dịch vụ tài khoản.");
            }

            _userAccountService.ResetPassword(_requester, row.Id, txtTemporaryPassword.Text);
            MessageBox.Show(
                "Đã đặt lại mật khẩu. Gửi mật khẩu tạm cho người dùng qua kênh riêng.",
                "Đặt lại mật khẩu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            txtTemporaryPassword.Clear();
            LoadAccounts();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    /// <summary>Tải lại danh sách tài xế và tài khoản.</summary>
    private void btnRefresh_Click(object? sender, EventArgs e)
    {
        try
        {
            LoadDrivers();
            LoadAccounts();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private AccountGridRow? GetSelectedRow() => dgvAccounts.CurrentRow?.DataBoundItem as AccountGridRow;

    private static string GetRoleName(UserRole role) => role switch
    {
        UserRole.Administrator => "Quản trị viên",
        UserRole.Dispatcher => "Điều phối viên",
        UserRole.Driver => "Tài xế",
        UserRole.WarehouseStaff => "Nhân viên kho",
        _ => role.ToString()
    };

    private static void ShowError(Exception ex) => MessageBox.Show(
        ex.Message,
        "Quản lý tài khoản",
        MessageBoxButtons.OK,
        MessageBoxIcon.Warning);

    private sealed record RoleOption(UserRole Role, string Label);

    private sealed record AccountGridRow(
        int Id,
        string Username,
        string DisplayName,
        string RoleName,
        string Status,
        string MustChangePassword,
        DateTime CreatedAt,
        DateTime? LastLoginAt,
        int? DriverId);
}
