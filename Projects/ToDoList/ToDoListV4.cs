using System;
using System.Collections.Generic;
public class ToDoListV4
{
    public static void Main()
    {
        List<string> tasks = new List<string>();

        string choice = "0";

        while (choice != "4")
        {
            Console.WriteLine("1 = Add, 2 = Show, 3 = Remove, 4 = Quit");
            choice = Console.ReadLine();

            switch (choice)
            {
                case "1":

                    Console.WriteLine("Please type your task.");
                    tasks.Add(Console.ReadLine());
                    break;

                case "2":

                    if (tasks.Count == 0)
                    {
                        Console.WriteLine("Your list is empty.");
                        break;
                    }
                    else
                    {
                        ShowTasks(tasks);
                        break;
                    }

                case "3":
                    if (tasks.Count == 0)
                    {
                        Console.WriteLine("Your list is empty.");
                        break;
                    }
                    else
                    {
                        ShowTasks(tasks);
                        Console.WriteLine("Please input the number of the task you wish to delete.");
                        int taskNumber = Convert.ToInt32(Console.ReadLine());
                        int slotToRemove = taskNumber - 1;
                        bool validTaskCheck = IsValidTaskNumber(taskNumber, tasks.Count);
                        if (validTaskCheck)
                        {
                            tasks.RemoveAt(slotToRemove);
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

    public static void ShowTasks(List<string> tasks)
    {
        for (int i = 0; i < tasks.Count; i++)
        {
            Console.WriteLine($"\n{1 + i}. {tasks[i]}");
        }
    }

    public static bool IsValidTaskNumber(int number, int taskCount) => number >= 1 && number <= taskCount;

}