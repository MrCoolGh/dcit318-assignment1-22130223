using System;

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
        {
            Console.WriteLine("Triangle type: Equilateral");
        }
        else if (NearlyEqual(a, b) || NearlyEqual(a, c) || NearlyEqual(b, c))
        {
            Console.WriteLine("Triangle type: Isosceles");
        }
        else
        {
            Console.WriteLine("Triangle type: Scalene");
        }
    }

    static double ReadSide(string ordinal)
    {
        double x;
        while (true)
        {
            Console.Write($"Enter the {ordinal} side length (positive number): ");
            var s = Console.ReadLine();
            if (double.TryParse(s, out x) && x > 0) return x;
            Console.WriteLine("Invalid input. Please enter a positive number.");
        }
    }

    static bool IsValidTriangle(double a, double b, double c)
    {
        return a + b > c && a + c > b && b + c > a;
    }

    static bool NearlyEqual(double x, double y, double eps = 1e-9) => Math.Abs(x - y) < eps;
}
