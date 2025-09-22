using EldenRing_CO_OP_Manager.Models;
using EldenRing_CO_OP_Manager.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace EldenRing_CO_OP_Manager.Windows
{
    /// <summary>
    /// Interaction logic for SnapshotWindow.xaml
    /// </summary>
    public partial class SnapshotWindow : Window
    {
        private SnapshotModel? _snapshot = null;
        public SnapshotWindow(SnapshotModel? snapshot)
        {
            InitializeComponent();
            _snapshot = snapshot;

            if (_snapshot is not null)
            {
                this.Title = snapshot?.Name;
                this.Name_Textbox.Text = snapshot?.Name;
            }
            else 
            {
                this.Title = "New Snapshot";
                this.Load_Button.Visibility = Visibility.Collapsed;
                this.Delete_Button.Visibility= Visibility.Collapsed;
                
            }

        }

        private void Save_Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(this.Name_Textbox.Text) == false) 
            {
                if (_snapshot is not null)
                {
                    var snapshot = SnapshotsService.Snapshots.Where(x => x.LastUpdated == _snapshot?.LastUpdated).First();
                    snapshot.Name = this.Name_Textbox.Text;
                    snapshot.LastUpdated = DateTime.Now;
                }
                else 
                {
                    SnapshotsService.TakeSnapshot(new SnapshotModel 
                    {
                        Name = this.Name_Textbox.Text,
                        LastUpdated = DateTime.Now,
                    });
                }
                
                SnapshotsService.SaveConfig();
                this.Close();
            }
        }

        private void Load_Button_Click(object sender, RoutedEventArgs e)
        {
            if (_snapshot is not null)
            {
                var snapshot = SnapshotsService.Snapshots.Where(x => x.LastUpdated == _snapshot?.LastUpdated).First();
                SnapshotsService.LoadSnapshot(snapshot);
                this.Close();
            }
        }

        private void Delete_Button_Click(object sender, RoutedEventArgs e)
        {
            if (_snapshot is not null) 
            {
                SnapshotsService.DeleteSnapshot(_snapshot);
                this.Close();
            }
        }
    }
}
