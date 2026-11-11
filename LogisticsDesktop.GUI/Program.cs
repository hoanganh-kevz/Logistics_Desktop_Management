using LogisticsDesktop.BLL.Services;

namespace LogisticsDesktop.GUI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        var services = ServiceFactory.CreateServices();
        Application.Run(new Forms.FrmMain(services.CustomerService, services.OrderService));
    }
}
