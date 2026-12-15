using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Models;
using System.ComponentModel;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmLogin : Form
{
    private IUserAccountService? _userAccountService;
    private bool _initialSetup;

    public FrmLogin()
    {
        InitializeComponent();
        Load += FrmLogin_Load;
    }

    public FrmLogin(IUserAccountService userAccountService) : this()
    {
        _userAccountService = userAccountService ?? throw new ArgumentNullException(nameof(userAccountService));
    }

    public UserAccount? AuthenticatedUser { get; private set; }

    /// <summary>Kiểm tra hệ thống và chọn chế độ đăng nhập hoặc tạo quản trị viên đầu tiên.</summary>
    private void FrmLogin_Load(object? sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || _userAccountService is null)
        {
            return;
        }

        try
        {
            _initialSetup = _userAccountService.RequiresInitialAdministrator();
            lblDisplayName.Visible = _initialSetup;
            txtDisplayName.Visible = _initialSetup;
            linkForgotPassword.Visible = !_initialSetup;
            lblMode.Text = _initialSetup
                ? "Thiết lập tài khoản quản trị đầu tiên"
                : "Đăng nhập để tiếp tục";
            btnPrimary.Text = _initialSetup ? "Tạo quản trị viên" : "Đăng nhập";
            if (_initialSetup)
            {
                lblUsername.Location = new Point(50, 193);
                txtUsername.Location = new Point(50, 217);
                lblPassword.Location = new Point(50, 258);
                txtPassword.Location = new Point(50, 282);
                lblMessage.Location = new Point(50, 323);
                btnPrimary.Location = new Point(50, 382);
                ClientSize = new Size(510, 445);
                txtDisplayName.TabIndex = 0;
                txtUsername.TabIndex = 1;
                txtPassword.TabIndex = 2;
                btnPrimary.TabIndex = 3;
            }
            AcceptButton = btnPrimary;
            (_initialSetup ? txtDisplayName : txtUsername).Focus();
        }
        catch (Exception ex)
        {
            lblMode.Text = "Không thể truy cập cơ sở dữ liệu";
            lblMessage.Text = "Kiểm tra kết nối SQL Server và mở lại ứng dụng.";
            btnPrimary.Enabled = false;
            MessageBox.Show(
                this,
                ex.Message,
                "Chi tiết lỗi cơ sở dữ liệu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    /// <summary>Đăng nhập hoặc tạo quản trị viên đầu tiên theo chế độ hiện tại.</summary>
    private void btnPrimary_Click(object? sender, EventArgs e)
    {
        lblMessage.Text = string.Empty;
        if (_userAccountService is null)
        {
            lblMessage.Text = "Chưa cấu hình dịch vụ tài khoản.";
            return;
        }

        try
        {
            if (_initialSetup)
            {
                AuthenticatedUser = _userAccountService.CreateInitialAdministrator(
                    txtUsername.Text,
                    txtDisplayName.Text,
                    txtPassword.Text);
            }
            else
            {
                var result = _userAccountService.Authenticate(txtUsername.Text, txtPassword.Text);
                if (!result.Succeeded)
                {
                    lblMessage.Text = result.Status switch
                    {
                        AuthenticationStatus.AccountLocked => "Tài khoản tạm khóa do đăng nhập sai nhiều lần. Vui lòng thử lại sau 15 phút.",
                        AuthenticationStatus.AccountInactive => "Tài khoản đã bị vô hiệu hóa. Hãy liên hệ quản trị viên.",
                        _ => "Tên đăng nhập hoặc mật khẩu không chính xác."
                    };
                    return;
                }

                AuthenticatedUser = result.User;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            lblMessage.Text = ex.Message;
        }
    }

    private void linkForgotPassword_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        MessageBox.Show(
            this,
            "Vui lòng liên hệ quản trị viên để đặt lại mật khẩu. Quản trị viên có thể mở mục Quản lý tài khoản và cấp mật khẩu tạm; hệ thống sẽ yêu cầu đổi mật khẩu ở lần đăng nhập kế tiếp.",
            "Quên mật khẩu",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
}
