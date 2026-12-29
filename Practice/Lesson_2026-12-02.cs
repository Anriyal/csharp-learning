using System;


public class Lesson_Practice_12_02_2026
{
    public static void Main()
    {   /////////////////////////////////////////////////////////////////////////////////////////
        //int saleAmount = 1001;
        //int discount = saleAmount > 1000 ? 100 : 50;
        //Console.WriteLine($"Discount: {(saleAmount > 1000 ? 100 : 50)}");
        /////////////////////////////////////////////////////////////////////////////////////////
        /////////////////////////////////////////////////////////////////////////////////////////
        //Random random = new Random();
        //int chance = random.Next(1, 3);
        //Console.WriteLine($"The coin flip result is: {((chance > 1) ? "Heads" : "Tales")}!");
        /////////////////////////////////////////////////////////////////////////////////////////

        Console.WriteLine("Please type in your position: ");
        string permisionInput = Console.ReadLine();
        Console.WriteLine("Enter your level: ");
        int levelInput = Convert.ToInt32(Console.ReadLine());
        //string permission = "Admin|Manager";
        //int level = 55;

        if (permisionInput.Contains("Admin"))
        {
            if (levelInput > 55)
            {
                Console.WriteLine("Welcom, Super Admin user.");
            }
            else
            {
                Console.WriteLine("Welcom Admin user.");
            }
        }
        else if (permisionInput.Contains("Manager"))
            {
                if (levelInput >= 20)
                {
                    Console.WriteLine("Contact an Admin for access");
                }
                else
                {
                    Console.WriteLine("You do not have sufficient privileges.");
                }
            }
            else
            {
                Console.WriteLine("You do not have sufficient privileges.");
            }

        }

    }

