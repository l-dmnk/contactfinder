using System.Collections.ObjectModel;
using nevjegykezelo.Models;

namespace nevjegykezelo.ViewModels
{
    public class ListaNezetModel : AlapNezetModel
    {
        private Nevjegy _kivalasztott;

        public ObservableCollection<Nevjegy> Nevjegyek { get; set; }

        public Nevjegy Kivalasztott
        {
            get => _kivalasztott;
            set { _kivalasztott = value; Ertesit(); }
        }

        public ListaNezetModel()
        {
            Nevjegyek = new ObservableCollection<Nevjegy>(NevjegySzolgaltatas.Betolt());
        }
    }
}
