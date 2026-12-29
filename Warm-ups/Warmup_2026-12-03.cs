using System;

public class Warm_up_12_03_2026
{
    public static void Main()
    {
        int[] gradeSample = { 95, 85, 72, 40 };

        for (int i = 0; i < gradeSample.Length; i++)
        {
            string letter = Grade(gradeSample[i]);
            Console.WriteLine($"Your grade is {gradeSample[i]} and its letter is {letter}!");
        }
    }

    public static string Grade(int score)
    {
        string scoreToText;

        if (score >= 90)
        {
            scoreToText = "A";
        }
        else if (score >= 80)
        {
            scoreToText = "B";
        }
        else if (score >= 70)
        {
            scoreToText = "C";
        }
        else
        {
            scoreToText = "F";
        }
        return scoreToText;
    }

}
