using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Models;
using System.ComponentModel;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmUserManagement : Form
{
    private IUserAccountService? _userAccountService;
    private IDriverService? _driverService;
    private UserAccount? _requester;

    public FrmUserManagement()
    {
        InitializeComponent();
        Load += FrmUserManagement_Load;
    }

    public FrmUserManagement(
        IUserAccountService userAccountService,
        IDriverService driverService,
        UserAccount requester) : this()
    {
        _userAccountService = userAccountService ?? throw new ArgumentNullException(nameof(userAccountService));
        _driverService = driverService ?? throw new ArgumentNullException(nameof(driverService));
        _requester = requester ?? throw new ArgumentNullException(nameof(requester));
    }

    private void FrmUserManagement_Load(object? sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime ||
            _userAccountService is null || _driverService is null || _requester is null)
        {
            return;
        }

        cboRole.DataSource = new[]
        {
            new RoleOption(UserRole.Administrator, "Quản trị viên"),
            new RoleOption(UserRole.Dispatcher, "Điều phối viên"),
            new RoleOption(UserRole.Driver, "Tài xế"),
            new RoleOption(UserRole.WarehouseStaff, "Nhân viên kho")
        };
        cboRole.DisplayMember = nameof(RoleOption.Label);
        cboRole.ValueMember = nameof(RoleOption.Role);

        cboDriver.DisplayMember = nameof(Driver.FullName);
        cboDriver.ValueMember = nameof(Driver.Id);
        LoadDrivers();
        LoadAccounts();
        UpdateDriverSelector();
    }

    private void LoadDrivers()
    {
        if (_driverService is null) return;
        var selectedDriverId = cboDriver.SelectedValue is int value ? value : (int?)null;
        cboDriver.DataSource = _driverService.GetAll().ToList();
        if (selectedDriverId.HasValue)
        {
            cboDriver.SelectedValue = selectedDriverId.Value;
        }
    }

    private void LoadAccounts()
    {
        if (_userAccountService is null || _requester is null) return;
        var accounts = _userAccountService.GetAccounts(_requester)
            .Select(account => new AccountGridRow(
                account.Id,
                account.Username,
                account.DisplayName,
                GetRoleName(account.Role),
                account.IsActive ? "Đang hoạt động" : "Đã khóa",
                account.MustChangePassword ? "Có" : "Không",
                account.CreatedAt.ToLocalTime(),
                account.LastLoginAt?.ToLocalTime(),
                account.DriverId))
            .ToList();

        dgvAccounts.DataSource = accounts;
        btnToggleActive.Text = "Khóa / mở tài khoản đã chọn";
    }

    private void UpdateDriverSelector()
    {
        var isDriverRole = cboRole.SelectedValue is UserRole role && role == UserRole.Driver;
        lblDriver.Visible = isDriverRole;
        cboDriver.Visible = isDriverRole;
    }

    private void cboRole_SelectedIndexChanged(object? sender, EventArgs e) => UpdateDriverSelector();

    private void btnCreate_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_userAccountService is null || _requester is null)
            {
                throw new InvalidOperationException("Chưa cấu hình dịch vụ tài khoản.");
            }

            if (cboRole.SelectedValue is not UserRole role)
            {
                throw new InvalidOperationException("Hãy chọn vai trò tài khoản.");
            }

            int? driverId = role == UserRole.Driver && cboDriver.SelectedValue is int id ? id : null;
            _userAccountService.CreateAccount(
                _requester,
                txtUsername.Text,
                txtDisplayName.Text,
                txtTemporaryPassword.Text,
                role,
                driverId);

            MessageBox.Show(
                "Đã tạo tài khoản. Hãy gửi mật khẩu tạm cho người dùng qua kênh riêng; hệ thống sẽ yêu cầu đổi mật khẩu khi đăng nhập.",
                "Tạo tài khoản",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            txtUsername.Clear();
            txtDisplayName.Clear();
            txtTemporaryPassword.Clear();
            LoadAccounts();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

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
