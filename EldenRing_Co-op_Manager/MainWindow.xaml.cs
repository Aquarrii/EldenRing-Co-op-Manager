using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using EldenRing_CO_OP_Manager.Pages;
using EldenRing_CO_OP_Manager.Services;

namespace EldenRing_CO_OP_Manager
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoggingService.LogAction += LogMessage;
            LoadingService.LoadingChanged += SetLoading;
            ComponentUpdateService.ConfigStateChanged += SetERSCVersion;
            SetERSCVersion();
            MainFrame.Navigate(PageService.HomePage);
        }


        private void LogMessage(string message) => System.Windows.Application.Current.Dispatcher.Invoke(() => 
        { 
            Log_TextBlock.Text = message;

            // Force layout update so scrollbar visibility is correct
            Log_ScrollViewer.UpdateLayout();

            if (this.Log_ScrollViewer.ComputedHorizontalScrollBarVisibility == Visibility.Visible)
            {
                this.Log_ScrollViewer.Padding = new Thickness(0, 0, 0, 15);
                this.Log_Icon.Padding = new Thickness(0, 0, 0, 15);
                this.Copy.Padding = new Thickness(0, 0, 0, 15);
            }
            else 
            {
                this.Log_ScrollViewer.Padding = new Thickness(0);
                this.Log_Icon.Padding = new Thickness(0);
                this.Copy.Padding = new Thickness(0);
            }
        });


        private void SetLoading(bool isLoading) 
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                if (isLoading)
                {
                    Loading_ProgressBar.Visibility = Visibility.Visible;
                    return;
                }

                Loading_ProgressBar.Visibility = Visibility.Hidden;
            });
        }


        private void Nav_ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MainFrame == null)
                return; // Prevent crash during early initialization

            if (sender is System.Windows.Controls.ListView listView && listView.SelectedItem is System.Windows.Controls.ListViewItem item) 
            {
                switch (item.Tag) 
                {
                    case "HomePage":
                        MainFrame.Navigate(PageService.HomePage);
                        break;
                    case "ManagePage":
                        MainFrame.Navigate(PageService.ManagePage);
                        break;
                    case "SnapshotsPage":
                        MainFrame.Navigate(PageService.SnapshotsPage);
                        break;
                    case "SettingsPage":
                        MainFrame.Navigate(PageService.SettingsPage);
                        break;
                    default:
                        MainFrame.Navigate(PageService.HomePage);
                        break;
                }
            }
        }

        private void SetERSCVersion() 
        {
            if (ConfigService.Instance.Config.IsERSCInstalled && ConfigService.Instance.Config.ERSCVersion != null)
                ERSCVersion_TextBlock.Text = $"Elden Ring Seamless Co-op Version: {ConfigService.Instance.Config.ERSCVersion}";
            else if (ConfigService.Instance.Config.IsERSCInstalled && ConfigService.Instance.Config.ERSCVersion == null)
                ERSCVersion_TextBlock.Text = "Elden Ring Seamless Co-op Version: UNKNOWN";
            else
                ERSCVersion_TextBlock.Text = "Elden Ring Seamless Co-op is not installed.";
        }

        private void Copy_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            System.Windows.Clipboard.SetText(Log_TextBlock.Text);
        }
    }
}