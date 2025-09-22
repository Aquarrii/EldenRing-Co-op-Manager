using EldenRing_CO_OP_Manager.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace EldenRing_CO_OP_Manager.Services;

public class ConfigService
{
    public ERSCConfigModel Config { get; set; } = new();

    #region Singleton
    private static readonly Lazy<ConfigService> _instance = new Lazy<ConfigService>(() => new ConfigService());
    public static ConfigService Instance => _instance.Value;
    private ConfigService() { } // enforce singleton
    #endregion

    private const string _config_file_name = "ERSCConfig.json";
    private static readonly string _config_base_directory = AppContext.BaseDirectory;
    private static readonly string _config_file_path = Path.Combine(_config_base_directory, _config_file_name);


    public void Initialize()
    {
        GetERSCConfig();
    }

    
    private void GetERSCConfig()
    {
        // If the config file does not exist, create it with default values
        if (!File.Exists(_config_file_path))
        {
            Config = new ERSCConfigModel();
            SaveERSCConfig();

            return;
        }

        // Config found, attempt read
        try
        {
            string json = File.ReadAllText(_config_file_path);
            var config = JsonSerializer.Deserialize<ERSCConfigModel>(json);

            // Handle if deserialization returns null (e.g., empty or invalid file)
            if (config == null)
                throw new Exception();

            Config = config;

            return;
        }
        catch
        {
            Config = new ERSCConfigModel();
            SaveERSCConfig();

            return;
        }
        finally
        {
            LoadingService.SetLoading(false);
        }
    }


    public void SaveERSCConfig()
    {
        // Serialize the configuration object
        string json = JsonSerializer.Serialize(Config, new JsonSerializerOptions { WriteIndented = true });

        // Save config
        File.WriteAllText(_config_file_path, json);
    }
}
