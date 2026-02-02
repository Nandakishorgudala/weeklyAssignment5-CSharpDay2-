namespace exercise1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter N (matches): ");
            int n = int.Parse(Console.ReadLine() ?? "0");

            if (n <= 0)
            {
                Console.WriteLine("N must be >= 1");
                return;
            }

            long term = 0;           // a1 = 0
            long diff = 0;           // current increment to add
            long tri = 0;            // triangular number counter

            for (int i = 1; i <= n; i++)
            {
                // Print current term
                Console.Write(term);
                if (i < n) Console.Write(", ");

                // Prepare next term:
                // diff = 6 * T(i) where T(i) = 1 + 2 + ... + i
                tri += i;
                diff = 6 * tri;
                term += diff;
            }

            Console.WriteLine();
        }
    }
}
