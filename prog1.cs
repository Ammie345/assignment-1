using System;

namespace variable
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Invalid input: Name cannot be empty.");
                return;
            }
            name = name.Trim();

            Console.Write("Enter your age: ");
            string ageText = Console.ReadLine();
            bool isValidAge = int.TryParse(ageText, out int age);
            if (!isValidAge || age <= 0 || age > 120)
            {
                Console.WriteLine("Invalid input: Age must be a positive number less than 120.");
                return;
            }

            Console.Write("Enter your city: ");
            string city = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(city))
            {
                Console.WriteLine("Invalid input: City cannot be empty.");
                return;
            }
            city = city.Trim();

            Console.WriteLine("\n--- Profile Summary ---");
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"City: {city}");

            Console.WriteLine($"Hello {name}, welcome from {city}!");
        }
    }
}