using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;

namespace EldenRing_CO_OP_Manager.Models;

public class ERSCSettingsModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));


    #region GAMEPLAY
    private bool _allow_invaders; // ; Invaders are other players that will join your world uninvited and try to kill you and your party.  0=FALSE  1=TRUE
    public bool allow_invaders 
    {
        get => _allow_invaders;
        set 
        { 
            _allow_invaders = value;
            OnPropertyChanged(nameof(allow_invaders));
        }
    }

    private bool _death_debuffs; // ; Debuffs (Rot Essence) will be acquired when you die, and will only be cured when you sit at a bonfire.  0=FALSE  1=TRUE
    public bool death_debuffs 
    {
        get => _death_debuffs;
        set
        {
            _death_debuffs = value;
            OnPropertyChanged(nameof(death_debuffs));
        }
    }


    private bool _allow_summons; // ; Spirit summons can aid you in multiplayer.  0=FALSE  1=TRUE
    public bool allow_summons 
    {
        get => _allow_summons;
        set 
        {
            _allow_summons = value;
            OnPropertyChanged(nameof(allow_summons));
        }
    }


    private int _overhead_player_display; // ; 0 = Normal | 1 = None | 2 = Display player ping | 3 = Display player soul level | 4 = Display player death count | 5 = Soul level AND ping
    public int overhead_player_display 
    {
        get => -_overhead_player_display;
        set 
        {
            _overhead_player_display = value;
            OnPropertyChanged(nameof(overhead_player_display));
        }
    }


    private bool _skip_splash_screens; // ; Whether to skip the intro logos when booting the game. 0 = FALSE 1 = TRUE
    public bool skip_splash_screens 
    {
        get => _skip_splash_screens;
        set 
        {
            _skip_splash_screens = value;
            OnPropertyChanged(nameof(skip_splash_screens));
        }
    }


    private int _default_boot_master_volume; // ; Game volume before initial save load. 0 = MUTE 10 = MAX
    public int default_boot_master_volume 
    {
        get => _default_boot_master_volume;
        set 
        {
            _default_boot_master_volume = value;
            OnPropertyChanged(nameof(default_boot_master_volume));
        }
    }
    #endregion

    #region SCALING
    private int _enemy_health_scaling; // ; Amount of enemy health (%) per player for each enemy. (Default: 35 = 35% more enemy health per player)
    public int enemy_health_scaling 
    {
        get => _enemy_health_scaling;
        set
        {
            _enemy_health_scaling = value;
            OnPropertyChanged(nameof(enemy_health_scaling));
        }  
    }

    private int _enemy_damage_scaling; // ; Amount of enemy damage (%) per player for each enemy. (Default: 0 = 0% more enemy damage per player)
    public int enemy_damage_scaling 
    {
        get => _enemy_damage_scaling;
        set 
        {
            _enemy_damage_scaling = value;
            OnPropertyChanged(nameof(enemy_damage_scaling));
        }
    }


    private int _enemy_posture_scaling; // ; Amount of enemy posture absorption (%) per player for each enemy. (Default: 15 = 15% more per player)
    public int enemy_posture_scaling 
    {
        get => _enemy_posture_scaling;
        set 
        {
            _enemy_posture_scaling = value;
            OnPropertyChanged(nameof(enemy_posture_scaling));
        }
    }

    private int _boss_health_scaling; // ; Amount of boss health (%) per player for bosses. (Default: 100 = 100% more boss health per player)
    public int boss_health_scaling 
    {
        get => _boss_health_scaling;
        set 
        {
            _boss_health_scaling = value;
            OnPropertyChanged(nameof(boss_health_scaling));
        }
    }

    private int _boss_damage_scaling; // ; Amount of enemy damage (%) per player for bosses. (Default: 0 = 0% more enemy damage towards players, per player)
    public int boss_damage_scaling 
    {
        get => _boss_damage_scaling;
        set 
        {
            _boss_damage_scaling = value;
            OnPropertyChanged(nameof(boss_damage_scaling));
        }
    }

    private int _boss_posture_scaling; // ; Amount of boss posture absorption (%) per player for bosses. (Default: 20 = 20% more boss posture per player)
    public int boss_posture_scaling 
    {
        get => _boss_posture_scaling;
        set 
        {
            _boss_posture_scaling = value;
            OnPropertyChanged(nameof(boss_posture_scaling));
        }
    }
    #endregion

    #region PASSWORD
    private string? _cooppassword; // ; Session password
    public string? cooppassword 
    {
        get => _cooppassword;
        set 

        {
            _cooppassword = value;
            OnPropertyChanged(nameof(cooppassword));
        }
    }
    #endregion

    #region SAVE
    public const string save_file_extension = "co2"; // ;Your save file extension (in the vanilla game this is .sl2). Use any alphanumeric characters (limit = 120)
    #endregion

    #region LANGUAGE
    public const string mod_language_override = ""; // ;Leave this blank unless you want to load a custom locale file. The mod will default to your game language.
    #endregion
}
