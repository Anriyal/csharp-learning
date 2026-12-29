using System;

    public class Practice_11_18_2026
    {
        public static void Main()
        { 
            // Collect the bill amount and tip percentage

            Console.WriteLine("Enter your bill details below:\n");
            Console.WriteLine("Bill Amount:     ");
            decimal billAmount = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine("Please enter your tip amount:   ");
            decimal tipPercentage = Convert.ToDecimal(Console.ReadLine());

            // Display the entered values

            Console.WriteLine("Bill Details:\n");
            Console.WriteLine($"    Bill Amount is: ${billAmount}");
            Console.WriteLine($"    Tip Percentage is: {tipPercentage}%");

            // Calculate the tip and total

            decimal tipAmount = billAmount * (tipPercentage / 100);
            decimal totalAmount = billAmount + tipAmount;

            // Display the results

            Console.WriteLine($"\n  your tip comes too: ${tipAmount}");
            Console.WriteLine($"\n your total comes too: ${totalAmount}");

        }
    }