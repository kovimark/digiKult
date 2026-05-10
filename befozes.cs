namespace befozes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] uvegek = { 5, 2, 2, 4, 3, 2, 4, 10, 5, 5, 3, 5, 4, 3, 3 };
            int fozottLekvar = 0;
            Console.WriteLine("2.Feladat");
            do
            {
                Console.Write("Mari néni lekvárja (dl): ");
                fozottLekvar = int.Parse(Console.ReadLine());
            } while (fozottLekvar < 0 || fozottLekvar >= 200);

            int legnagyobbUveg = uvegek.Max();
            int legnagyobbIndex = Array.IndexOf(uvegek, legnagyobbUveg) + 1;
            Console.WriteLine($"{legnagyobbUveg}, {legnagyobbIndex}");
            int maxLekvar = uvegek.Sum();
            if (fozottLekvar > maxLekvar)
            {
                Console.WriteLine("Nem lesz elég Üveg!");
            }
            else
            {
                Console.WriteLine("Elég lesz az üveg!");
            }
        }
    }
}