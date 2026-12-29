using System;
public class GuessingGameV1
{
    public static void Main()
    {
        int hiddenNumber = RandomSecretNumber();
        Console.WriteLine("Guess a number between 1 and 10.");
        int guess = int.Parse(Console.ReadLine());

        if (guess > hiddenNumber)
        {
            Console.WriteLine("Too high!");
            Console.WriteLine($"the correct number is: {hiddenNumber}");
        }
        else if (guess < hiddenNumber)
        {
            Console.WriteLine("Too low!");
            Console.WriteLine($"the correct number is: {hiddenNumber}");
        }
        else
        {
            Console.WriteLine("That is correct");
        }

    }

    public static int RandomSecretNumber()
    {
        Random randomNumberGenerator = new Random();
        int selectedNumber = randomNumberGenerator.Next(1, 11);
        return selectedNumber;
    }
}