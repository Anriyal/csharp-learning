using System;
public class Lesson_re_type_12_20_2026
{
    public static void Main()
    {
        string menuInput = "";

        do
        {

            Console.WriteLine("Input your choice.\n1 = Add 2 = Remove 3 = Show\nOr exit to exit the program");

            menuInput = Console.ReadLine().ToLower();

            switch (menuInput)
            {
                case "1":
                    Console.WriteLine("Coming soon.");
                    break;

                case "2":
                    Console.WriteLine("Coming soon.");
                    break;

                case "3":
                    Console.WriteLine("Coming soon.");
                    break;

                case "exit":
                    Console.WriteLine("Bye.");
                    break;

                default:
                    Console.WriteLine("Incorrect input.");
                    break;
            }

        } while (menuInput != "exit");
    }

}
