using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Services;

public enum AppPermission
{
    ManageCustomers,
    ManageOrders,
    ManageDrivers,
    ViewReports,
    ManageAccounts,
    ManageInventory,
    ManageFleet,
    ManageDispatch,
    UpdateRouteProgress
}

public static class AuthorizationService
{
    /// <summary>Kiểm tra vai trò và trạng thái tài khoản trước khi mở chức năng.</summary>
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
                AppPermission.ManageInventory or
                AppPermission.ManageFleet or
                AppPermission.ManageDispatch or
                AppPermission.UpdateRouteProgress or
                AppPermission.ViewReports,
            UserRole.WarehouseStaff => permission is AppPermission.ManageInventory,
            UserRole.Driver => permission is AppPermission.UpdateRouteProgress,
            _ => false
        };
    }
}
