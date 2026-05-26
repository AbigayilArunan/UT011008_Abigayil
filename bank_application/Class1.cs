
using System;
using System.Collections.Generic;

namespace bank_app
{
    class BankAccount
    {
        public string AccountHolder { get; set; }
        public int AccountNumber { get; set; }
        public decimal Balance { get; set; }

        private List<string> transactions = new List<string>();

        public BankAccount(string holder, int number, decimal balance)
        {
            AccountHolder = holder;
            AccountNumber = number;
            Balance = balance;
        }

        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                transactions.Add("Deposited: " + amount);

                Console.WriteLine(amount + " deposited successfully.");
            }
            else
            {
                Console.WriteLine("Invalid deposit amount.");
            }
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Invalid withdrawal amount.");
            }
            else if (amount > Balance)
            {
                Console.WriteLine("Insufficient balance.");
            }
            else
            {
                Balance -= amount;
                transactions.Add("Withdrawn: " + amount);

                Console.WriteLine(amount + " withdrawn successfully.");
            }
        }

        public void Display()
        {
            Console.WriteLine("\n--- Account Details ---");
            Console.WriteLine("Account Holder: " + AccountHolder);
            Console.WriteLine("Account Number: " + AccountNumber);
            Console.WriteLine("Balance: $" + Balance);
        }

        public void ShowTransactions()
        {
            Console.WriteLine("\n--- Transaction History ---");

            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions available.");
            }
            else
            {
                foreach (string t in transactions)
                {
                    Console.WriteLine(t);
                }
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount acc1 = new BankAccount("John", 1001, 5000m);

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n===== BANK MENU =====");
                Console.WriteLine("1. View Account");
                Console.WriteLine("2. Deposit");
                Console.WriteLine("3. Withdraw");
                Console.WriteLine("4. View Transactions");
                Console.WriteLine("5. Exit");
                Console.Write("Choose an option: ");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        acc1.Display();
                        break;

                    case 2:
                        Console.Write("Enter deposit amount: ");
                        decimal depositAmount = decimal.Parse(Console.ReadLine());

                        acc1.Deposit(depositAmount);
                        break;

                    case 3:
                        Console.Write("Enter withdrawal amount: ");
                        decimal withdrawAmount = decimal.Parse(Console.ReadLine());

                        acc1.Withdraw(withdrawAmount);
                        break;

                    case 4:
                        acc1.ShowTransactions();
                        break;

                    case 5:
                        Console.WriteLine("Thank you for using the banking app.");
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid menu option.");
                        break;
                }
            }
        }
    }
}