using System;

namespace homework2
{
    public class ArrayAnalyzer
    {
        public void AnalyzeArray(int[] numbers, ref int max, out double average)
        {
            // اگر آرایه خالی باشد
            if (numbers == null || numbers.Length == 0)
            {
                max = 0;
                average = 0.0;
                return;
            }

            int sum = 0;
            max = numbers[0];

            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] > max)
                {
                    max = numbers[i];
                }
                sum += numbers[i];
            }

            average = (double)sum / numbers.Length;
        }

        public static void Run()
        {
            Console.Write("Enter array size: ");
            int size = int.Parse(Console.ReadLine()!);

            int[] numbers = new int[size];

            for (int i = 0; i < size; i++)
            {
                Console.Write($"Enter element {i + 1}: ");
                numbers[i] = int.Parse(Console.ReadLine()!);
            }

            int max = 0;          // مقدار اولیه طبق صورت سؤال
            double average;       // out

            ArrayAnalyzer analyzer = new ArrayAnalyzer();
            analyzer.AnalyzeArray(numbers, ref max, out average);

            Console.WriteLine("\n--- Result ---");
            Console.WriteLine($"Max: {max}");
            Console.WriteLine($"Average: {average}");
        }
    }
}
