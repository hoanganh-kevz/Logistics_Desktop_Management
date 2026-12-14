using LogisticsDesktop.BLL.Services;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.GUI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        try
        {
            var userAccountService = ServiceFactory.CreateUserAccountService();
            using var loginForm = new Forms.FrmLogin(userAccountService);
            if (loginForm.ShowDialog() != DialogResult.OK || loginForm.AuthenticatedUser is not UserAccount user)
            {
                return;
            }

            if (user.MustChangePassword)
            {
                using var changePasswordForm = new Forms.FrmChangePassword(userAccountService, user, forced: true);
                if (changePasswordForm.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
            }

            var services = ServiceFactory.CreateServices();
            var driverService = ServiceFactory.CreateDriverService();
            var reportService = ServiceFactory.CreateReportService();
            Application.Run(new Forms.FrmMain(
                user,
                userAccountService,
                services.CustomerService,
                services.OrderService,
                services.PaymentService,
                driverService,
                reportService));
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Không thể khởi động ứng dụng hoặc kết nối cơ sở dữ liệu.\nChi tiết: {ex.Message}",
                "Lỗi hệ thống",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
