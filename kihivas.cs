using System;

namespace kihivas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. feladat
            Console.WriteLine("1. feladat");
            Console.Write("Adja meg az aktivitását: ");
            string? aktivitas = Console.ReadLine();

            // 2. feladat
            Console.WriteLine("2. feladat");
            int elertTavolsag = 0;
            bool uszas = false;
            bool gyaloglas = false;
            bool futas = false;
            bool kerekparozas = false;

            if (!string.IsNullOrEmpty(aktivitas))
            {
                foreach (char c in aktivitas)
                {
                    switch (c)
                    {
                        case 'U':
                            elertTavolsag += 1;
                            uszas = true;
                            break;
                        case 'G':
                            elertTavolsag += 1;
                            gyaloglas = true;
                            break;
                        case 'F':
                            elertTavolsag += 2;
                            futas = true;
                            break;
                        case 'K':
                            elertTavolsag += 10;
                            kerekparozas = true;
                            break;
                    }
                }
            }

            Console.WriteLine($"Az elért távolság: {elertTavolsag} km.");

            // 3. feladat
            Console.WriteLine("3. feladat");
            int jutalom = 0;
            if (uszas && gyaloglas && futas && kerekparozas)
            {
                jutalom = 10;
                Console.WriteLine("Bravó! Jutalma még 10 km.");
            }
            else
            {
                Console.WriteLine("Nem jár jutalom.");
            }

            // 4. feladat
            Console.WriteLine("4. feladat");
            int vegsoEredmeny = elertTavolsag + jutalom;
            string uzenet = vegsoEredmeny >= 40 ? "Gratulálok, kihívás teljesítve!" : "Legközelebb sikerül!";
            Console.WriteLine($"Eredménye: {vegsoEredmeny} km. {uzenet}");
        }
    }
}
