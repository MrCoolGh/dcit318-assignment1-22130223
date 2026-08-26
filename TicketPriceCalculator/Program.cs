using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Ticket Price Calculator");
        int age;
        while (true)
        {
            Console.Write("Enter your age: ");
            var input = Console.ReadLine();
            if (int.TryParse(input, out age) && age >= 0)
                break;
            Console.WriteLine("Invalid input. Please enter a non-negative integer.");
        }

        const int fullPrice = 10;
        const int discounted = 7;

        int price = (age >= 65 || age <= 12) ? discounted : fullPrice;

        Console.WriteLine($"Age: {age} => Ticket price: GHC{price}");
    }
}
