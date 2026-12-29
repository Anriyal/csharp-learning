using System;


public class Warm_up_11_22_2026
{
    public static void Main()
    {
        Console.WriteLine("Hello user, what is your name?");
        string name = Console.ReadLine();
        Console.WriteLine("And what is your age?");
        int age = int.Parse(Console.ReadLine());
        Console.WriteLine($"Hello {name}, next year you will be {age + 1} years old.");
    }

}