namespace _4
{
    internal class Program
    {
        static void PrintEmptyLinesIterative(int n)
        {
            if (n <= 0)
                return;
            for(int i = 0; i < n; i++)
            {
                Console.WriteLine();
            }
        }
        static void PrintEmptyLinesRecursive(int n)
        {
            if (n <= 0)
                return;
            Console.WriteLine();
            PrintEmptyLinesRecursive(n - 1);
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Iterativno (3 prazni reda): ");
            PrintEmptyLinesIterative(3);
            Console.WriteLine("---");
            Console.WriteLine("Recursivno (3 prazni reda): ");
            PrintEmptyLinesRecursive(3);

            PrintEmptyLinesIterative(0);
            PrintEmptyLinesRecursive(-5);
        }
    }
}
