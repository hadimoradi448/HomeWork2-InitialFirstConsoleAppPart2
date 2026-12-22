using System;

namespace homework2
{
    public class BankAccount
    {
        // 1. فیلد خصوصی balance از نوع int
        private int balance;

        // 4. متد Deposit برای واریز
        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Mablagh vared shode bayad bishtar az sefr bashad.");
                return;
            }

            balance += (int)amount;
            Console.WriteLine($"Mablagh {(int)amount} ba movafaghiyat variz shod.");
        }

        // 3. متد Withdraw برای برداشت همراه با بررسی موجودی
        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Mablagh vared shode bayad bishtar az sefr bashad.");
                return;
            }

            if (amount > balance)
            {
                Console.WriteLine("Mojoodi kafi nist");
                return;
            }

            balance -= (int)amount;
            Console.WriteLine($"Mablagh {(int)amount} ba movafaghiyat bardasht shod.");
        }

        // 5. متد نمایش موجودی
        public void ShowBalance()
        {
            Console.WriteLine($"Current balance: {balance}");
        }

        // اجرای تعاملی با دریافت ورودی از کاربر
        public static void Run()
        {
            BankAccount account = new BankAccount();

            while (true)
            {
                Console.WriteLine("\n--- Menu Amaliyat Banki ---");
                Console.WriteLine("1. Variz (Deposit)");
                Console.WriteLine("2. Bardasht (Withdraw)");
                Console.WriteLine("3. Namayesh Mojoodi (ShowBalance)");
                Console.WriteLine("0. Bazgasht be menu");
                Console.Write("Entekhab shoma: ");

                string? input = Console.ReadLine()?.Trim();

                if (input == "0")
                {
                    break;
                }

                switch (input)
                {
                    case "1":
                        Console.Write("Mablagh variz ra vared konid: ");
                        if (double.TryParse(Console.ReadLine(), out double depositAmount))
                        {
                            account.Deposit(depositAmount);
                        }
                        else
                        {
                            Console.WriteLine("Lotfan yek adad mo'tabar vared konid.");
                        }
                        break;

                    case "2":
                        Console.Write("Mablagh bardasht ra vared konid: ");
                        if (double.TryParse(Console.ReadLine(), out double withdrawAmount))
                        {
                            account.Withdraw(withdrawAmount);
                        }
                        else
                        {
                            Console.WriteLine("Lotfan yek adad mo'tabar vared konid.");
                        }
                        break;

                    case "3":
                        account.ShowBalance();
                        break;

                    default:
                        Console.WriteLine("Gozine namo'tabar ast!");
                        break;
                }
            }
        }
    }
}
