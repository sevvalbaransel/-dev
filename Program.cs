
using System;
using System.Collections.Generic;

class InsufficientBalanceException : Exception
{
    public InsufficientBalanceException(string message) : base(message)
    {
    }
}

class Account
{
    public string Owner { get; set; }
    public decimal Balance { get; private set; }
    public DateTime OpenedOn { get; set; }

    public List<string> Transactions = new List<string>();

    public Account(string owner, decimal balance)
    {
        Owner = owner;
        Balance = balance;
        OpenedOn = DateTime.Now;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException("Amount must be positive.");

        Balance += amount;

        Transactions.Add($"{DateTime.Now:dd.MM.yyyy HH:mm} - Deposit: +{amount}");
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException("Amount must be positive.");

        if (amount > Balance)
            throw new InsufficientBalanceException("Insufficient balance!");

        Balance -= amount;

        Transactions.Add($"{DateTime.Now:dd.MM.yyyy HH:mm} - Withdraw: -{amount}");
    }

    public void Statement()
    {
        Console.WriteLine("\n--- Account Statement ---");

        foreach (string transaction in Transactions)
        {
            Console.WriteLine(transaction);
        }

        if (Transactions.Count == 0)
            Console.WriteLine("No transactions yet.");
    }

    public void ShowAccountInfo()
    {
        TimeSpan duration = DateTime.Now - OpenedOn;

        Console.WriteLine("\nOwner: " + Owner);
        Console.WriteLine("Balance: " + Balance);
        Console.WriteLine("Opened On: " + OpenedOn.ToString("dd.MM.yyyy HH:mm"));
        Console.WriteLine("Days Open: " + duration.Days);
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Enter account owner: ");
        string owner = Console.ReadLine() ?? "Unknown";

        Account account = new Account(owner, 1000);

        bool running = true;

        while (running)
        {
            try
            {
                Console.WriteLine("\n--- BANK MENU ---");
                Console.WriteLine("1. Deposit");
                Console.WriteLine("2. Withdraw");
                Console.WriteLine("3. Statement");
                Console.WriteLine("0. Exit");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter amount: ");
                        decimal deposit = decimal.Parse(Console.ReadLine()!);
                        account.Deposit(deposit);
                        Console.WriteLine("Deposit successful!");
                        break;

                    case "2":
                        Console.Write("Enter amount: ");
                        decimal withdraw = decimal.Parse(Console.ReadLine()!);
                        account.Withdraw(withdraw);
                        Console.WriteLine("Withdrawal successful!");
                        break;

                    case "3":
                        account.Statement();
                        account.ShowAccountInfo();
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid menu choice!");
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Please enter a valid number!");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InsufficientBalanceException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Transaction finished.");
            }
        }
    }
}

