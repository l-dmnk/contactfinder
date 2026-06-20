using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace nevjegykezelo.ViewModels
{
    public class AlapNezetModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected void Ertesit([CallerMemberName] string nev = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nev));
        }
    }
}
