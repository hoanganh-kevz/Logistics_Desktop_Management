using LogisticsDesktop.DAL.Models;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.DAL.Interfaces;

public interface IUserAccountRepository
{
    int Count();

    UserCredentialRecord? GetCredentialByUsername(string username);

    UserCredentialRecord? GetCredentialById(int userId);

    IReadOnlyList<UserAccount> GetAll();

    UserAccount Add(UserAccount account, byte[] passwordHash, byte[] passwordSalt, int passwordIterations);

    UserAccount AddInitialAdministrator(UserAccount account, byte[] passwordHash, byte[] passwordSalt, int passwordIterations);

    void UpdateLoginState(int userId, int failedLoginCount, DateTime? lockedUntil, DateTime? lastLoginAt);

    void UpdatePassword(int userId, byte[] passwordHash, byte[] passwordSalt, int passwordIterations, bool mustChangePassword);

    void SetActive(int userId, bool isActive);
}
