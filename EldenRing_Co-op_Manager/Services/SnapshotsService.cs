using EldenRing_CO_OP_Manager.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.IO;
using System.Collections.ObjectModel;
using System.Security.Cryptography;

namespace EldenRing_CO_OP_Manager.Services;

public static class SnapshotsService
{
    private static readonly string _config_file = "snapshots_config.json";
    public static ObservableCollection<SnapshotModel> Snapshots { get; set; } = new();


    static SnapshotsService() 
    {
        // If the snapshots config file does not exist, create it with default values
        if (!File.Exists(_config_file))
        {
            SaveConfig();
            return;
        }

        // Config found, attempt read
        try
        {
            string json = File.ReadAllText(_config_file);
            var snapshots = JsonSerializer.Deserialize<ObservableCollection<SnapshotModel>>(json);
            
            // Handle if deserialization returns null (e.g., empty or invalid file)
            if (snapshots == null)
                throw new Exception();

            Snapshots = snapshots;

            return;
        }
        catch
        {
            SaveConfig();

            return;
        }
        finally
        {
            LoadingService.SetLoading(false);
        }
    }


    public static void SaveConfig()
    {
        string json = JsonSerializer.Serialize(Snapshots, new JsonSerializerOptions { WriteIndented = true });

        File.WriteAllText(_config_file, json);
    }


    public static void TakeSnapshot(SnapshotModel snapshot)
    {
        // Get Current Path
        string basePath = $"{Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)}\\EldenRing";
        string[] dirs = Directory.GetDirectories(basePath);
        // assume single directory
        string saveFilePath = $"{dirs[0]}\\ER0000.co2";

        // Copy File to snapshots folder
        if (Directory.Exists("./snapshots") == false) 
        {
            Directory.CreateDirectory("./snapshots");
        }

        // Generate File Name
        try
        {
            using SHA256 sha256 = SHA256.Create();
            string fileName = $"{Convert.ToHexString(sha256.ComputeHash(File.ReadAllBytes(saveFilePath)))}.co2";
            snapshot.Path = $"snapshots/{fileName}";

            File.Copy(saveFilePath, snapshot.Path);

            Snapshots.Add(snapshot);

            // Save Config
            SaveConfig();
        }
        catch (Exception ex) 
        {
            LoggingService.Log(ex.Message);
        }
        
    }


    public static void LoadSnapshot(SnapshotModel snapshot) 
    {
        // First check to see if a snapshot doesn't exist for the latest save
        // Get Current Path
        string basePath = $"{Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)}\\EldenRing";
        string[] dirs = Directory.GetDirectories(basePath);
        // assume single directory
        string saveFilePath = $"{dirs[0]}\\ER0000.co2";

        using SHA256 sha256 = SHA256.Create();
        string fileName = $"{Convert.ToHexString(sha256.ComputeHash(File.ReadAllBytes(saveFilePath)))}.co2";

        // Auto-generate a snapshot to save the most recent save
        if (File.Exists($"snapshots/{fileName}") == false) 
        {
            var LastUpdated = DateTime.Now;
            TakeSnapshot(new SnapshotModel
            {
                Name = $"Auto-Generated {LastUpdated}",
                LastUpdated = LastUpdated
            });
        }

        // Now that the data is saved, we can load the snapshot
        if(snapshot.Path is not null)
            File.Copy(snapshot.Path, saveFilePath, overwrite: true);

        LoggingService.Log($"Successfully loaded {snapshot.Name}");
    }


    public static void DeleteSnapshot(SnapshotModel snapshot) 
    {
        if(snapshot.Path is not null)
            File.Delete(snapshot.Path);

        Snapshots.Remove(snapshot);
        SaveConfig();
    }
}
