using SalaryCalculator;

namespace exercise3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Enter Employee Name: ");
                string name = Console.ReadLine() ?? "";

                Console.Write("Enter Basic Salary: ");
                double basic = double.Parse(Console.ReadLine() ?? "0");

                double net = SalaryCalculatorLib.CalculateNetSalary(basic);

                Console.WriteLine("\n----- Salary Details -----");
                Console.WriteLine($"Employee: {name}");
                Console.WriteLine($"Basic: {basic}");
                Console.WriteLine($"Net Salary: {net:F2}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
