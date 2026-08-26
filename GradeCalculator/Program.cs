using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Grade Calculator");
        int grade;
        while (true)
        {
            Console.Write("Enter numerical grade (0-100): ");
            var input = Console.ReadLine();
            if (int.TryParse(input, out grade) && grade >= 0 && grade <= 100)
                break;
            Console.WriteLine("Invalid input. Please enter an integer between 0 and 100.");
        }

        string letter;
        if (grade >= 90) letter = "A";
        else if (grade >= 80) letter = "B";
        else if (grade >= 70) letter = "C";
        else if (grade >= 60) letter = "D";
        else letter = "F";

        Console.WriteLine($"Numerical grade: {grade} => Letter grade: {letter}");
    }
}
