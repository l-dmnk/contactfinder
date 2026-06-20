using System.Windows;
using nevjegykezelo.Models;

namespace nevjegykezelo.ViewModels
{

    //uj osztaly HozzaadasNezetModel neven ami orokol az AlapNezetModelbol
    //igy megkapja ez is az ertesit metodust
    public class HozzaadasNezetModel : AlapNezetModel
    {
        //ez a ket valtozo tarolja ideiglenesen amit
        //a user begepel a ket szovegmezobe
        private string _ujNev;
        private string _ujEmail;

        //ez a ket tulajdonsag osszekoti a valtozokat a szovegmezovel
        //minden egyes billentyuutesnel lefut a "set"
        //ertesit() szol a ui-nak h frissitsen
        //ez miatt tud deaktivalodni v aktivalodni a gomb gepeles kozben
        public string UjNev
        {
            get => _ujNev;
            set { _ujNev = value; Ertesit(); }
        }

        public string UjEmail
        {
            get => _ujEmail;
            set { _ujEmail = value; Ertesit(); }
        }

        //"mehet" gomb parancsa
        public EgyszeruParancs HozzaadasParancs { get; }

        //konstruktor, ami letrehozza a parancsot
        //EgyszeruParancs(mit csinál, mikor);
        //Hozzaad: ha megnyomjak a gombot
        //LehetHozzaadni: a gomb aktiv -e?
        public HozzaadasNezetModel()
        {
            HozzaadasParancs = new EgyszeruParancs(Hozzaad, LehetHozzaadni);
        }

        //o donti el mikor lehet megnyomni a "mehet" gombot
        //is null or white space - csak ha ures a mezo v szokozoket tartalmaz
        //a felkialtojel megforditja, ezaltal csak akkor lehet hozzaadni ha
        //mind2 mezo kivan toltve, ha vmelyik ures akkor a gomb inaktiv
        //"bool" mert igaz v hamis az erteke
        private bool LehetHozzaadni()
        {
            return !string.IsNullOrWhiteSpace(UjNev) &&
                   !string.IsNullOrWhiteSpace(UjEmail);
        }

        //hozzaadas logika
        private void Hozzaad()
        {
            //elmenti a txt fileba ami benne van
            NevjegySzolgaltatas.Hozzaad(
            //letrehoz egy uj nevjegy objektumot a beirt adatokkal
            new Nevjegy
            {
                Nev = UjNev,
                Email = UjEmail
            });

            MessageBox.Show("Sikeres hozzáadás!", "Információ",
                MessageBoxButton.OK, MessageBoxImage.Information);

            //mezok kiuritese a hozzaadas utan
            UjNev = "";
            UjEmail = "";
        }
    }
}
