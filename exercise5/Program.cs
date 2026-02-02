namespace exercise5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter John's weight (kg): ");
            int w = int.Parse(Console.ReadLine() ?? "0");

            if (w < 0 || w > 120)
            {
                Console.WriteLine("Invalid Input");
                return;
            }

            if (w <= 48) Console.WriteLine("light fly");
            else if (w <= 51) Console.WriteLine("fly");
            else if (w <= 54) Console.WriteLine("bantam");
            else if (w <= 57) Console.WriteLine("feather");
            else if (w <= 60) Console.WriteLine("light");
            else if (w <= 64) Console.WriteLine("light welter");
            else if (w <= 69) Console.WriteLine("welter");
            else if (w <= 75) Console.WriteLine("light middle");
            else if (w <= 81) Console.WriteLine("middle");
            else if (w <= 91) Console.WriteLine("light heavy");
            else Console.WriteLine("heavy");
        }
    }
}
