using System;

namespace UnitConverterPro
{
    class Program
    {
        static void Main(string[] args)
        {
            string lastChoice = null;

            while (true)
            {
                ShowMenu(lastChoice);
                string input = Console.ReadLine();

                if (string.IsNullOrEmpty(input) && !string.IsNullOrEmpty(lastChoice))
                    input = lastChoice;

                if (input == "5") // Exit
                {
                    Console.WriteLine("Goodbye!");
                    break;
                }

                bool success = false;

                switch (input)
                {
                    case "1":
                        success = KilometersToMiles();
                        break;
                    case "2":
                        success = KilogramsToPounds();
                        break;
                    case "3":
                        success = CelsiusToFahrenheit();
                        break;
                    case "4":
                        success = MetersToFeet();
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }

                if (success)
                    lastChoice = input;
            }
        }

        static void ShowMenu(string lastChoice)
        {
            Console.WriteLine("\n=== Unit Converter Pro ===");
            Console.WriteLine("1. Kilometers → Miles");
            Console.WriteLine("2. Kilograms → Pounds");
            Console.WriteLine("3. Celsius → Fahrenheit");
            Console.WriteLine("4. Meters → Feet");
            Console.WriteLine("5. Exit");

            if (!string.IsNullOrEmpty(lastChoice))
                Console.Write($"[Enter] to repeat last choice ({lastChoice}): ");
        }

        static double ReadDouble(string prompt)
        {
            double result;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (double.TryParse(input, out result))
                    return result;
                Console.WriteLine("Invalid number, try again.");
            }
        }

        static bool KilometersToMiles()
        {
            double km = ReadDouble("Enter kilometers: ");
            Console.WriteLine($"{km} km = {km * 0.621371:F2} miles");
            return true;
        }

        static bool KilogramsToPounds()
        {
            double kg = ReadDouble("Enter kilograms: ");
            Console.WriteLine($"{kg} kg = {kg * 2.20462:F2} pounds");
            return true;
        }

        static bool CelsiusToFahrenheit()
        {
            double c = ReadDouble("Enter Celsius: ");
            Console.WriteLine($"{c} °C = {(c * 9 / 5 + 32):F2} °F");
            return true;
        }

        static bool MetersToFeet()
        {
            double m = ReadDouble("Enter meters: ");
            Console.WriteLine($"{m} m = {m * 3.28084:F2} ft");
            return true;
        }
    }
}