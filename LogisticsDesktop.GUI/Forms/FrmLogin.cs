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
            lblConfirmPassword.Visible = _initialSetup;
            txtConfirmPassword.Visible = _initialSetup;
            lblMode.Text = _initialSetup
                ? "Thiết lập tài khoản quản trị đầu tiên"
                : "Đăng nhập để tiếp tục";
            btnPrimary.Text = _initialSetup ? "Tạo quản trị viên" : "Đăng nhập";
            if (!_initialSetup)
            {
                lblUsername.Location = new Point(50, 128);
                txtUsername.Location = new Point(50, 152);
                lblPassword.Location = new Point(50, 193);
                txtPassword.Location = new Point(50, 217);
                lblMessage.Location = new Point(50, 260);
                btnPrimary.Location = new Point(50, 345);
                btnCancel.Location = new Point(318, 345);
                ClientSize = new Size(510, 410);
            }
            AcceptButton = btnPrimary;
            (_initialSetup ? txtDisplayName : txtUsername).Focus();
        }
        catch (Exception ex)
        {
            lblMode.Text = "Chưa thiết lập được cơ sở dữ liệu";
            lblMessage.Text = $"Hãy chạy Database/Migrations/20261214_AddUserAccounts.sql trên SQL Server rồi mở lại ứng dụng.\n{ex.Message}";
            btnPrimary.Enabled = false;
        }
    }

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
                if (!string.Equals(txtPassword.Text, txtConfirmPassword.Text, StringComparison.Ordinal))
                {
                    lblMessage.Text = "Mật khẩu xác nhận không khớp.";
                    return;
                }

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

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
