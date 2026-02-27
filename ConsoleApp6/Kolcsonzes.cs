using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class kolcsonzes
    {
        class Kolcsonzes
        {
            public Kolcsonzes(int kolcsonzesSzama, string ugyfel, string autoMarka, string autoModell, int napiDij, DateTime mettol, DateTime meddig)
            {
                KolcsonzesSzama = kolcsonzesSzama;
                Ugyfel = ugyfel;
                AutoMarka = autoMarka;
                AutoModell = autoModell;
                NapiDij = napiDij;
                Mettol = mettol;
                Meddig = meddig;
            }

            public int KolcsonzesSzama { get; set; }
            public string Ugyfel { get; set; }
            public string AutoMarka { get; set; }
            public string AutoModell { get; set; }
            public int NapiDij { get; set; }
            public DateTime Mettol { get; set; }
            public DateTime Meddig { get; set; }

            public int IdotartamNapokban()
            {
                return (Meddig - Mettol).Days + 1;
            }

            public int TeljesDij()
            {
                return IdotartamNapokban() * NapiDij;
            }
        }

        

        
    } 
}
