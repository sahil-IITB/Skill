using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    // Method to calculate minimum reading
    static double CalculateMinimum(List<double> readings)
    {
        return readings.Min();
    }

    // Method to calculate maximum reading
    static double CalculateMaximum(List<double> readings)
    {
        return readings.Max();
    }

    // Method to calculate average reading
    static double CalculateAverage(List<double> readings)
    {
        return readings.Average();
    }

    static void Main()
    {
        List<double> readings = new List<double>();

        Console.WriteLine("Enter number of meter readings:");
        int n = Convert.ToInt32(Console.ReadLine());

        // Accept multiple meter readings
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Enter reading {i + 1}: ");
            double reading = Convert.ToDouble(Console.ReadLine());

            readings.Add(reading);
        }

        // Calculate minimum, maximum and average
        Console.WriteLine("\n--- Meter Reading Analysis ---");

        Console.WriteLine($"Minimum Reading: {CalculateMinimum(readings)}");
        Console.WriteLine($"Maximum Reading: {CalculateMaximum(readings)}");
        Console.WriteLine($"Average Reading: {CalculateAverage(readings)}");

        // Filter readings greater than 100
        Console.WriteLine("\nReadings Greater Than 100:");

        foreach (double reading in readings.Where(r => r > 100))
        {
            Console.Write($"{reading}\t");
        }

        // Sort readings in ascending order
        Console.WriteLine("\n\nReadings in Ascending Order:");

        foreach (double reading in readings.OrderBy(r => r))
        {
            Console.Write($"{reading}\t");
        }

        Console.WriteLine();
    }
}