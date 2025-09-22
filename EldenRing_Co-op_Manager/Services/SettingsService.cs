using EldenRing_CO_OP_Manager.Models;
using IniParser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EldenRing_CO_OP_Manager.Services;

public class SettingsService
{
    private readonly FileIniDataParser iniDataParser = new();
    public ERSCSettingsModel? Load() 
    {
        if (ConfigService.Instance.Config.IsGameInstalled) 
        {
            try
            {
                var data = iniDataParser.ReadFile(ConfigService.Instance.Config.ERSCSettingsPath);
                return new ERSCSettingsModel
                {
                    // GAMEPLAY
                    allow_invaders = data["GAMEPLAY"]["allow_invaders"] == "1",
                    death_debuffs = data["GAMEPLAY"]["death_debuffs"] == "1",
                    allow_summons = data["GAMEPLAY"]["allow_summons"] == "1",
                    overhead_player_display = int.Parse(data["GAMEPLAY"]["overhead_player_display"]),
                    skip_splash_screens = data["GAMEPLAY"]["skip_splash_screens"] == "1",
                    default_boot_master_volume = int.Parse(data["GAMEPLAY"]["default_boot_master_volume"]),

                    // SCALING
                    enemy_health_scaling = int.Parse(data["SCALING"]["enemy_health_scaling"]),
                    enemy_damage_scaling = int.Parse(data["SCALING"]["enemy_damage_scaling"]),
                    enemy_posture_scaling = int.Parse(data["SCALING"]["enemy_posture_scaling"]),
                    boss_health_scaling = int.Parse(data["SCALING"]["boss_health_scaling"]),
                    boss_damage_scaling = int.Parse(data["SCALING"]["boss_damage_scaling"]),
                    boss_posture_scaling = int.Parse(data["SCALING"]["boss_posture_scaling"]),

                    // PASSWORD
                    cooppassword = data["PASSWORD"]["cooppassword"],

                    // SAVE
                    // save_file_extension = data["SAVE"]["save_file_extension"],

                    // LANGUAGE
                    // mod_language_override = data["LANGUAGE"]["mod_language_override"]
                };
            }
            catch
            {
                LoggingService.Log("Could not load settings.ini");
                return new ERSCSettingsModel();
            }
        }

        return null;
    }


    public void Save(RootSettingsModel rootSettings) 
    {
        try
        {
            if (ConfigService.Instance.Config.IsERSCInstalled) 
            {
                var data = iniDataParser.ReadFile(ConfigService.Instance.Config.ERSCSettingsPath);

                // GAMEPLAY
                data["GAMEPLAY"]["allow_invaders"] = rootSettings.ERSCSettings.allow_invaders ? "1" : "0";
                data["GAMEPLAY"]["death_debuffs"] = rootSettings.ERSCSettings.death_debuffs ? "1" : "0";
                data["GAMEPLAY"]["allow_summons"] = rootSettings.ERSCSettings.allow_summons ? "1" : "0";
                data["GAMEPLAY"]["overhead_player_display"] = rootSettings.ERSCSettings.overhead_player_display.ToString();
                data["GAMEPLAY"]["skip_splash_screens"] = rootSettings.ERSCSettings.skip_splash_screens ? "1" : "0";
                data["GAMEPLAY"]["default_boot_master_volume"] = rootSettings.ERSCSettings.default_boot_master_volume.ToString();

                // SCALING
                data["SCALING"]["enemy_health_scaling"] = rootSettings.ERSCSettings.enemy_health_scaling.ToString();
                data["SCALING"]["enemy_damage_scaling"] = rootSettings.ERSCSettings.enemy_damage_scaling.ToString();
                data["SCALING"]["enemy_posture_scaling"] = rootSettings.ERSCSettings.enemy_posture_scaling.ToString();
                data["SCALING"]["boss_health_scaling"] = rootSettings.ERSCSettings.boss_health_scaling.ToString();
                data["SCALING"]["boss_damage_scaling"] = rootSettings.ERSCSettings.boss_damage_scaling.ToString();
                data["SCALING"]["boss_posture_scaling"] = rootSettings.ERSCSettings.boss_posture_scaling.ToString();

                // PASSWORD
                data["PASSWORD"]["cooppassword"] = rootSettings.ERSCSettings.cooppassword ?? string.Empty;

                // SAVE
                // data["SAVE"]["save_file_extension"] = model.save_file_extension;

                // LANGUAGE
                // data["LANGUAGE"]["mod_language_override"] = model.mod_language_override;

                // Write back to file
                iniDataParser.WriteFile(ConfigService.Instance.Config.ERSCSettingsPath, data);
            }


            ConfigService.Instance.Config.GamePath = rootSettings.ERSCConfig.GamePath;
            ConfigService.Instance.SaveERSCConfig();
            
            LoggingService.Log("Successfully saved settings");
        }
        catch 
        {
            LoggingService.Log("Could not save to settings.ini");
        }
    }

    public void Restore() 
    {
        if (ConfigService.Instance.Config.IsERSCInstalled) 
        {
            try
            {
                var data = iniDataParser.ReadFile(ConfigService.Instance.Config.ERSCSettingsPath);

                // GAMEPLAY
                data["GAMEPLAY"]["allow_invaders"] = "1";
                data["GAMEPLAY"]["death_debuffs"] = "1";
                data["GAMEPLAY"]["allow_summons"] = "1";
                data["GAMEPLAY"]["overhead_player_display"] = "0";
                data["GAMEPLAY"]["skip_splash_screens"] = "0";
                data["GAMEPLAY"]["default_boot_master_volume"] = "5";

                // SCALING
                data["SCALING"]["enemy_health_scaling"] = "35";
                data["SCALING"]["enemy_damage_scaling"] = "0";
                data["SCALING"]["enemy_posture_scaling"] = "15";
                data["SCALING"]["boss_health_scaling"] = "100";
                data["SCALING"]["boss_damage_scaling"] = "0";
                data["SCALING"]["boss_posture_scaling"] = "20";

                // PASSWORD
                data["PASSWORD"]["cooppassword"] = string.Empty;

                // SAVE
                // data["SAVE"]["save_file_extension"] = model.save_file_extension;

                // LANGUAGE
                // data["LANGUAGE"]["mod_language_override"] = model.mod_language_override;

                // Write back to file
                iniDataParser.WriteFile(ConfigService.Instance.Config.ERSCSettingsPath, data);
                Load();
                LoggingService.Log("Successfully restored settings.ini");
            }
            catch
            {
                LoggingService.Log("Could not save to settings.ini");
            }
        }
    }
}
