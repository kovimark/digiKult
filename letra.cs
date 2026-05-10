namespace letra
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] dobasok = [3, 1, 1, 2, 1, 5, 5, 4, 4, 4, 1, 2, 3, 6, 4, 6, 1, 4];
            int pozicio = 0;
            List<int> utvonal = new List<int>();
            int letraraLepett = 0;

            foreach (int dobas in dobasok)
            {
                pozicio += dobas;
                if (pozicio % 10 == 0)
                {
                    pozicio -= 3;
                    letraraLepett++;
                }
                utvonal.Add(pozicio);
            }

            Console.WriteLine("2.Feladat");
            Console.WriteLine(string.Join(" ", utvonal));

            Console.WriteLine("3.Feladat");
            Console.WriteLine($"A játék során {letraraLepett} alkalommal lépett létrára.");

            Console.WriteLine("4.feladat");
            if (pozicio >= 45)
            {
                Console.WriteLine("A játékot befejezte.");
            }
            else
            {
                Console.WriteLine($"A játékot abbahagyta.");
            }
        }
    }
}
