namespace exercise2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Circle A details:");
            Console.Write("xa: ");
            double xa = double.Parse(Console.ReadLine() ?? "0");

            Console.Write("ya: ");
            double ya = double.Parse(Console.ReadLine() ?? "0");

            Console.Write("ra: ");
            double ra = double.Parse(Console.ReadLine() ?? "0");

            Console.WriteLine("\nEnter Circle B details:");
            Console.Write("xb: ");
            double xb = double.Parse(Console.ReadLine() ?? "0");

            Console.Write("yb: ");
            double yb = double.Parse(Console.ReadLine() ?? "0");

            Console.Write("rb: ");
            double rb = double.Parse(Console.ReadLine() ?? "0");

            // squared distance between centers
            double dx = xa - xb;
            double dy = ya - yb;
            double d2 = dx * dx + dy * dy;

            double sum = ra + rb;
            double diff = Math.Abs(ra - rb);

            double sum2 = sum * sum;
            double diff2 = diff * diff;

            // B is in A  => d + rb < ra  (strictly inside)
            if (ra > rb && d2 < (ra - rb) * (ra - rb))
            {
                Console.WriteLine("B is in A");
            }
            // A is in B  => d + ra < rb
            else if (rb > ra && d2 < (rb - ra) * (rb - ra))
            {
                Console.WriteLine("A is in B");
            }
            // intersect or touch (external / internal tangency included)
            else if (d2 <= sum2 && d2 >= diff2)
            {
                Console.WriteLine("A and B intersect");
            }
            else
            {
                Console.WriteLine("A and B do not intersect");
            }




        }
    }
}
