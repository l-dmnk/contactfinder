using System.Collections.ObjectModel;
using System.Windows;
using nevjegykezelo.Models;

namespace nevjegykezelo.ViewModels
{
    //uj osztaly TorlesNezetModel neven, ami megorokli az AlapNezetModel tulajdonsagait,
    //peldaul az Ertesit() metodust, ami a property-k valtozasat jelzi a View-nak
    public class TorlesNezetModel : AlapNezetModel
    {
        //valtozo, ami tarolja hogy melyik nevjegy van
        //kijelolve a listabol
        //privat, mert kivulrol nem lehet kozvetlenul beleirni
        private Nevjegy _kivalasztott;

        //ui-ban megjeleno lista
        //observable collection, mert ha torolnek/hozzaadnak
        //egy elemet akkor az automatikusan fog frissulni
        public ObservableCollection<Nevjegy> Nevjegyek { get; set; }

        //property (tulajdonsag), ami a _kivalasztott valtozot kezeli
        //ertesit() -> ui: "valtozott a kijelolt elem, frissitsd magad"
        public Nevjegy Kivalasztott
        {
            get => _kivalasztott;
            set { _kivalasztott = value; Ertesit(); }
        }

        //gomb / kattintas parancs "RelayCommand"
        public EgyszeruParancs TorlesParancs { get; }

        //konstruktor. akkor fut le amikor letrejon az osztaly
        //NevjegySzolgaltatas.Betolt() beolvassa a txt-t, feltolti a listat
        //new EgyszeruParancs(...) letrehoz egy parancsot:
        //elso parameter: Torol metodus (mit csinaljon?)
        //masodik parameter: csak akkor ha van kivalasztott nevjegy (mikor legyen aktiv?)
        public TorlesNezetModel()
        {
            Nevjegyek = new ObservableCollection<Nevjegy>(NevjegySzolgaltatas.Betolt());
            TorlesParancs = new EgyszeruParancs(Torol, () => Kivalasztott != null);
        }


        //figyelmezteto ablak, ha "igen"t nyom akkor kitorli a listabol
        //a kivalasztott elemet, ha "nem"et akkor nem csinal semmit
        private void Torol()
        {
            if (MessageBox.Show(
                $"biztos vagy benne, hogy törlöd {Kivalasztott.Nev} adatait a rendszerből?",
                "figyelmeztetés",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                NevjegySzolgaltatas.Torol(Kivalasztott);
                Nevjegyek.Remove(Kivalasztott);
            }
        }
    }
}
