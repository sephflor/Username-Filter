using System;
using System.Collections.Generic;

namespace User_Name_Filter;

public static class Program
{
    public static void Main()
    {

        List<string> usernames = new List<string>();

        // Input 5 usernames
        Console.WriteLine("Enter 5 usernames:");
        for (int i = 0; i < 5; i++)
        {
            Console.Write($"Username {i + 1}: ");
            usernames.Add(Console.ReadLine());
        }

        // Ask for a character to search
        Console.Write("\nEnter a character to search: ");
        string searchChar = Console.ReadLine().ToLower();

        Console.WriteLine("\nUsernames containing the character:");
        bool found = false;
        foreach (string name in usernames)
        {
            if (name.ToLower().Contains(searchChar))
            {
                Console.WriteLine(name);
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("No usernames contain the given character.");
        }
    }
}


    }
}
