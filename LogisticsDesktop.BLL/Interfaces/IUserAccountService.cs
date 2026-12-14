using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Interfaces;

public interface IUserAccountService
{
    bool RequiresInitialAdministrator();

    UserAccount CreateInitialAdministrator(string username, string displayName, string password);

    AuthenticationResult Authenticate(string username, string password);

    IReadOnlyList<UserAccount> GetAccounts(UserAccount requester);

    UserAccount CreateAccount(
        UserAccount requester,
        string username,
        string displayName,
        string temporaryPassword,
        UserRole role,
        int? driverId = null);

    void SetAccountActive(UserAccount requester, int targetUserId, bool isActive);

    void ResetPassword(UserAccount requester, int targetUserId, string temporaryPassword);

    void ChangePassword(int userId, string currentPassword, string newPassword);
}
