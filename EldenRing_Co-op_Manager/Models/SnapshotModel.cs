using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EldenRing_CO_OP_Manager.Models;

public class SnapshotModel : INotifyPropertyChanged
{
    private string? name;
    public string? Name 
    {
        get => name;
        set 
        {
            name = value;
            OnPropertyChanged(nameof(Name));
        }
    }

    private string? path;
    public string? Path 
    {
        get => path;
        set 
        {
            path = value;
            OnPropertyChanged(nameof(Path));
        }
    }


    private DateTime? lastUpdated;
    public DateTime? LastUpdated 
    {
        get => lastUpdated;
        set 
        {
            lastUpdated = value;
            OnPropertyChanged(nameof(LastUpdated));
        }
    }



    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
