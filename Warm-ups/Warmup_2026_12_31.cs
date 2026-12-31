using System;
using System.Collections.Generic;
public class Warmup_2026_12_31
{
    public static void Main()
    {
        Library library = new Library();

        Console.WriteLine($"Has Emma: {library.HasBook("Emma")}");
        Console.WriteLine($"Lent Emma: {library.Lend("Emma")}");
        Console.WriteLine($"Lent Emma: {library.Lend("Emma")}");
        Console.WriteLine($"Books left: {library.Count()}");
    }

}

public class Library
{
    private List<string> books = new List<string> { "Dune", "Emma", "Ulysses" };

    public bool HasBook(string title)
    {
        if (books.Contains(title))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool Lend(string title)
    {
        if (books.Contains(title))
        {
            books.Remove(title);
            return true;
        }
        else
        {
            return false;
        }
    }

    public int Count()
    {
        return books.Count;
    }

}
