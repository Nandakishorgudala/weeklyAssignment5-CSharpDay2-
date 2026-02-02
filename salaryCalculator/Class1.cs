using System;

//public static double CalculateNetSalary(double basicSalary)
//``` :contentReference[oaicite: 5]{ index = 5}
//Also do basic exception handling in library.

//### Library Code (SalaryCalculator project)
//**File:** `SalaryCalculator.cs`
//```csharp

using System;

namespace SalaryCalculator
{
    public static class SalaryCalculatorLib
    {
        public static double CalculateNetSalary(double basicSalary)
        {
            try
            {
                if (basicSalary <= 0)
                    throw new ArgumentException("Basic salary must be greater than 0.");

                double hra = 0.20 * basicSalary;
                double da = 0.10 * basicSalary;

                double pf = 0.0;
                if (basicSalary >= 15000)
                    pf = 0.12 * basicSalary;

                double gross = basicSalary + hra + da;
                double net = gross - pf;

                return net;
            }
            catch (Exception ex)
            {
                // Re-throw with meaningful message
                throw new Exception("Error in salary calculation: " + ex.Message);
            }
        }
    }
}
