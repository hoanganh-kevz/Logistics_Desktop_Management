using LogisticsDesktop.DAL.Models;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.DAL.Interfaces;

public interface IUserAccountRepository
{
    /// <summary>Đếm số tài khoản hiện có.</summary>
    int Count();

    /// <summary>Lấy thông tin xác thực theo tên đăng nhập.</summary>
    UserCredentialRecord? GetCredentialByUsername(string username);

    /// <summary>Lấy thông tin xác thực theo mã tài khoản.</summary>
    UserCredentialRecord? GetCredentialById(int userId);

    /// <summary>Lấy toàn bộ tài khoản để tra cứu.</summary>
    IReadOnlyList<UserAccount> GetAll();

    /// <summary>Lưu tài khoản mới; trả về mã được cấp.</summary>
    UserAccount Add(UserAccount account, byte[] passwordHash, byte[] passwordSalt, int passwordIterations);

    /// <summary>Lưu quản trị viên đầu tiên khi chưa có tài khoản.</summary>
    UserAccount AddInitialAdministrator(UserAccount account, byte[] passwordHash, byte[] passwordSalt, int passwordIterations);

    /// <summary>Lưu số lần đăng nhập sai, thời hạn khóa và lần đăng nhập gần nhất.</summary>
    void UpdateLoginState(int userId, int failedLoginCount, DateTime? lockedUntil, DateTime? lastLoginAt);

    /// <summary>Lưu mật khẩu đã băm, salt và yêu cầu đổi mật khẩu.</summary>
    void UpdatePassword(int userId, byte[] passwordHash, byte[] passwordSalt, int passwordIterations, bool mustChangePassword);

    /// <summary>Cập nhật trạng thái hoạt động của tài khoản.</summary>
    void SetActive(int userId, bool isActive);
}
