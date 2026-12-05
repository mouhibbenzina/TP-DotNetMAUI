using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TP4_BookExplorer.ViewModels;

public class BaseViewModel : INotifyPropertyChanged
{
    bool isBusy;
    public bool IsBusy
    {
        get => isBusy;
        set { isBusy = value; OnPropertyChanged(); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
