using System;

public class Warm_up_12_06_2026
{
    public static void Main()
    {
        int[] numbersPool1 = {4, -2, 7};
        int[] numbersPool2 = {1, 2, 3};

        bool negativeCheck1 = HasNegative(numbersPool1);
        Console.WriteLine(negativeCheck1);
        bool negativeCheck2 = HasNegative(numbersPool2);
        Console.WriteLine(negativeCheck2);
    }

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
