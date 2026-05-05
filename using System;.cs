using System;
using System.Collections.Generic;
using System.Linq;

class StatisticsProgram
{
    static void Main(string[] args)
    {
        double[] data = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21, 20, 21, 186, 177, 195, 193, 188, 199, 62, 109, 105, 183, 110 };

        int n = data.Length;
        double[] sorted = (double[])data.Clone();
        Array.Sort(sorted);

        Console.WriteLine("=== PART 1: Statistical Measures ===\n");
        Console.WriteLine($"n = {n}");
        Console.WriteLine($"Data (sorted): {string.Join(", ", sorted)}\n");

        // (i) Mean
        double mean = data.Average();
        Console.WriteLine($"(i)   Mean                = {mean:F4}");

        // (ii) Mode
        var mode = data.GroupBy(x => x)
                       .OrderByDescending(g => g.Count())
                       .ThenBy(g => g.Key)
                       .First();
        Console.WriteLine($"(ii)  Mode                = {mode.Key} (appears {mode.Count()} times)");

        // (iii) Median
        double median = Percentile(sorted, 50);
        Console.WriteLine($"(iii) Median              = {median:F4}");

        // (iv) Variance (population variance)
        double variance = data.Average(x => Math.Pow(x - mean, 2));
        Console.WriteLine($"(iv)  Variance            = {variance:F4}");

        // (v) P20
        double p20 = Percentile(sorted, 20);
        Console.WriteLine($"(v)   P20                 = {p20:F4}");

        // (vi) P50
        double p50 = Percentile(sorted, 50);
        Console.WriteLine($"(vi)  P50                 = {p50:F4}");

        // (vii) First Quartile (Q1 = P25)
        double q1 = Percentile(sorted, 25);
        Console.WriteLine($"(vii) First Quartile (Q1) = {q1:F4}");

        // (viii) Second Quartile (Q2 = P50)
        double q2 = Percentile(sorted, 50);
        Console.WriteLine($"(viii)Second Quartile (Q2)= {q2:F4}");

        // (ix) Third Quartile (Q3 = P75)
        double q3 = Percentile(sorted, 75);
        Console.WriteLine($"(ix)  Third Quartile (Q3) = {q3:F4}");

        // (x) Range
        double range = sorted[n - 1] - sorted[0];
        Console.WriteLine($"(x)   Range               = {range:F4}");

        // (xi) Interquartile Range
        double iqr = q3 - q1;
        Console.WriteLine($"(xi)  Interquartile Range = {iqr:F4}");

        // (xii) Standard Deviation
        double stdDev = Math.Sqrt(variance);
        Console.WriteLine($"(xii) Standard Deviation  = {stdDev:F4}");

        // (xiii) Summation of Divisions (each value divided by mean)
        double sumOfDivisions = data.Sum(x => x / mean);
        Console.WriteLine($"(xiii)Summation of Divs   = {sumOfDivisions:F4}");

        // === PART 2: Outlier Detection using IQR method ===
        Console.WriteLine("\n=== PART 2: Outlier Detection (IQR Method) ===\n");
        double lowerFence = q1 - 1.5 * iqr;
        double upperFence = q3 + 1.5 * iqr;
        Console.WriteLine($"Lower Fence = Q1 - 1.5*IQR = {lowerFence:F4}");
        Console.WriteLine($"Upper Fence = Q3 + 1.5*IQR = {upperFence:F4}\n");

        Console.WriteLine($"{"Number",-10} {"Status",-15}");
        Console.WriteLine(new string('-', 25));
        foreach (double val in data)
        {
            bool isOutlier = val < lowerFence || val > upperFence;
            Console.WriteLine($"{val,-10} {(isOutlier ? "OUTLIER" : "Not Outlier"),-15}");
        }
    }

    // Percentile using linear interpolation (same as Excel's PERCENTILE.INC)
    static double Percentile(double[] sortedData, double percentile)
    {
        double index = (percentile / 100.0) * (sortedData.Length - 1);
        int lower = (int)Math.Floor(index);
        int upper = (int)Math.Ceiling(index);
        if (lower == upper) return sortedData[lower];
        double fraction = index - lower;
        return sortedData[lower] + fraction * (sortedData[upper] - sortedData[lower]);
    }
}