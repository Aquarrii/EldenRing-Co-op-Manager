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
    /// Interaction logic for HomePage.xaml
    /// </summary>
    public partial class HomePage : Page
    {
        public HomePage()
        {
            InitializeComponent();

            ComponentUpdateService.PlayingStateChanged += IsPlaying;
            ComponentUpdateService.PlayTimerChanged += UpdatePlayTime;
        }

        private void Play_Button_Click(object sender, RoutedEventArgs e)
        {
            ERCMService.Instance.Play();
        }

        private void IsPlaying(bool isPlaying) 
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                if (isPlaying)
                {
                    PlayTime_TextBlock.Visibility = Visibility.Visible;
                    PlayButtonText_TextBlock.Text = "Playing";
                    PlayButtonIcon_TextBlock.Text = "\uE7FC";
                    Play_Button.IsEnabled = false;
                }
                else
                {
                    PlayTime_TextBlock.Visibility = Visibility.Hidden;
                    PlayButtonText_TextBlock.Text = "Play";
                    PlayButtonIcon_TextBlock.Text = "\uF5B0";
                    Play_Button.IsEnabled = true;
                }
            });
        }

        private void UpdatePlayTime(TimeSpan playTime) 
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                PlayTime_TextBlock.Text = $"Play Time: {playTime:hh\\:mm\\:ss}";
            });
        }

        private void Play_Button_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e) => Mouse.OverrideCursor = System.Windows.Input.Cursors.Hand;

        private void Play_Button_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e) => Mouse.OverrideCursor = null;
    }
}
