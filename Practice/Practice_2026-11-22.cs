using System;

public class Practice_11_22_2026
{
    public static void Main()
    {
        // Roll the dice

        Random dice = new Random();

        int roll1 = dice.Next(1, 7);
        int roll2 = dice.Next(1, 7);
        int roll3 = dice.Next(1, 7);
        int diceTotal = roll1 + roll2 + roll3;

        // Display the roll and total

        Console.WriteLine($"Dice roll: {roll1} + {roll2} + {roll3} = {diceTotal}");

        // Award a bonus for doubles or triples

        if ((roll1 == roll2) || (roll2 == roll3) || (roll1 == roll3))
        {

            if ((roll1 == roll2) && (roll2 == roll3))
            {

                Console.WriteLine("You rolled tripples! +6 points to final total!");
                diceTotal += 6;

            }

            else
            {

                Console.WriteLine("You rolled doubles! +2 points to final total!");
                diceTotal += 2;

            }

        }

        // Display the final result

        if (diceTotal >= 16)
        {
            
            Console.WriteLine("You win a new car!");

        }

        else if (diceTotal >= 10)
        {
            
            Console.WriteLine("You win a new laptop!");

        }

        else if (diceTotal == 7)
        {
            
            Console.WriteLine("You win a trip for two!");

        }

        else
        {
            
            Console.WriteLine("You win a kitten!");

        }

    }
}