using System;

namespace homework2
{
    public class Statistics
    {
        // عدد اول عادی، عدد دوم ref، عدد سوم out
        public void AnalyzeNumbers(int first, ref int second, out int third)
        {
            // عدد اول را چاپ می‌کنیم بدون تغییر
            Console.WriteLine($"First number (no change): {first}");

            // عدد سوم (out) = مجموع عدد اول و دوم
            third = first + second;

            // عدد دوم (ref) = به توان دو
            second = second * second;
        }

        public static void Run()
        {
            Console.Write("Enter first number: ");
            int a = int.Parse(Console.ReadLine()!);

            Console.Write("Enter second number: ");
            int b = int.Parse(Console.ReadLine()!);

            Console.Write("Enter third number: ");
            int c = int.Parse(Console.ReadLine()!);

            Console.WriteLine("\n--- Initial values ---");
            Console.WriteLine($"First: {a}, Second: {b}, Third: {c}");

            Statistics stats = new Statistics();
            stats.AnalyzeNumbers(a, ref b, out c);

            Console.WriteLine("\n--- After AnalyzeNumbers ---");
            Console.WriteLine($"First: {a}, Second (squared): {b}, Third (sum): {c}");
        }
    }
}
