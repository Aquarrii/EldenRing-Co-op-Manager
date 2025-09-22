using EldenRing_CO_OP_Manager.Models;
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
using System.Windows.Forms;


namespace EldenRing_CO_OP_Manager.Pages
{
    /// <summary>
    /// Interaction logic for SettingsPage.xaml
    /// </summary>
    public partial class SettingsPage : Page
    {
        private ERSCSettingsModel _settings;
        private SettingsService _settingsService = new();
        private RootSettingsModel _rootSettings = new();
        public SettingsPage()
        {
            InitializeComponent();

            // Read ini settings
            //_settings = _settingsService.Load();
            _rootSettings.ERSCSettings = _settingsService.Load();


            DataContext = _rootSettings;
        }

        private void Save_Button_Click(object sender, RoutedEventArgs e)
        {
            _rootSettings.ERSCConfig.GamePath = GamePath_TextBox.Text;
            _settingsService.Save(_rootSettings);
        }

        private void Restore_Button_Click(object sender, RoutedEventArgs e)
        {
            _settingsService.Restore();

            if (ConfigService.Instance.Config.IsERSCInstalled) 
            {
                // Reset UI Values
                _rootSettings.ERSCSettings.allow_invaders = true;
                _rootSettings.ERSCSettings.death_debuffs = true;
                _rootSettings.ERSCSettings.allow_summons = true;
                _rootSettings.ERSCSettings.overhead_player_display = 0;
                _rootSettings.ERSCSettings.skip_splash_screens = false;
                _rootSettings.ERSCSettings.default_boot_master_volume = 5;
                _rootSettings.ERSCSettings.enemy_health_scaling = 35;
                _rootSettings.ERSCSettings.enemy_damage_scaling = 0;
                _rootSettings.ERSCSettings.enemy_posture_scaling = 15;
                _rootSettings.ERSCSettings.boss_health_scaling = 100;
                _rootSettings.ERSCSettings.boss_damage_scaling = 0;
                _rootSettings.ERSCSettings.boss_posture_scaling = 20;
                _rootSettings.ERSCSettings.cooppassword = string.Empty;
            }
        }

        private void GamePath_TextBox_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true; // Prevent the textbox from focusing/typing

            using (var dialog = new FolderBrowserDialog()) 
            {
                dialog.Description = "Select path to ELDENRING.exe";

                if (dialog.ShowDialog() == DialogResult.OK) 
                {
                    GamePath_TextBox.Text = dialog.SelectedPath;
                }
            }
        }
    }
}
