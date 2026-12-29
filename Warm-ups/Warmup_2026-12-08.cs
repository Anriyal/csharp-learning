using System;

public class Warm_up_12_08_2026
{
    public static void Main()
    {
        bool numberCheck = IsValidTaskNumber(1, 3);
        Console.WriteLine(numberCheck);
    }

    public static bool IsValidTaskNumber(int number, int taskCount) => (number >= 1 && number <= taskCount);

 


}
