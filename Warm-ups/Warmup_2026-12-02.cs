using System;

public class Warm_up_12_02_2026
{
    public static void Main()
    {
        int[] numberPool = { 4, 7, 10, 3, 8, 5 };
        int evenNumbers = CountEvens(numberPool);
        Console.WriteLine($"There are {evenNumbers} even numbers in this array.");
    }

    public static bool IsEven(int number) => number % 2 == 0;

    public static int CountEvens(int[] numbers)
    {
        int count = 0;

        for (int i = 0; i < numbers.Length; i++)
        {
            if (IsEven(numbers[i]))
            {
                count++;
            }


        }

        return count;
    }

}
