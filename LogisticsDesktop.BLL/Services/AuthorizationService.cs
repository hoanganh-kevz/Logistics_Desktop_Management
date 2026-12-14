using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Services;

public enum AppPermission
{
    ManageCustomers,
    ManageOrders,
    ManageDrivers,
    ViewReports,
    ReconcilePayments,
    ManageAccounts
}

public static class AuthorizationService
{
    public static bool CanAccess(UserAccount? user, AppPermission permission)
    {
        if (user is null || !user.IsActive)
        {
            return false;
        }

        return user.Role switch
        {
            UserRole.Administrator => true,
            UserRole.Dispatcher => permission is
                AppPermission.ManageCustomers or
                AppPermission.ManageOrders or
                AppPermission.ManageDrivers or
                AppPermission.ViewReports,
            _ => false
        };
    }
}
