using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EldenRing_CO_OP_Manager.Models;
using EldenRing_CO_OP_Manager.Pages;

namespace EldenRing_CO_OP_Manager.Services;

public static class PageService
{
    public static HomePage HomePage { get; } = new HomePage();
    public static ManagePage ManagePage { get; } = new ManagePage();
    public static SettingsPage SettingsPage { get; private set; } = new SettingsPage();
    public static SnapshotsPage SnapshotsPage { get; } = new SnapshotsPage();

    public static void RefreshSettings() 
    {
        SettingsPage = new SettingsPage();
    }
}
