using System;
using System.Collections.Generic;
public class Warm_up_12_24_2026
{
    public static void Main()
    {
        List<int> numbers = new List<int>{42, 7, 19, 3, 25};

        int lowestNumber = Lowest(numbers);
        Console.WriteLine(lowestNumber);

    }

public static int Lowest(List<int> numbers)
    {
        int lowestNumber = numbers[0];

        for(int i = 1; i < numbers.Count; i++)
        {
            if (lowestNumber > numbers[i])
            {
                lowestNumber = numbers[i];
            }
        
        }
        return lowestNumber;
    }

}
