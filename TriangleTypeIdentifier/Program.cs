using System;

namespace TriangleTypeIdentifier
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Triangle Type Identifier");
            double a = ReadSide("first");
            double b = ReadSide("second");
            double c = ReadSide("third");

            if (!IsValidTriangle(a, b, c))
            {
                Console.WriteLine("The given sides do not form a valid triangle.");
                return;
            }

            if (NearlyEqual(a, b) && NearlyEqual(b, c))
                Console.WriteLine("Triangle type: Equilateral");
            else if (NearlyEqual(a, b) || NearlyEqual(a, c) || NearlyEqual(b, c))
                Console.WriteLine("Triangle type: Isosceles");
            else
                Console.WriteLine("Triangle type: Scalene");
        }

        static double ReadSide(string ordinal)
        {
            while (true)
            {
                Console.Write($"Enter the {ordinal} side length (positive number): ");
                string? s = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(s))
                {
                    Console.WriteLine("Input was empty. Please enter a value.");
                    continue;
                }
                if (double.TryParse(s.Trim(), out double x) && x > 0)
                    return x;
                Console.WriteLine("Invalid input. Please enter a positive number (e.g., 3.5).");
            }
        }

        static bool IsValidTriangle(double a, double b, double c) =>
            a + b > c && a + c > b && b + c > a;

        static bool NearlyEqual(double x, double y, double eps = 1e-9) =>
            Math.Abs(x - y) < eps;
    }
}
