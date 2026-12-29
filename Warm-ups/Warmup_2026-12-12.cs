using System;

public class Warm_up_12_12_2026
{
    public static void Main()
    {
        int number = 1;
        int[] numbers1 = {4, -2, 7};
        int[] numbers2 = {1, 2, 3};
        int taskCount = 3;

        bool validTaskNumber = IsValidTaskNumber(number, taskCount);
        Console.WriteLine(validTaskNumber);

        bool negativeTest = HasNegative(numbers2);
        Console.WriteLine(negativeTest);
    }

    public static bool IsValidTaskNumber(int number, int taskCount) => number >= 1 && number <= taskCount;

    public static bool HasNegative(int[] numbers)
    {
        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] < 0)
            {
                return true;
                
            }
        }
        return false;
    }

}
