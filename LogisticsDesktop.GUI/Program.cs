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
        var services = ServiceFactory.CreateServices();
        Application.Run(new Forms.FrmMain(services.CustomerService, services.OrderService));
    }
}
