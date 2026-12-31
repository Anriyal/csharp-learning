using System;
using System.Collections.Generic;

public class Contacts_BookV2
{
    public static void Main()
    {
        ContactBook contactBook = new ContactBook();
        string name = "";
        string number = "";
        string choice = "";

        do
        {
            Console.WriteLine("Please input your choice:\n\n 1 = Add Contact, 2 = find Contact, 3 = Show Contacts, 4 = Remove Contact, 5 = Update Contact\n\nOr type exit to end.");

            choice = Console.ReadLine().ToLower();

            switch (choice)
            {
                case "1":
                    Console.WriteLine("Please enter contact name:");
                    name = Console.ReadLine();
                    Console.WriteLine("Please enter contact number");
                    number = Console.ReadLine();
                    if (contactBook.Add(name, number))
                    {
                        Console.WriteLine("Contact added successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Contact already exists.");
                    }
                    break;

                case "2":
                    Console.WriteLine("Input the contact you wish to find:");
                    name = Console.ReadLine();
                    string phone = contactBook.GetPhone(name);
                    if (phone == "")
                    {
                        Console.WriteLine("Contact not found");
                    }
                    else
                    {
                        Console.WriteLine($"{name}: {phone} found.");
                    }
                    break;

                case "3":
                    contactBook.ShowContacts();
                    break;

                case "4":
                    if (contactBook.Count() == 0)
                    {
                        Console.WriteLine("Contact list is empty.");
                    }
                    else
                    {
                        contactBook.ShowContacts();
                        Console.WriteLine("Type the name of the contact you wish to delete.");
                        name = Console.ReadLine();
                        if (contactBook.Remove(name))
                        {
                            Console.WriteLine("Contact removed successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Contact does not exist.");
                        }

                    }
                    break;

                case "5":
                    if (contactBook.Count() == 0)
                    {
                        Console.WriteLine("Contact list is empty.");
                    }
                    else
                    {
                        contactBook.ShowContacts();
                        Console.WriteLine("Pick a contact to update.");
                        name = Console.ReadLine();
                        Console.WriteLine("Input the updated number");
                        string newNumber = Console.ReadLine();
                        
                        if(contactBook.Update(name, newNumber))
                        {
                            Console.WriteLine("Contact has been updated successfully");
                        }
                        else
                        {
                             Console.WriteLine("Contact not found.");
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

}

public class ContactBook
{

    private Dictionary<string, string> contacts = new Dictionary<string, string>();


    public bool Add(string name, string number)

    {
        if (contacts.ContainsKey(name))
        {
            return false;
        }
        else
        {
            contacts.Add(name, number);
            return true;
        }
    }

    public string GetPhone(string name)
    {
        if (contacts.ContainsKey(name))
        {
            return contacts[name];
        }
        else
        {
            return "";
        }
    }
    public void ShowContacts()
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

    public bool Remove(string name)
    {

        if (contacts.Remove(name))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public int Count() => contacts.Count;

    public bool Update(string name, string newNumber)
    {
        if (contacts.ContainsKey(name))
        {
            contacts[name] = newNumber;
            return true;
        }
        else
        {
            return false;
        }
    }
}