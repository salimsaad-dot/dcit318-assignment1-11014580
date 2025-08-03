using System;

namespace DCIT318_Assignment1
{
    class TriangleTypeIdentifier
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Triangle Type Identifier ===");

            // Input three side lengths
            Console.Write("Enter length of side A: ");
            string aInput = Console.ReadLine();

            Console.Write("Enter length of side B: ");
            string bInput = Console.ReadLine();

            Console.Write("Enter length of side C: ");
            string cInput = Console.ReadLine();

            double a, b, c;

            // Validate input
            if (!double.TryParse(aInput, out a) ||
                !double.TryParse(bInput, out b) ||
                !double.TryParse(cInput, out c) ||
                a <= 0 || b <= 0 || c <= 0)
            {
                Console.WriteLine("Invalid input. Please enter positive numeric values for all sides.");
                return;
            }

            // Check triangle inequality
            if (a + b <= c || a + c <= b || b + c <= a)
            {
                Console.WriteLine("The values entered do not form a valid triangle.");
                return;
            }

            // Determine type of triangle
            string triangleType;

            if (a == b && b == c)
                triangleType = "Equilateral";
            else if (a == b || b == c || a == c)
                triangleType = "Isosceles";
            else
                triangleType = "Scalene";

            // Output result
            Console.WriteLine($"Triangle Type: {triangleType}");
        }
    }
}
