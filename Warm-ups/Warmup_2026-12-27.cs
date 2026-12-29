using System;

public class Warm_up_12_27_2026
{
    public static void Main()
    {
        string gradeLetter = GetGrade(85);
        Console.WriteLine(gradeLetter);
    }

    public static string GetGrade(int score)
    {

        if (score >= 90)
        {
            return "A";
        }
        else if (score >= 80)
        {
            return "B";
        }
        else if(score >= 70)
        {
            return "C";
        }
        else
        {
            return "F";
        }
    }

}
