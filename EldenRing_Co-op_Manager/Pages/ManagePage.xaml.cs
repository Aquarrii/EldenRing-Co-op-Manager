using EldenRing_CO_OP_Manager.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace EldenRing_CO_OP_Manager.Pages
{
    /// <summary>
    /// Interaction logic for ManagePage.xaml
    /// </summary>
    public partial class ManagePage : Page
    {
        public ManagePage()
        {
            InitializeComponent();
            ComponentUpdateService.ConfigStateChanged += UpdateUI;
            UpdateUI();
        }

        private void UpdateUI() 
        {
            if (ConfigService.Instance.Config.IsERSCInstalled)
            {
                // Click Event
                Install_Button.Visibility = Visibility.Hidden;
                Uninstall_Button.Visibility = Visibility.Visible;
                Update_Button.Visibility = Visibility.Visible;
            }
            else 
            {
                // Click Event
                Install_Button.Visibility = Visibility.Visible;
                Uninstall_Button.Visibility = Visibility.Hidden;
                Update_Button.Visibility = Visibility.Hidden;
            }
        }

        private void Button_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e) => Mouse.OverrideCursor = System.Windows.Input.Cursors.Hand;

        private void Button_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e) => Mouse.OverrideCursor = null;

        private async void Install_Button_Click(object sender, RoutedEventArgs e)
        {
            LoadingService.SetLoading(true);
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
            Install_Button.IsEnabled = false;

            var result = await ERCMService.Instance.InstallAsync();
            if (result)
                LoggingService.Log("Successfully Installed ERSC... Be sure to set the Session Password in the Settings Tab.");

                Mouse.OverrideCursor = null;
            Install_Button.IsEnabled = true;
            LoadingService.SetLoading(false);
            PageService.RefreshSettings();
        }


        private void Uninstall_Button_Click(object sender, RoutedEventArgs e)
        {
            var result = ERCMService.Instance.Uninstall();
            if (result)
                LoggingService.Log("Successfully Uninstalled ERSC...");

            PageService.RefreshSettings();
        }


        private async void Update_Button_Click(object sender, RoutedEventArgs e)
        {
            LoadingService.SetLoading(true);
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
            Install_Button.IsEnabled = false;

            var uninstallResult = ERCMService.Instance.Uninstall();
            var installResult = await ERCMService.Instance.InstallAsync();
            if (uninstallResult && installResult)
                LoggingService.Log("Successfully Updated ERSC...");

            Mouse.OverrideCursor = null;
            Install_Button.IsEnabled = true;
            LoadingService.SetLoading(false);
        }
    }
}
