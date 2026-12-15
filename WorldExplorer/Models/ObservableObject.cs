// ===== Models/ObservableObject.cs =====
using System.ComponentModel;
using System.Runtime.CompilerServices;
namespace WorldExplorer.Models;

//use when a property value changes, without repeating the code in every calss
public class ObservableObject : INotifyPropertyChanged
{
        public event PropertyChangedEventHandler? PropertyChanged;

    //caller member automatically fills in the calling property's name
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}