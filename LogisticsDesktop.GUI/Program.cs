using LogisticsDesktop.DTO.Models;
using LogisticsDesktop.GUI.Composition;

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
            var services = ServiceFactory.CreateApplicationServices();
            using var loginForm = new Forms.FrmLogin(services.UserAccountService);
            if (loginForm.ShowDialog() != DialogResult.OK || loginForm.AuthenticatedUser is not UserAccount user)
            {
                return;
            }

            if (user.MustChangePassword)
            {
                using var changePasswordForm = new Forms.FrmChangePassword(services.UserAccountService, user, forced: true);
                if (changePasswordForm.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
            }

            Application.Run(new Forms.FrmMain(user, services));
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
