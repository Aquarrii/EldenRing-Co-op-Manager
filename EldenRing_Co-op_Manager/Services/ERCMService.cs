using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace EldenRing_CO_OP_Manager.Services;

public class ERCMService
{
    #region Singleton
    private static readonly Lazy<ERCMService> _instance = new Lazy<ERCMService>(() => new ERCMService());
    public static ERCMService Instance => _instance.Value;
    private ERCMService() 
    {
   
    } // enforces singleton usage
    #endregion

    // Install
    public async Task<bool> InstallAsync() 
    {
        // Ensure game is installed
        if (ConfigService.Instance.Config.IsGameInstalled == false) 
        {
            LoggingService.Log("Elden Ring is not found");
            return false;
        }

        // Get Zip
        var zipBytes = await ScrapingService.DownloadZip();
        if (zipBytes == null)
            return false;
        

        // Extract
        string tempZipPath = Path.GetTempFileName();
        await File.WriteAllBytesAsync(tempZipPath, zipBytes);

        // Copy Files
        if (string.IsNullOrEmpty(ConfigService.Instance.Config.GamePath) || !Directory.Exists(ConfigService.Instance.Config.GamePath))
        {
            LoggingService.Log("Set the Game path in the Settings menu.");
            return false;
        }
        
            
        ZipFile.ExtractToDirectory(tempZipPath, ConfigService.Instance.Config!.GamePath, overwriteFiles: true);

        // Clean Up Zip File
        File.Delete(tempZipPath);

        // Set Version
        var latestVersion = await ScrapingService.GetLatestVersion();
        if (latestVersion == null)
        {
            LoggingService.Log("Could not verfy ERSC version..");
            return false;
        }
        

        ConfigService.Instance.Config.ERSCVersion = latestVersion;
        ConfigService.Instance.SaveERSCConfig();
        ComponentUpdateService.UpdateUI();
        return true;
    }


    // Uninstall
    public bool Uninstall() 
    {
        try
        {
            // Construct Paths
            var gamePath = ConfigService.Instance.Config.GamePath;
            if (gamePath == null)
                throw new ArgumentNullException(nameof(gamePath), "Game path is null");

            var exePath = Path.Combine(gamePath, ConfigService.Instance.Config.ERSCExecutableName);
            var coopFolderPath = Path.Combine(gamePath, "SeamlessCoop");

            // Delete ERSC exe
            if (File.Exists(exePath))
                File.Delete(exePath);

            // Delete Seamless Coop Folder
            if (Directory.Exists(coopFolderPath))
                Directory.Delete(coopFolderPath, recursive: true);

            // Update the Config
            ConfigService.Instance.Config.ERSCVersion = null;
            return true;
        }
        catch (Exception ex)
        {
            LoggingService.Log($"Could not uninstall ERSC... Error: {ex.Message}");
            return false;
        }
        finally 
        {
            ConfigService.Instance.SaveERSCConfig();
            ComponentUpdateService.UpdateUI();
        }
    }


    // Update
    // CheckForUpdate
    // Play
    public void Play() 
    {
        // 1. Ensure Elden Ring is installed
        if (ConfigService.Instance.Config.IsERSCInstalled == false) 
        {
            LoggingService.Log("ERSC is not installed. Please install to play Elden Ring Seamless Co-op.");
            return;
        }

        // 2. Attempt to launch ersc.exe
        LoadingService.SetLoading(true);
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = $"{ConfigService.Instance.Config.GamePath}\\{ConfigService.Instance.Config.ERSCExecutableName}",
                UseShellExecute = true, // no need to redirect standard output
                WorkingDirectory = ConfigService.Instance.Config.GamePath
            };

            var process = Process.Start(psi);

            if (process != null) 
            {
                GameSessionService.StartSession(process);
            }

        }
        catch 
        {
            LoggingService.Log("Error launching ersc.exe!");
        }
        finally 
        {
            LoadingService.SetLoading(false);
        }
    }
}
