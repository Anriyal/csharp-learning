using System;
public class ToDoListV3
{
    public static void Main()
    {
        string[] tasks = new string[10];
        int taskCount = 0;

        string choice = "0";

        while (choice != "4")
        {
            Console.WriteLine("1 = Add, 2 = Show, 3 = Remove, 4 = Quit");
            choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    if (taskCount == tasks.Length)
                    {
                        Console.WriteLine("list is full.");
                    }
                    else
                    {
                        Console.WriteLine("Please type your task.");
                        tasks[taskCount] = Console.ReadLine();
                        taskCount++;

                    }
                    break;


                case "2":
                    if (taskCount == 0)
                    {
                        Console.WriteLine("Your list is empty.");
                        break;
                    }
                    else
                    {
                        ShowTasks(tasks, taskCount);
                        break;
                    }

                case "3":
                    if (taskCount == 0)
                    {
                        Console.WriteLine("Your list is empty.");
                        break;
                    }
                    else
                    {
                        ShowTasks(tasks, taskCount);
                        Console.WriteLine("Please input the number of the task you wish to delete.");
                        int taskNumber = Convert.ToInt32(Console.ReadLine());
                        int slotToRemove = taskNumber - 1;
                        bool validTaskCheck = IsValidTaskNumber(taskNumber, taskCount);
                        if (validTaskCheck)
                        {

                            for (int i = slotToRemove; i < taskCount - 1; i++)
                            {
                                tasks[i] = tasks[i + 1];
                            }

                            taskCount--;
                            break;

                        }
                        else
                        {
                            Console.WriteLine("No task with that number.");
                            break;
                        }
                    }
                case "4":
                    Console.WriteLine("Goodbye.");
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    public static void ShowTasks(string[] tasks, int taskCount)
    {
        for (int i = 0; i < taskCount; i++)
        {
            Console.WriteLine($"\n{1 + i}. {tasks[i]}");
        }
    }

    public static bool IsValidTaskNumber(int number, int taskCount) => number >= 1 && number <= taskCount;

}