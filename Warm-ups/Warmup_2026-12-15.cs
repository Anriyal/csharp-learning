using System;

public class Warm_up_12_15_2026
{
    public static void Main()
    {
        Counter counter = new Counter(5);
        counter.Increase();
        counter.Increase();
        counter.Increase();

        Console.WriteLine(counter.GetValue());
    }

}

class Counter
{
    private int count;

    public Counter(int startiNgnumber)
    {
        count = startiNgnumber;
    }

    public void Increase()
    {
        count += 1;
    }

    public int GetValue()
    {
        return count;
    }

}
