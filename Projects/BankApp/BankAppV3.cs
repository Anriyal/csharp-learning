using System;
using System.Collections.Generic;
public class BankAppV3
{
    public static void Main()
    {
        BankAccount account = new BankAccount(50);
        string choice = "0";

        while (choice != "5")
        {
            Console.WriteLine("1 = Deposit\n2 = withdraw\n3 = Balance\n4 = Show history\n5 = Quit");
            choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.WriteLine("Please enter the deposit amount.");
                    decimal amount = decimal.Parse(Console.ReadLine());
                    account.Deposit(amount);
                    break;

                case "2":
                    Console.WriteLine("Please enter the amount you wish to withdraw.");
                    amount = decimal.Parse(Console.ReadLine());
                    if (account.Withdraw(amount) == false)
                    {
                        Console.WriteLine("Insufficient balance.");
                    }
                    break;

                case "3":
                    Console.WriteLine(account.GetBalance());
                    break;

                case "4":
                    account.ShowHistory();
                    break;

                case "5":
                    Console.WriteLine("Goodbye!");
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;

            }
        }


    }

}

public class BankAccount
{
    private decimal balance;
    private List<string> history = new List<string>();
    public void Deposit(decimal amount)
    {
        balance += amount;
        AddToHistory($"Deposit {amount}");
    }

    public bool Withdraw(decimal amount)
    {
        if (balance >= amount)
        {
            balance -= amount;
            AddToHistory($"Withdraw {amount}");

            return true;
        }
        else
        {
            return false;
        }

    }

    public decimal GetBalance()
    {
        return balance;
    }

    public BankAccount(decimal startingBalance)
    {
        balance = startingBalance;
    }
    private void AddToHistory(string line)
    {
        history.Add(line);
    }

    public void ShowHistory()
    {
        for (int i = 0; i < history.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {history[i]}");
        }
    }

}