using System;

public class Practice_11_24_2026
{
    public static void Main()
    {
        Console.WriteLine("Please enter your age: ");
        int age = int.Parse(Console.ReadLine());
        bool adultCheck = IsAdult(age);

        if (adultCheck)
        {
            Console.WriteLine("You are an adult");
        }
        else
        {
            Console.WriteLine("You are under age.");
        }

    }

    public static bool IsAdult(int age) => age >= 18;


}
