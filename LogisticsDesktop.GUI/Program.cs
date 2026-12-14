using LogisticsDesktop.BLL.Services;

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
            var services = ServiceFactory.CreateServices();
            var driverService = ServiceFactory.CreateDriverService();
            var reportService = ServiceFactory.CreateReportService();
            Application.Run(new Forms.FrmMain(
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
