using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        double[] data = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179,
                          83, 21, 20, 21, 186, 177, 195, 193, 188, 199,
                          62, 109, 105, 183, 110 };

        Array.Sort(data);
        int n = data.Length;

        double mean = data.Average();

        double median = (n % 2 == 0) ?
            (data[n / 2 - 1] + data[n / 2]) / 2 :
            data[n / 2];

        var modeGroup = data.GroupBy(x => x)
                            .OrderByDescending(g => g.Count())
                            .First();
        double mode = modeGroup.Key;

        double variance = data.Select(x => Math.Pow(x - mean, 2)).Average();

        double stdDev = Math.Sqrt(variance);

        double range = data.Max() - data.Min();

        double Percentile(double[] arr, double p)
        {
            double index = (p / 100.0) * (arr.Length - 1);
            int lower = (int)Math.Floor(index);
            int upper = (int)Math.Ceiling(index);
            return arr[lower] + (arr[upper] - arr[lower]) * (index - lower);
        }

        double P20 = Percentile(data, 20);
        double P50 = Percentile(data, 50);

        double Q1 = Percentile(data, 25);
        double Q2 = Percentile(data, 50);
        double Q3 = Percentile(data, 75);

        double IQR = Q3 - Q1;

        double sumDev = data.Sum(x => x - mean);

        Console.WriteLine("===== Statistics =====");
        Console.WriteLine($"Mean: {mean}");
        Console.WriteLine($"Median: {median}");
        Console.WriteLine($"Mode: {mode}");
        Console.WriteLine($"Variance: {variance}");
        Console.WriteLine($"Standard Deviation: {stdDev}");
        Console.WriteLine($"Range: {range}");
        Console.WriteLine($"P20: {P20}");
        Console.WriteLine($"P50: {P50}");
        Console.WriteLine($"Q1: {Q1}");
        Console.WriteLine($"Q2: {Q2}");
        Console.WriteLine($"Q3: {Q3}");
        Console.WriteLine($"IQR: {IQR}");
        Console.WriteLine($"Sum of Deviations: {sumDev}");

        double lowerBound = Q1 - 1.5 * IQR;
        double upperBound = Q3 + 1.5 * IQR;

        Console.WriteLine("\n===== Outliers =====");
        Console.WriteLine($"Lower Bound: {lowerBound}");
        Console.WriteLine($"Upper Bound: {upperBound}");

        bool found = false;

        foreach (var x in data)
        {
            if (x < lowerBound || x > upperBound)
            {
                Console.WriteLine($"{x} is an Outlier");
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("No Outliers found");
        }
    }
}
