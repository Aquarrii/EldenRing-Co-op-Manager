using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using static System.Windows.Forms.AxHost;

namespace EldenRing_CO_OP_Manager.Models;

public class ERSCConfigModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));


    #region Game
    [JsonIgnore]
    public string GameExecutableName { get; } = "eldenring.exe";

    // Here, I check for a default installation path for eldenring.exe
    // If the default path is not found, then the user is responsible for defining their path in the Settings tab in the UI.
    public string? GamePath { get; set; } = File.Exists($@"C:\Program Files (x86)\Steam\steamapps\common\ELDEN RING\Game\eldenring.exe") ? @"C:\Program Files (x86)\Steam\steamapps\common\ELDEN RING\Game"
                                                                                                                                         : string.Empty;          

    [JsonIgnore]
    public bool IsGameInstalled => File.Exists($"{this.GamePath}\\{this.GameExecutableName}") ? true : false;
    #endregion


    #region ERSC
    [JsonIgnore]
    public string ERSCExecutableName { get; } = "ersc_launcher.exe"; // Lives in the same directory as GamePath

    [JsonIgnore]
    public bool IsERSCInstalled => File.Exists($"{this.GamePath}\\{this.ERSCExecutableName}") ? true : false;
    
    [JsonIgnore] 
    public string ERSCSettingsPath => $"{GamePath}\\SeamlessCoop\\ersc_settings.ini";

    [JsonIgnore]
    public bool? IsERSCUpdateAvailable { get; set; } = false;
    public string? ERSCVersion { get; set; }
    #endregion

}
