using System;

namespace TicketPriceCalculator
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Ticket Price Calculator");

            int age = ReadAge();

            const int fullPrice = 10;
            const int discounted = 7;

            int price = (age >= 65 || age <= 12) ? discounted : fullPrice;

            Console.WriteLine($"Age: {age} => Ticket price: GHC{price}");
        }

        static int ReadAge()
        {
            while (true)
            {
                Console.Write("Enter your age: ");
                string? input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Input was empty. Please enter a value.");
                    continue;
                }

                if (int.TryParse(input.Trim(), out int age) && age >= 0)
                    return age;

                Console.WriteLine("Invalid input. Please enter a non-negative integer for age.");
            }
        }
    }
}
