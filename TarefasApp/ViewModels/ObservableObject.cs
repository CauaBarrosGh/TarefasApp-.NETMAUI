// Local: ViewModels/ObservableObject.cs (ou Helpers/ObservableObject.cs)

using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TarefasApp.ViewModels
{
    public class ObservableObject : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}