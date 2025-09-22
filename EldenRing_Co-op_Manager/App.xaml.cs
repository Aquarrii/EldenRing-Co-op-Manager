using EldenRing_CO_OP_Manager.Services;
using System.Windows;

namespace EldenRing_CO_OP_Manager
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : System.Windows.Application
    {
        private MainWindow? mainWindow { get; set; }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            ConfigService.Instance.Initialize();

            mainWindow = new();
            mainWindow.Show();
        }
    }

}
