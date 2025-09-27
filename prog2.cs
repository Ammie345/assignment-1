using System;

namespace flexible
{
    class Program
    {
        static void Main(string[] args)
        {
            int N = 0;
            while (true)
            {
                Console.Write("Enter the number of temperature readings (N > 0): ");
                if (int.TryParse(Console.ReadLine(), out N) && N > 0)
                    break;
                Console.WriteLine("Invalid input. Please enter a positive integer.");
            }

            int[] temps = new int[N];

            for (int i = 0; i < N; i++)
            {
                while (true)
                {
                    Console.Write($"Enter temperature #{i + 1}: ");
                    if (int.TryParse(Console.ReadLine(), out temps[i]))
                        break;
                    Console.WriteLine("Invalid input. Please enter an integer.");
                }
            }

            int min = temps[0];
            int max = temps[0];
            int sum = 0;

            for (int i = 0; i < N; i++)
            {
                if (temps[i] < min) min = temps[i];
                if (temps[i] > max) max = temps[i];
                sum += temps[i];
            }

            double avg = sum / (double)N;
            Console.WriteLine($"\nStatistics:");
            Console.WriteLine($"Minimum Temperature: {min}");
            Console.WriteLine($"Maximum Temperature: {max}");
            Console.WriteLine($"Average Temperature: {avg:F2}");

            Console.WriteLine("\nHistogram:");
            for (int i = 0; i < N; i++)
            {
                Console.Write($"{temps[i],3}: "); // align numbers
                for (int j = 0; j < Math.Abs(temps[i]); j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}