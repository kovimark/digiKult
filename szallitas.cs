using System;
using System.Collections.Generic;
using System.Linq;

namespace szallitas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] csomagok = { 16, 8, 9, 4, 3, 2, 4, 7, 7, 12, 3, 5, 4, 3, 2 };

            Console.WriteLine("2. feladat");
            int ossztomeg = csomagok.Sum();
            Console.WriteLine($"A targyak tomegenek osszege: {ossztomeg} kg");

            Console.WriteLine("3. feladat");
            List<int> dobozok = new List<int>();
            int aktualis_doboz = 0;

            foreach (int tomeg in csomagok)
            {
                if (aktualis_doboz + tomeg <= 20)
                {
                    aktualis_doboz += tomeg;
                }
                else
                {
                    dobozok.Add(aktualis_doboz);
                    aktualis_doboz = tomeg;
                }
            }

            dobozok.Add(aktualis_doboz);

            Console.WriteLine("A dobozok tartalmanak tomege (kg): " + string.Join(" ", dobozok));
            Console.WriteLine($"A szukseges dobozok szama: {dobozok.Count}");
        }
    }
}
