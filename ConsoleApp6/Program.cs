using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace ConsoleApp6
{
    internal class Program
    {
        static List<Kolcsonzes> kolcsonzesek = new List<Kolcsonzes>();

        static void Main(string[] args)
        {
            Beolvasas();

            Console.WriteLine($"Kölcsönzések száma: {kolcsonzesek.Count}");

            
            var legdragabb = kolcsonzesek
                .OrderByDescending(k => k.TeljesDij())
                .First();

            Console.WriteLine($"\nLegdrágább kölcsönzés:");
            Console.WriteLine($"{legdragabb.Ugyfel} - {legdragabb.AutoMarka} {legdragabb.AutoModell} - {legdragabb.TeljesDij()} Ft");

            
            var legnepszerubbMarka = kolcsonzesek
                .GroupBy(k => k.AutoMarka)
                .OrderByDescending(g => g.Count())
                .First();

            Console.WriteLine($"\nLegnépszerűbb márka: {legnepszerubbMarka.Key} ({legnepszerubbMarka.Count()} db)");

           
            var legtobbUgyfel = kolcsonzesek
                .GroupBy(k => k.Ugyfel)
                .OrderByDescending(g => g.Count())
                .First();

            Console.WriteLine($"\nLegtöbb autót kölcsönözte: {legtobbUgyfel.Key} ({legtobbUgyfel.Count()} db)");

           
            double atlagIdotartam = kolcsonzesek
                .Average(k => k.IdotartamNapokban());

            Console.WriteLine($"\nÁtlagos időtartam: {atlagIdotartam:F2} nap");

           
            int osszesBevetel = kolcsonzesek
                .Sum(k => k.TeljesDij());

            Console.WriteLine($"\nÖsszes bevétel: {osszesBevetel} Ft");

            
            int december2025 = kolcsonzesek
                .Count(k => k.Mettol.Year == 2025 && k.Mettol.Month == 12);

            Console.WriteLine($"\n2025 decemberi kölcsönzések száma: {december2025} db");

            
            Console.Write("\nAdj meg egy ügyfél nevet: ");
            string nev = Console.ReadLine();

            var ugyfelKolcsonzesek = kolcsonzesek
                .Where(k => k.Ugyfel.Equals(nev, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (ugyfelKolcsonzesek.Any())
            {
                Console.WriteLine($"\n{nev} kölcsönzései:");

                foreach (var k in ugyfelKolcsonzesek)
                {
                    Console.WriteLine($"{k.AutoMarka} {k.AutoModell} | {k.IdotartamNapokban()} nap | {k.TeljesDij()} Ft");
                }

                // Mentés fájlba
                string fajlNev = $"{nev}_kolcsonzesei.csv";

                using (StreamWriter sw = new StreamWriter(fajlNev))
                {
                    sw.WriteLine("Automarka;Automodell;IdotartamNapokban;TeljesDij");

                    foreach (var k in ugyfelKolcsonzesek)
                    {
                        sw.WriteLine($"{k.AutoMarka};{k.AutoModell};{k.IdotartamNapokban()};{k.TeljesDij()}");
                    }
                }

                Console.WriteLine("\nMentés kész.");
            }
            else
            {
                Console.WriteLine("Nincs ilyen ügyfél.");
            }

            Console.ReadLine();
        }

        static void Beolvasas()
        {
            var sorok = File.ReadAllLines("kolcsonzesek.csv");

            foreach (var sor in sorok.Skip(1))
            {
                var adatok = sor.Replace("\"", "").Split(';');

                kolcsonzesek.Add(new Kolcsonzes(
                    int.Parse(adatok[0]),
                    adatok[1],
                    adatok[3],
                    adatok[4],
                    int.Parse(adatok[5]),
                    DateTime.Parse(adatok[6]),
                    DateTime.Parse(adatok[7])
                ));
            }
        }
    }

    internal class Kolcsonzes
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