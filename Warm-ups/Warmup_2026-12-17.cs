using System;
using System.Collections.Generic;
public class Warm_up_12_17_2026
{
    public static void Main()
    {
        List<int> numbers = new List<int>();
        
        numbers.Add(10);
        numbers.Add(20);
        numbers.Add(30);
        numbers.Add(40);
        numbers.RemoveAt(0);

        for (int i = 0; i < numbers.Count; i++)
        {
            Console.WriteLine(numbers[i]);
        }
        
        Console.WriteLine(numbers.Count);
    }

}
