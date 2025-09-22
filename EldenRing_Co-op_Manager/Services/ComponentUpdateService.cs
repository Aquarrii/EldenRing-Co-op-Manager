using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EldenRing_CO_OP_Manager.Services;

public static class ComponentUpdateService
{
    public static event Action<bool>? PlayingStateChanged;
    public static void SetPlaying(bool playingState) => PlayingStateChanged?.Invoke(playingState);

    public static event Action<TimeSpan>? PlayTimerChanged;
    public static void UpdatePlayTimer(TimeSpan playTime) => PlayTimerChanged?.Invoke(playTime);

    public static event Action? ConfigStateChanged;
    public static void UpdateUI() => ConfigStateChanged?.Invoke();
}
