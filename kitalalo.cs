using System;

namespace kitalalo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] szavak = [
                "fuvola", "csirke", "adatok", "asztal", "fogoly", "bicska","farkas", "almafa", "babona", "gerinc", "dervis", "bagoly", "ecetes", "angyal", "boglya"];

            Random rnd = new Random();
            string rejtettSzo = szavak[rnd.Next(szavak.Length)];

            int tippekSzama = 0;
            bool kitalalva = false;

            while (!kitalalva)
            {
                Console.Write("Kérem a tippet: ");
                string? tipp = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(tipp))
                {
                    continue;
                }

                if (tipp == "stop")
                {
                    break;
                }

                tippekSzama++;

                string eredmeny = "";
                for (int i = 0; i < 6; i++)
                {                    
                    if (tipp[i] == rejtettSzo[i])
                    {
                        eredmeny += tipp[i];
                    }
                    else
                    {
                        eredmeny += ".";
                    }
                }

                Console.WriteLine($"Az eredmény: {eredmeny}");

                // Ellenőrizzük, hogy sikerült-e kitalálni
                if (eredmeny == rejtettSzo)
                {
                    kitalalva = true;
                }
            }

            // 4. A játék végén a tippek számának kiírása (ha nem stop-pal lépett ki)
            if (kitalalva)
            {
                Console.WriteLine($"{tippekSzama} tippeléssel sikerült kitalálni.");
            }
        }
    }
}
