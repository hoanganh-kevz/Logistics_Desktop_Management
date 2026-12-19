using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.BLL.Services;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmMain
{
    /// <summary>Mở màn hình điều phối theo quyền người dùng.</summary>
    private void btnDispatch_Click(object? sender, EventArgs e)
    {
        if (!AuthorizationService.CanAccess(_currentUser, AppPermission.ManageDispatch) &&
            !EnsurePermission(AppPermission.UpdateRouteProgress)) return;
        try
        {
            using var form = new FrmDispatch(_dispatchService, _fleetService, _currentUser);
            form.ShowDialog(this);
        }
        catch (Exception ex)
        {
            ShowDatabaseError(ex);
        }
    }

    /// <summary>Mở bảng lương tài xế.</summary>
    private void btnPayrollReport_Click(object? sender, EventArgs e)
    {
        if (_currentUser.Role != UserRole.Administrator)
        {
            MessageBox.Show(this, "Chỉ quản trị viên được xem thông tin lương.", "Không đủ quyền",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var form = new FrmPayrollReport(_driverPayrollService);
        form.ShowDialog(this);
    }

    /// <summary>Mở màn hình báo cáo hoạt động.</summary>
    private void btnReports_Click(object? sender, EventArgs e)
    {
        if (!EnsurePermission(AppPermission.ViewReports)) return;
        using var form = new FrmLogisticsReports(_reportService);
        form.ShowDialog(this);
    }

    /// <summary>Mở màn hình quản lý tài khoản.</summary>
    private void btnAccounts_Click(object? sender, EventArgs e)
    {
        if (!EnsurePermission(AppPermission.ManageAccounts) || _userAccountService is null) return;

        try
        {
            using var form = new FrmUserManagement(_userAccountService, _driverService, _currentUser);
            form.ShowDialog(this);
        }
        catch (Exception ex)
        {
            ShowDatabaseError(ex);
        }
    }

    /// <summary>Đóng ứng dụng.</summary>
    private void btnExit_Click(object? sender, EventArgs e)
    {
        Close();
    }

    /// <summary>Yêu cầu xác nhận trước khi đóng ứng dụng từ cửa sổ chính.</summary>
    private void FrmMain_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (e.CloseReason != CloseReason.UserClosing)
        {
            return;
        }

        var result = MessageBox.Show(
            this,
            "Bạn có chắc chắn muốn thoát khỏi ứng dụng không?",
            "Xác nhận thoát",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);
        e.Cancel = result != DialogResult.Yes;
    }

    private void ShowDatabaseError(Exception ex)
    {
        MessageBox.Show(
            $"Không thể kết nối cơ sở dữ liệu hoặc tải dữ liệu. Vui lòng kiểm tra lại kết nối SQL Server.\n\nChi tiết: {ex.Message}",
            "Lỗi kết nối cơ sở dữ liệu",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

    private bool EnsurePermission(AppPermission permission)
    {
        if (AuthorizationService.CanAccess(_currentUser, permission))
        {
            return true;
        }

        MessageBox.Show(
            "Tài khoản của bạn chưa được cấp quyền sử dụng chức năng này.",
            "Không đủ quyền",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
        return false;
    }

    private void ApplyPermissions()
    {
        btnCustomer.Visible = AuthorizationService.CanAccess(_currentUser, AppPermission.ManageCustomers);
        btnOrder.Visible = AuthorizationService.CanAccess(_currentUser, AppPermission.ManageOrders);
        btnDriver.Visible = AuthorizationService.CanAccess(_currentUser, AppPermission.ManageDrivers);
        btnInventory.Visible = AuthorizationService.CanAccess(_currentUser, AppPermission.ManageInventory);
        btnFleet.Visible = AuthorizationService.CanAccess(_currentUser, AppPermission.ManageFleet);
        btnDispatch.Visible = AuthorizationService.CanAccess(_currentUser, AppPermission.ManageDispatch) ||
                              AuthorizationService.CanAccess(_currentUser, AppPermission.UpdateRouteProgress);
        btnDispatch.Text = _currentUser.Role == UserRole.Driver ? "Lộ trình của tôi" : "Điều phối và theo dõi";
        btnReports.Visible = AuthorizationService.CanAccess(_currentUser, AppPermission.ViewReports);
        btnPayrollReport.Visible = _currentUser.Role == UserRole.Administrator;
        btnAccounts.Visible = AuthorizationService.CanAccess(_currentUser, AppPermission.ManageAccounts);

        if (_currentUser.Role == UserRole.Driver)
        {
            lblDescription.Text = "Chức năng dành cho tài xế sẽ được mở khi hoàn thành phân hệ điều phối và giao nhận.";
        }
    }

    private static string GetRoleName(UserRole role) => role switch
    {
        UserRole.Administrator => "Quản trị viên",
        UserRole.Dispatcher => "Điều phối viên",
        UserRole.Driver => "Tài xế",
        UserRole.WarehouseStaff => "Nhân viên kho",
        _ => role.ToString()
    };
}
