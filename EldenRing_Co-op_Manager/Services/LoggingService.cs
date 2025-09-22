using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EldenRing_CO_OP_Manager.Services;

public static class LoggingService
{
    public static event Action<string>? LogAction;
    public static void Log(string message) => LogAction?.Invoke(message);
}
