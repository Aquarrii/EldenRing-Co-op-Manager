using EldenRing_CO_OP_Manager.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EldenRing_CO_OP_Manager.Models;

public class RootSettingsModel
{
    public ERSCConfigModel ERSCConfig => ConfigService.Instance.Config;
    public ERSCSettingsModel ERSCSettings { get; set; } = new();
}
