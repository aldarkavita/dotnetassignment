using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        string name = GetValidName();
        int age = GetValidAge();

        Console.WriteLine();
        Console.WriteLine($"Hello {name}!");
        Console.WriteLine($"You are {age} years old.");
    }

    static string GetValidName()
    {
        string name;

        while (true)
        {
            Console.Write("Enter your name: ");
            name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name cannot be empty. Please try again.");
                Console.WriteLine(new string('-', 40));
                continue;
            }

            if (!Regex.IsMatch(name, @"^[A-Za-z\s]+$"))
            {
                Console.WriteLine("Name should contain only letters and spaces.");
                Console.WriteLine(new string('-', 40));
                continue;
            }

            Console.WriteLine(new string('-', 40));
            return name.Trim();
        }
    }

    static int GetValidAge()
    {
        int age;

        while (true)
        {
            Console.Write("Enter your age: ");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out age))
            {
                Console.WriteLine("Please enter a valid number.");
                Console.WriteLine(new string('-', 40));
                continue;
            }

            if (age < 1 || age > 120)
            {
                Console.WriteLine("Age must be between 1 and 120.");
                Console.WriteLine(new string('-', 40));
                continue;
            }

            Console.WriteLine(new string('-', 40));
            return age;
        }
    }
}