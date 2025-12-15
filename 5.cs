namespace _5
{
    internal class Program
    {
        static void Print1TON(int n)
        {
            if (n > 1)
            {
                Print1TON(n - 1);
            }
            Console.Write(n+" ");
            return;
        }
        static void PrintNTO1(int n)
        {
            Console.Write(n+" ");
            if (n > 1)
            {
                PrintNTO1(n - 1);
            }
            return;
        }
        static void Main(string[] args)
        {
            Console.Write("Vuvedete n: ");
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine("Chislata v prav red: ");
            Print1TON(n);

            Console.WriteLine();

            Console.WriteLine("Chislata v obraten red: ");
            PrintNTO1(n);
        }
    }
}
