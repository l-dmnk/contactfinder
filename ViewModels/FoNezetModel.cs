namespace nevjegykezelo.ViewModels
{
    //fo view model, o koti ossze az osszes tobbi nezetet
    //mainwindow xaml ezt latja kozvetlenul
    public class FoNezetModel : AlapNezetModel
    {
        //tarolja h eppen melyik nezet van megjelenitve
        //object a tipusa mert barmely nezetet tarolhatja a 3 kozul
        //ertesit() itt is jelzi az uinak h valtani kell
        private object _aktualis;
        public object Aktualis
        {
            get => _aktualis;
            set { _aktualis = value; Ertesit(); }
        }

        //harom tulajdonsag ami tarolja a 3 nezet view modeljet
        //csak get van rajtuk mert nem valtoznak
        public ListaNezetModel Lista { get; }
        public HozzaadasNezetModel Hozzaadas { get; }
        public TorlesNezetModel Torles { get; }

        public EgyszeruParancs ListaLap { get; }
        public EgyszeruParancs HozzaadasLap { get; }
        public EgyszeruParancs TorlesLap { get; }

        public FoNezetModel()
        {
            Lista = new ListaNezetModel();
            Hozzaadas = new HozzaadasNezetModel();
            Torles = new TorlesNezetModel();

            ListaLap = new EgyszeruParancs(() => Aktualis = Lista);
            HozzaadasLap = new EgyszeruParancs(() => Aktualis = Hozzaadas);
            TorlesLap = new EgyszeruParancs(() => Aktualis = Torles);

            Aktualis = Lista;
        }
    }
}
