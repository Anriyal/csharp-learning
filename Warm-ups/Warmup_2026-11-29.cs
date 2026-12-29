using System;

public class Warm_up_11_29_2026
{
    public static void Main()
    {
        int resultSquared = Square(7);
        int resultCubed = Cubed(7);
        Console.WriteLine($"Your result Squared is: {resultSquared} and your reslut Cubed {resultCubed}");
        Console.WriteLine("What is your name?");
        string specialGreeting = Greet(Console.ReadLine());
        Console.WriteLine(specialGreeting);

    }

    public static int Square(int number)
    {
        return number * number;
    }

    public static string Greet(string name)
    {
        return $"Hello, {name}!";
    }

    public static int Cubed(int number)
    {
        return Square(number) * number;
    }    

}
