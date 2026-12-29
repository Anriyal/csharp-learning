using System;
public class BankApp
{
    public static void Main()
    {
        BankAccount account = new BankAccount();
        string choice = "0";

        while (choice != "4")
        {
            Console.WriteLine("1 = Deposit\n2 = withdraw\n3 = Balance\n4 = Quit");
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
                    account.Withdraw(amount);
                    break;

                case "3":
                    Console.WriteLine(account.GetBalance());
                    break;
                
                case "4":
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
    private decimal balance = 0;
    public void Deposit(decimal amount)
    {
        balance += amount;
    }

    public bool Withdraw(decimal amount)
    {
        if (balance >= amount)
        {
            balance -= amount;
            return true;
        }
        else
        {
            Console.WriteLine("Insufficient balance.");
            return false;

        }

    }

    public decimal GetBalance()
    {
        return balance;
    }

}