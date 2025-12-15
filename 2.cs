namespace _2
{
    internal class Program
    {
        static void PrintForward(int n)
        {
            if (n == 0)
                return;
            PrintForward(n - 1);
            Console.Write(n + " ");
        }
        static void PrintBackward(int n)
        {
            if (n == 0)
                return;
            Console.Write(n + " ");
            PrintBackward(n - 1);
        }
        static void Main(string[] args)
        {
            Console.Write("Vuvedete n: ");
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine("Chislata v prav red: ");
            PrintForward(n);
            Console.WriteLine();

            Console.WriteLine("Chislata v obraten red: ");
            PrintBackward(n);
        }
    }
}
