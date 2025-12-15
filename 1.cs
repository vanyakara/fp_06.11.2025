namespace fp_06._11._2025
{
    internal class Program
    {
        static int SumNumbers(int n)
        {
            if (n == 1)
            {
                return 1;
            }
            return n + SumNumbers(n - 1);
        }
        static void Main(string[] args)
        {
            Console.Write("Vuvedi n: ");
            int n = int.Parse(Console.ReadLine());
            int sum = SumNumbers(n);
            Console.WriteLine($"Suma na {n} estestveni chisla e: " + sum);
        }
    }
}
