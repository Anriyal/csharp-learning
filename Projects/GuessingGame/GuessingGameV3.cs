using System;
public class GuessingGameV3
{
    public static void Main()
    {
        string rePlay = "y";

        while (rePlay == "y")
        {
            PlayRound();
            Console.WriteLine("\nPlay again (y/n).");
            rePlay = Console.ReadLine().ToLower();


        }

    }
    public static int RandomSecretNumber()
    {
        Random randomNumberGenerator = new Random();
        int selectedNumber = randomNumberGenerator.Next(1, 11);
        return selectedNumber;
    }

    public static void PlayRound()
    {
        int hiddenNumber = RandomSecretNumber();
        int guess = 0;
        int triesRemaining = 5;

        while (guess != hiddenNumber && triesRemaining > 0)
        {
            Console.WriteLine("Guess a number between 1 and 10.");

            if (!int.TryParse(Console.ReadLine(), out guess))
            {
                Console.WriteLine("Please type a number.");
                continue;
            }

            triesRemaining--;
            if (guess > hiddenNumber)
            {
                Console.WriteLine($"Too high! You have {triesRemaining} tries remaining.");
            }
            else if (guess < hiddenNumber)
            {
                Console.WriteLine($"Too low! You have {triesRemaining} tries remaining.");
            }

        }

        if (guess == hiddenNumber)
        {
            Console.WriteLine($"You got it with {triesRemaining} tries remaining!");
        }
        else
        {
            Console.WriteLine($"You ran out of tries! The number was {hiddenNumber}");
        }
    }
}