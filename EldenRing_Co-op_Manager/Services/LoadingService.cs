using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EldenRing_CO_OP_Manager.Services;

public static class LoadingService
{
    public static event Action<bool>? LoadingChanged;
    public static void SetLoading(bool isLoading) => LoadingChanged?.Invoke(isLoading);
}
