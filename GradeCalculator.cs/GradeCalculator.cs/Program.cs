using System;

namespace DCIT318_Assignment1
{
    class GradeCalculator
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Grade Calculator ===");
            Console.Write("Enter the numerical grade (0-100): ");

            string input = Console.ReadLine();
            int grade;

            // Validate input
            if (!int.TryParse(input, out grade) || grade < 0 || grade > 100)
            {
                Console.WriteLine("Invalid input. Please enter an integer between 0 and 100.");
                return;
            }

            // Determine letter grade
            string letter;
            if (grade >= 90)
                letter = "A";
            else if (grade >= 80)
                letter = "B";
            else if (grade >= 70)
                letter = "C";
            else if (grade >= 60)
                letter = "D";
            else
                letter = "F";

            // Output result
            Console.WriteLine($"Numerical Grade: {grade}");
            Console.WriteLine($"Letter Grade: {letter}");
        }
    }
}
