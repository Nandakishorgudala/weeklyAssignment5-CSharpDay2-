namespace exercise4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Customer Id: ");
            string cid = Console.ReadLine() ?? "";

            Console.Write("Customer Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Address: ");
            string addr = Console.ReadLine() ?? "";

            Console.Write("Phone Number: ");
            string phone = Console.ReadLine() ?? "";

            Console.Write("Email Id: ");
            string email = Console.ReadLine() ?? "";

            Console.Write("Type (Industrial/Business/Domestic/Agricultural): ");
            string type = (Console.ReadLine() ?? "").Trim();

            Console.Write("Previous Reading: ");
            int prev = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Current Reading: ");
            int curr = int.Parse(Console.ReadLine() ?? "0");

            if (curr < prev)
            {
                Console.WriteLine("Invalid readings: current reading cannot be less than previous.");
                return;
            }

            int units = curr - prev;

            double energyCharge = CalculateSlabCharge(units);
            double meterRent = GetMeterRent(type);

            double total = energyCharge + meterRent;

            PrintBill(cid, name, addr, phone, email, type, prev, curr, units, energyCharge, meterRent, total);

        }

        static double CalculateSlabCharge(int units)
        {
            double charge = 0;

            // First 100
            int u1 = Math.Min(units, 100);
            charge += u1 * 1.5;
            units -= u1;

            // Next 150 (101-250)
            int u2 = Math.Min(units, 150);
            charge += u2 * 2.5;
            units -= u2;

            // Next 300 (251-550)
            int u3 = Math.Min(units, 300);
            charge += u3 * 4.5;
            units -= u3;

            // Remaining: interpret as
            // 551-1000 at 4.5, >1000 at 7.5 (since doc explicitly says "Above 1000")
            // We already covered up to 550. So next 450 units (551-1000) at 4.5:
            int u4 = Math.Min(units, 450);
            charge += u4 * 4.5;
            units -= u4;

            // Above 1000:
            if (units > 0)
                charge += units * 7.5;

            return charge;
        }

        static double GetMeterRent(string type)
        {
            string t = type.ToLower();

            if (t == "industrial") return 2500;
            if (t == "business") return 1500;
            if (t == "domestic") return 1000;
            if (t == "agricultural") return 0;

            // If invalid category, still allow with 0 but warn:
            return 0;
        }

        static void PrintBill(
        string cid, string name, string addr, string phone, string email, string type,
        int prev, int curr, int units, double energyCharge, double meterRent, double total)
        {
            string line = new string('-', 74);

            Console.WriteLine();
            Console.WriteLine("+" + line + "+");
            Console.WriteLine("|" + Center("ELECTRICITY BILL", 74) + "|");
            Console.WriteLine("+" + line + "+");

            Console.WriteLine("| Customer Id      : " + PadRight(cid, 54) + " |");
            Console.WriteLine("| Customer Name    : " + PadRight(name, 54) + " |");
            Console.WriteLine("| Address          : " + PadRight(addr, 54) + " |");
            Console.WriteLine("| Phone            : " + PadRight(phone, 54) + " |");
            Console.WriteLine("| Email            : " + PadRight(email, 54) + " |");
            Console.WriteLine("| Connection Type  : " + PadRight(type, 54) + " |");
            Console.WriteLine("+" + line + "+");

            Console.WriteLine("| Prev Reading     : " + PadRight(prev.ToString(), 54) + " |");
            Console.WriteLine("| Curr Reading     : " + PadRight(curr.ToString(), 54) + " |");
            Console.WriteLine("| Units Consumed   : " + PadRight(units.ToString(), 54) + " |");
            Console.WriteLine("+" + line + "+");

            Console.WriteLine("| Energy Charges   : " + PadRight(energyCharge.ToString("F2"), 54) + " |");
            Console.WriteLine("| Meter Rent       : " + PadRight(meterRent.ToString("F2"), 54) + " |");
            Console.WriteLine("+" + line + "+");
            Console.WriteLine("| TOTAL AMOUNT     : " + PadRight(total.ToString("F2"), 54) + " |");
            Console.WriteLine("+" + line + "+");
        }

        static string PadRight(string s, int totalWidth)
        {
            if (s.Length >= totalWidth) return s.Substring(0, totalWidth);
            return s + new string(' ', totalWidth - s.Length);
        }

        static string Center(string s, int width)
        {
            if (s.Length >= width) return s.Substring(0, width);
            int left = (width - s.Length) / 2;
            int right = width - s.Length - left;
            return new string(' ', left) + s + new string(' ', right);
        }


    }
}
