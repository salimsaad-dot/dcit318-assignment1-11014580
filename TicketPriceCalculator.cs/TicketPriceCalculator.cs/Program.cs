using System;

namespace DCIT318_Assignment1
{
    class TicketPriceCalculator
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Ticket Price Calculator ===");
            Console.Write("Enter customer's age: ");

            string input = Console.ReadLine();
            int age;

            // Validate input
            if (!int.TryParse(input, out age) || age < 0)
            {
                Console.WriteLine("Invalid input. Please enter a valid non-negative age.");
                return;
            }

            // Determine ticket price
            double price;
            if (age <= 12 || age >= 65)
                price = 7.00;
            else
                price = 10.00;

            // Output result
            Console.WriteLine($"Customer Age: {age}");
            Console.WriteLine($"Ticket Price: GHC {price:F2}");
        }
    }
}
