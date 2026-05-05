using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace probability
{
    internal class Program
    {
        static void Main(string[] args)
        {
 


            // 1. طلب إدخال البيانات من المستخدم
            Console.WriteLine("Please enter the numbers separated by spaces or commas:");
            Console.WriteLine("(Example: 115 182 191 31 ...)");
            string input = Console.ReadLine();

            // تحويل النص الذي أدخله المستخدم إلى مصفوفة أرقام
            char[] separators = new char[] { ' ', ',' };
            string[] tokens = input.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            if (tokens.Length == 0)
            {
                Console.WriteLine("No numbers were entered. Press any key to exit...");
                Console.ReadKey();
                return;
            }

            double[] data = new double[tokens.Length];
            for (int i = 0; i < tokens.Length; i++)
            {
                if (!double.TryParse(tokens[i], out data[i]))
                {
                    Console.WriteLine($"Error: '{tokens[i]}' is not a valid number. Press any key to exit...");
                    Console.ReadKey();
                    return;
                }
            }

            int n = data.Length;
            Console.WriteLine($"\n[ Successfully loaded {n} numbers ]\n");

            // 2. ترتيب البيانات
            double[] sortedData = (double[])data.Clone();
            Array.Sort(sortedData);

            // (i) Mean
            double mean = data.Average();

            // (ii) Mode
            var groups = data.GroupBy(v => v);
            int maxCount = groups.Max(g => g.Count());
            var modes = groups.Where(g => g.Count() == maxCount).Select(g => g.Key).ToList();
            string modeStr = string.Join(", ", modes);

            // (iii) Median
            double median = GetPercentile(sortedData, 50);

            // (iv) Variance (Sample Variance)
            double sumOfSquares = data.Sum(x => Math.Pow(x - mean, 2));
            double variance = sumOfSquares / (n - 1);

            // (v) P20
            double p20 = GetPercentile(sortedData, 20);

            // (vi) P50
            double p50 = GetPercentile(sortedData, 50);

            // Calculate Q1 for IQR
            double q1 = GetPercentile(sortedData, 25);

            // (vii) & (ix) Third quartile
            double q3 = GetPercentile(sortedData, 75);

            // (viii) Second Quartile
            double q2 = GetPercentile(sortedData, 50);

            // (x) Range
            double range = sortedData.Max() - sortedData.Min();

            // (xi) Interquartile Range
            double iqr = q3 - q1;

            // (xii) Standard Deviation
            double stdDev = Math.Sqrt(variance);

            // (xiii) Summation of Deviations
            double sumOfDeviations = data.Sum(x => x - mean);

            // ---------------- طباعة النتائج ----------------
            Console.WriteLine("========== 1) Statistical Calculations ==========");
            Console.WriteLine($"(i) Mean: {mean:F2}");
            Console.WriteLine($"(ii) Mode: {modeStr}");
            Console.WriteLine($"(iii) Median: {median:F2}");
            Console.WriteLine($"(iv) Variance: {variance:F2}");
            Console.WriteLine($"(v) P20: {p20:F2}");
            Console.WriteLine($"(vi) P50: {p50:F2}");
            Console.WriteLine($"(vii) Third quartile: {q3:F2}");
            Console.WriteLine($"(viii) Second Quartile: {q2:F2}");
            Console.WriteLine($"(ix) Third Quartile: {q3:F2}");
            Console.WriteLine($"(x) Range: {range:F2}");
            Console.WriteLine($"(xi) Interquartile Range: {iqr:F2}  [Note: calculated using Q1={q1:F2}]");
            Console.WriteLine($"(xii) Standard Deviation: {stdDev:F2}");
            Console.WriteLine($"(xiii) Summation of Deviations: {sumOfDeviations:F4}");
            Console.WriteLine("\n");

            // ---------------- 2) Outliers Detection ----------------
            Console.WriteLine("========== 2) Outliers Detection ==========");
            double lowerBound = q1 - 1.5 * iqr;
            double upperBound = q3 + 1.5 * iqr;

            Console.WriteLine($"Outlier Boundaries -> Lower: {lowerBound:F2} | Upper: {upperBound:F2}\n");

            foreach (var num in data)
            {
                bool isOutlier = (num < lowerBound) || (num > upperBound);

                if (isOutlier)
                {
                    Console.WriteLine($"Number {num,-4} is: AN OUTLIER  <---");
                }
                else
                {
                    Console.WriteLine($"Number {num,-4} is: Normal");
                }
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        // دالة منفصلة لحساب النسب المئوية والأرباع (تم فصلها لتجنب أخطاء الإصدارات القديمة)
        static double GetPercentile(double[] sortedArray, double p)
        {
            if (sortedArray.Length == 0) return 0;
            if (sortedArray.Length == 1) return sortedArray[0];

            double position = (sortedArray.Length - 1) * (p / 100.0);
            int index = (int)position;
            double fraction = position - index;

            if (index + 1 < sortedArray.Length)
                return sortedArray[index] + fraction * (sortedArray[index + 1] - sortedArray[index]);
            else
                return sortedArray[index];
             }
        }
    }

