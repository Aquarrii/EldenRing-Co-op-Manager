using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EldenRing_CO_OP_Manager.Services;

namespace EldenRing_CO_OP_Manager.Services;

public static class GameSessionService
{
    private static System.Timers.Timer? _timer;
    private static DateTime _startTime;
    private static Process? _process;

    private const string GameProcessName = "eldenring";

    public static void StartSession(Process process)
    {
        if (process == null || process.HasExited)
        {
            LoggingService.Log("Attempted to start a session with an invalid or already-exited process.");
            return;
        }

        _process = process;
        _startTime = DateTime.Now;
        ComponentUpdateService.SetPlaying(true);

        StartPlayTimer();
        MonitorGameExitAsync();
    }

    private static void StartPlayTimer()
    {
        _timer = new System.Timers.Timer(1000)
        {
            AutoReset = true
        };
        _timer.Elapsed += (_, _) =>
        {
            var elapsed = DateTime.Now - _startTime;
            ComponentUpdateService.UpdatePlayTimer(elapsed);
        };
        _timer.Start();
    }

    private static void MonitorGameExitAsync()
    {
        Task.Run(() =>
        {
            try
            {
                Thread.Sleep(5000); // Allow time for the game to fully initialize

                var gameProcess = Process.GetProcessesByName(GameProcessName).FirstOrDefault();
                if (gameProcess == null)
                {
                    LoggingService.Log("Game process not found after launch.");
                    StopSession();
                    return;
                }

                gameProcess.WaitForExit();
                StopSession();
            }
            catch (Exception ex)
            {
                LoggingService.Log($"Error while monitoring game process: {ex.Message}");
            }
        });
    }

    public static void StopSession()
    {
        _timer?.Stop();
        _timer?.Dispose();
        _timer = null;

        _process?.Dispose();
        _process = null;

        ComponentUpdateService.SetPlaying(false);

        var sessionDuration = DateTime.Now - _startTime;
        LoggingService.Log($"ERSC session ended. Total playtime: {sessionDuration:hh\\:mm\\:ss}");
    }
}
