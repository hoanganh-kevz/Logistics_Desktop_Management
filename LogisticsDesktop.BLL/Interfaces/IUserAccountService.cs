using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Interfaces;

public interface IUserAccountService
{
    /// <summary>Kiểm tra hệ thống chưa có tài khoản để mở bước thiết lập đầu tiên.</summary>
    bool RequiresInitialAdministrator();

    /// <summary>Tạo tài khoản quản trị viên đầu tiên khi bảng tài khoản còn trống.</summary>
    UserAccount CreateInitialAdministrator(string username, string displayName, string password);

    /// <summary>Xác thực tài khoản và cập nhật trạng thái đăng nhập.</summary>
    AuthenticationResult Authenticate(string username, string password);

    /// <summary>Lấy danh sách tài khoản cho người có quyền quản trị.</summary>
    IReadOnlyList<UserAccount> GetAccounts(UserAccount requester);

    /// <summary>Tạo tài khoản với vai trò và mật khẩu tạm.</summary>
    UserAccount CreateAccount(
        UserAccount requester,
        string username,
        string displayName,
        string temporaryPassword,
        UserRole role,
        int? driverId = null);

    /// <summary>Kích hoạt hoặc vô hiệu hóa tài khoản.</summary>
    void SetAccountActive(UserAccount requester, int targetUserId, bool isActive);

    /// <summary>Đặt lại mật khẩu tạm cho tài khoản.</summary>
    void ResetPassword(UserAccount requester, int targetUserId, string temporaryPassword);

    /// <summary>Đổi mật khẩu sau khi xác nhận mật khẩu hiện tại.</summary>
    void ChangePassword(int userId, string currentPassword, string newPassword);
}
