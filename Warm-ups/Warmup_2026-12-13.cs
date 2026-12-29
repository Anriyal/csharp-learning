using System;

public class Warm_up_12_13_2026
{
    public static void Main()
    {
        string[] tasks = { "A", "B", "C" };
        int taskCount = 3;
        taskCount = RemoveTask(tasks, taskCount, 1);
        for (int i = 0; i < taskCount; i++)
        {
            Console.WriteLine(tasks[i]);
        }
    }

    public static int RemoveTask(string[] tasks, int taskCount, int slot)
    {
        for (int i = slot; i < taskCount - 1; i++)
        {
            tasks[i] = tasks[i + 1];
        }
        return taskCount - 1;
    }

}
