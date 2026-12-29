using System;
using System.Collections.Generic;

public class Contacts_Book
{
    public static void Main()
    {
        Dictionary<string, string> contacts = new Dictionary<string, string>();
        string choice = "";

        do
        {
            Console.WriteLine("Please input your choice:\n\n 1 = Add Contact, 2 = find contact, 3 = Show contacts, 4 = Remove Contact\n\nOr type exit to end.");

            choice = Console.ReadLine().ToLower();

            switch (choice)
            {
                case "1":
                    Console.WriteLine("Please input contact name:");
                    string name = Console.ReadLine();
                    if (contacts.ContainsKey(name))
                    {
                        Console.WriteLine("Contact already exists");
                    }
                    else
                    {
                        Console.WriteLine("Please input contacts number:");
                        string number = Console.ReadLine();
                        contacts.Add(name, number);

                    }
                    break;

                case "2":
                    Console.WriteLine("Input the contact you wish to find:");
                    string searchName = Console.ReadLine();
                    if (contacts.ContainsKey(searchName))
                    {
                        Console.WriteLine(contacts[searchName]);
                    }
                    else
                    {
                        Console.WriteLine("Contact not found.");
                    }

                    break;

                case "3":
                    ShowContacts(contacts);
                    break;

                case "4":
                    if (contacts.Count == 0)
                    {
                        Console.WriteLine("Contact list is empty");
                    }
                    else
                    {
                        ShowContacts(contacts);
                        Console.WriteLine("Input the contact you wish to delete");
                        string contactRemove = Console.ReadLine();
                        if (contacts.Remove(contactRemove))
                        {
                            Console.WriteLine("Contact has been removed successfully");
                        }
                        else
                        {
                            Console.WriteLine("Contact does not exist");
                        }
                    }
                    break;
                
                case "exit":
                    Console.WriteLine("Bye Bye!");
                    break;
                    
                default:
                    Console.WriteLine("Incorrect input.");
                    break;

            }

        } while (choice != "exit");
    }

    public static void ShowContacts(Dictionary<string, string> contacts)
    {
        if (contacts.Count < 1)
        {
            Console.WriteLine("Contact list is empty.");
        }
        else
        {
            foreach (var pair in contacts)
            {
                Console.WriteLine($"{pair.Key}: {pair.Value}");
            }
        }
    }
}