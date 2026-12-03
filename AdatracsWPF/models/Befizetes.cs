using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdatracsWPF.models
{
    internal class Befizetes
    {
        public Befizetes(int sorszam, string nev, int osszeg)
        {
            Sorszam = sorszam;
            Nev = nev;
            Osszeg = osszeg;
        }

        public Befizetes() { }

        public Befizetes(string sor)
        {
            try
            {
                string[] adatok = sor.Split(';');
                Sorszam = int.Parse(adatok[0]);
                Nev = adatok[1];
                Osszeg = int.Parse(adatok[2]);
            }
            catch (Exception ex)
            {
                throw new Exception("Hiba a példányosítás során\n" + ex.Message, ex);
            }
        }

        public int Sorszam { get; set; }
        public string Nev { get; set; } = "Anonim";

        public int Osszeg { get; set; }
    }
}
