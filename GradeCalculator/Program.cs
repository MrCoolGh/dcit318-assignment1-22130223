using System;

namespace GradeCalculator
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Grade Calculator");

            int grade = ReadGrade();
            string letter = GetLetterGrade(grade);

            Console.WriteLine($"Numerical grade: {grade} => Letter grade: {letter}");
        }

        // Read an integer grade between 0 and 100 from the user with validation
        static int ReadGrade()
        {
            while (true)
            {
                Console.Write("Enter numerical grade (0-100): ");
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Input was empty. Please enter a value.");
                    continue;
                }

                // Allow integer input only
                if (int.TryParse(input.Trim(), out int grade))
                {
                    if (grade >= 0 && grade <= 100)
                        return grade;
                    Console.WriteLine("Grade must be between 0 and 100.");
                    continue;
                }

                Console.WriteLine("Invalid input. Please enter an integer between 0 and 100.");
            }
        }

        // Convert numerical grade to a letter using the assignment scale
        static string GetLetterGrade(int grade)
        {
            if (grade >= 90) return "A";
            if (grade >= 80) return "B";
            if (grade >= 70) return "C";
            if (grade >= 60) return "D";
            return "F";
        }
    }
}
