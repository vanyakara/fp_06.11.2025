namespace _3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Vuvede x: ");
            double x = double.Parse(Console.ReadLine());
            double result = ExpRecursive(x, 0, 1, 1);
            Console.WriteLine($"e^{x} = " + result);
        }
        static double ExpRecursive(double x,int n, double term, double sum)
        {
            double nextTerm = term * x / (n + 1);
            if (Math.Abs(nextTerm) < 1e-7)
            {
                return sum;
            }
            return ExpRecursive(x, n + 1, nextTerm, sum+nextTerm);
        }
    }
}
