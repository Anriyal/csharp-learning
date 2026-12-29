using System;
using System.Collections.Generic;


public class Score_Tracker
{
    public static void Main()
    {
        List<int> testScores = new List<int>();
        int numberOfScores = 5;

        for (int i = 0; i < numberOfScores; i++)
        {
            Console.WriteLine($"Enter score {i + 1}");
            testScores.Add(Convert.ToInt32(Console.ReadLine()));
        }

        int totalScores = Total(testScores);
        double averageScore = Average(testScores);
        int highestScore = Highest(testScores);
        Console.WriteLine($"The total score is: {totalScores}\nThe average of score is: {averageScore}\nThe highest score is: {highestScore}");
    }

    public static int Total(List<int> scores)
    {
        int total = 0;
        for (int i = 0; i < scores.Count; i++)
        {
            total += scores[i];
        }

        return total;
    }

    public static double Average(List<int> scores) => (double)Total(scores) / scores.Count;

    public static int Highest(List<int> scores)
    {
        int highest = scores[0];

        for (int i = 1; i < scores.Count; i++)
        {
            if (highest < scores[i])
            {
                highest = scores[i];
            }
        }

        return highest;
    }


}