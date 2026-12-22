using System;
using System.Text;

namespace homework2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("        Task List (Homework 2)          ");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Run Task 1 (Student)");
                Console.WriteLine("2. Run Task 2 (BankAccount)");
                Console.WriteLine("3. Run Task 3 (Statistics)");
                Console.WriteLine("4. Run Task 4 (ArrayAnalyzer)");
                Console.WriteLine("0. Exit");
                Console.WriteLine("========================================");
                Console.Write("Please enter task number: ");

                string? choice = Console.ReadLine()?.Trim();

                // اگر کاربر خروج را زد، نیازی به پاک کردن صفحه نیست
                if (choice == "0")
                {
                    Console.WriteLine("\nExiting program. Goodbye!");
                    return;
                }

                // صفحه منو پاک می‌شود تا فقط محیط همان تسک نمایش داده شود
                Console.Clear();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("=== Task 1: Student ===\n");
                        Student.Run();
                        break;

                    case "2":
                        Console.WriteLine("=== Task 2: BankAccount ===\n");
                        BankAccount.Run();
                        break;

                    case "3":
                        Console.WriteLine("=== Task 3: Statistics ===\n");
                        Statistics.Run();
                        break;

                    case "4":
                        Console.WriteLine("=== Task 4: ArrayAnalyzer ===\n");
                        ArrayAnalyzer.Run();
                        break;

                    default:
                        Console.WriteLine("Invalid option! Please enter a number between 0 and 4.");
                        break;
                }

                Console.WriteLine("\n----------------------------------------");
                Console.WriteLine("Press any key to return to main menu...");
                Console.ReadKey();
            }
        }
    }
}
