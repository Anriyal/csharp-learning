using System;
using System.Collections.Generic;
public class Warm_up_12_19_2026
{
    public static void Main()
    {
        List<int> numbers = new List<int> {4, 17, 9, 12};
        int highestNumber = Largest(numbers);
        Console.WriteLine(highestNumber);

    }

    public static int Largest(List<int> numbers)
    {
        int highest = numbers[0];

        for (int i = 0; i < numbers.Count; i++)
        {
            if (numbers[i] > highest)
            {
                highest = numbers[i];
            }

        }
        return highest;
    }

}
