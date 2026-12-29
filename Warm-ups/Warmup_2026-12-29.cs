using System;
using System.Collections.Generic;
public class Warm_up_12_29_2026
{
    public static void Main()
    {
        List<int> numbers = new List<int> { 4, 0, 7, 2, 0, 9 };

        bool bracketNext = false;
        for (int i = 0; i < numbers.Count; i++)
        {
            if (bracketNext)
            {
                Console.Write($"[{numbers[i]}]" + " ");
                bracketNext = false;
            }
            else
            {
                Console.Write(numbers[i] + " ");
            }

            if (numbers[i] == 0)
            {
                bracketNext = true;
            }
        }

    }


}
