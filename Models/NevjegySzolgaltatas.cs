using System;
using System.Collections.Generic;
using System.IO;
using nevjegykezelo.Models;


//egyetlen hely ahol a txt fajl tenylegesen erintve van
//models nevterbe van
namespace nevjegykezelo.Models
{
    //static mert nem kell belole objektumot letrehozni, kozvetlenul
    //lehet hivni a metodusait, pl amit a hozzaadasnezetmodel.cs-nel
    //hasznaltunk "NevjegySzolgaltatas.Betolt()"
    public static class NevjegySzolgaltatas
    {
        //egy segedfuggveny ami kozvetlen utat ad a txt fele
        //"appdomain.currentdomain.basedirectory" -> megkeresi a mappat ahol a .exe talalhato
        //path.combine(...) -> osszerakja a fajlnevet egy teljes eleresi utta
        //igy: "C:\...\nevjegyek.txt"
        private static string FajlUt()
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "nevjegyek.txt");
        }

        //txt-t beolvassa
        public static List<Nevjegy> Betolt()
        {
            //kulon lista amibe "forog"
            var lista = new List<Nevjegy>();

            //vegigolvassa soronkent a txt-t
            //ebbe "forgassa"
            foreach (var sor in File.ReadAllLines(FajlUt()))
            {
                //feldarabolja
                var d = sor.Split(';');

                //csak akkor, ha 2 reszre bontotta a sort
                //es akk igy kiszuri a hibas sorokat
                if (d.Length == 2)
                {
                    //letrehoz egy nevjegy nevu objektumot
                    //es hozzaadja a listahoz a ket kapott elemet
                    //(nevet es az e-mailt, mint feldarabolt sorok elso es masodik eleme)
                    lista.Add(new Nevjegy { Nev = d[0], Email = d[1] });
                }
            }
            //visszakuldi a kesz listat
            return lista;
        }

        //hozzaadja az uj nevjegy adatokat (sort) a txt vegehez
        public static void Hozzaad(Nevjegy uj)
        {
            //hozzafuzi a txt megszokott formatumaba
            File.AppendAllLines(FajlUt(), new[] { $"{uj.Nev};{uj.Email}" });
        }

        //kitorli a kivalasztott nevjegynek adatait
        public static void Torol(Nevjegy torlendo)
        {
            //beolvassa soronkent a txt-t a "sorok" valt.ba
            var sorok = new List<string>(File.ReadAllLines(FajlUt()));
            //megkeresi es torli a kedvezo sort
            sorok.Remove($"{torlendo.Nev};{torlendo.Email}");
            //visszairja az egesz fajlt a torolt sor nelkul, mert a txt-bol
            //nem lehet csak ugy egy sort kitorolni, hanem az egesz
            //fajlt ujra kell irni mindig
            File.WriteAllLines(FajlUt(), sorok);
        }
        //listabol nem kozvetlen fajlbol kesobb!
    }
}
