using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Models;
using System.ComponentModel;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmChangePassword : Form
{
    private IUserAccountService? _userAccountService;
    private UserAccount? _user;

    public FrmChangePassword()
    {
        InitializeComponent();
    }

    public FrmChangePassword(IUserAccountService userAccountService, UserAccount user, bool forced) : this()
    {
        _userAccountService = userAccountService ?? throw new ArgumentNullException(nameof(userAccountService));
        _user = user ?? throw new ArgumentNullException(nameof(user));
        lblInformation.Text = forced
            ? "Tài khoản đang dùng mật khẩu tạm. Hãy đổi mật khẩu để tiếp tục."
            : "Nhập mật khẩu hiện tại và mật khẩu mới.";
        btnCancel.Visible = !forced;
        ControlBox = !forced;
    }

    /// <summary>Kiểm tra và gửi yêu cầu đổi mật khẩu.</summary>
    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (_userAccountService is null || _user is null)
        {
            lblMessage.Text = "Chưa cấu hình dịch vụ tài khoản.";
            return;
        }

        lblMessage.Text = string.Empty;
        if (!string.Equals(txtNewPassword.Text, txtConfirmPassword.Text, StringComparison.Ordinal))
        {
            lblMessage.Text = "Mật khẩu mới xác nhận không khớp.";
            return;
        }

        try
        {
            _userAccountService.ChangePassword(_user.Id, txtCurrentPassword.Text, txtNewPassword.Text);
            _user.MustChangePassword = false;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            lblMessage.Text = ex.Message;
        }
    }

    /// <summary>Đóng màn hình đổi mật khẩu.</summary>
    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
