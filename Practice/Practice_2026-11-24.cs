using System;

public class Practice_11_24_2026
{
    public static void Main()
    {
        // Generate a random number of days until expiration
        Random random = new Random();
        int daysUntilExperation = random.Next(12);
        int discountPersentage = 0;

        // Display an expiration message based on the days remaining
        if (daysUntilExperation == 0)
        {
            Console.WriteLine("Your subscription has expired");
        }
        else if (daysUntilExperation == 1)
        {
            Console.WriteLine("Your subscription expires in a day!");
            discountPersentage = 20;
        }
        else if (daysUntilExperation <= 5)
        {
            Console.WriteLine($"Your subscription expires in {daysUntilExperation}");
            discountPersentage = 10;
        }
        else if (daysUntilExperation <= 10)
        {
            Console.WriteLine("Your subscription will expire soon. Please renew!");
        }
        else
        {
            
        }

        // Display a discount message if a discount applies
        if (discountPersentage > 0)
        {
            Console.WriteLine($"Renew now and save {discountPersentage}%");
        }
    }

}
