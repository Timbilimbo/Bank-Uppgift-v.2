using System;
using System.Collections.Generic;
using Bank;

class Program
{
    static void Main()
    {
        List<User> users = new List<User>();
        Admin admin = new Admin("Admin");

        bool running = true;

        while (running)
        {
            Console.WriteLine("--- BANK SYSTEM ---");
            Console.WriteLine("1. Logga in som Admin");
            Console.WriteLine("2. Skapa Användare");
            Console.WriteLine("3. Logga in som Användare");
            Console.WriteLine("4. Avsluta");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    AdminMenu(users);
                    break;

                case "2":
                    CreateUser(users);
                    break;

                case "3":
                    UserMenu(users);
                    break;

                case "4":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Fel val!");
                    break;
            }
        }
    }

    //  SKAPA ANVÄNDARE 
    static void CreateUser(List<User> users)
    {
        Console.WriteLine("Ange namn:");
        string name = Console.ReadLine();

        Console.WriteLine("Välj kontotyp:");
        Console.WriteLine("1. Sparkonto");
        Console.WriteLine("2. Lönekonto");

        string type = Console.ReadLine();

        Account acc;

        if (type == "1") acc = new SavingsAccount(0);
        else acc = new SalaryAccount(0);

        users.Add(new User(name, acc));

        Console.WriteLine("Användare skapad!\n");
    }

    // ADMIN MENY 
    static void AdminMenu(List<User> users)
    {
        Console.WriteLine("--- ADMIN ---");
        Console.WriteLine("1. Visa alla konton");
        Console.WriteLine("2. Tillbaka");

        string adminChoice = Console.ReadLine();
        Console.WriteLine();

        if (adminChoice == "1")
        {
            Console.WriteLine("=== Alla användare ===");
            foreach (var u in users)
            {
                Console.WriteLine($"{u.Name} | Saldo: {u.Account.Balance}");
            }
            Console.WriteLine();
        }
    }

    //  ANVÄNDARE MENY
    static void UserMenu(List<User> users)
    {
        Console.WriteLine("Skriv ditt namn:");
        string name = Console.ReadLine();

        User found = null;

        foreach (var u in users)
        {
            if (u.Name == name)
            {
                found = u;
                break;
            }
        }

        if (found == null)
        {
            Console.WriteLine("Användare hittades inte.\n");
            return;
        }

        bool loggedIn = true;

        while (loggedIn)
        {
            Console.WriteLine("--- Användare ---");
            Console.WriteLine("1. Se saldo");
            Console.WriteLine("2. Lägg till pengar");
            Console.WriteLine("3. Ta bort pengar");
            Console.WriteLine("4. Logga ut");

            string ch = Console.ReadLine();
            Console.WriteLine();

            switch (ch)
            {
                case "1":
                    Console.WriteLine($"Saldo: {found.Account.Balance}\n");
                    break;

                case "2":
                    Console.WriteLine("Hur mycket?");
                    int add = int.Parse(Console.ReadLine());
                    found.Account.Deposit(add);
                    Console.WriteLine("✓ Pengar tillagda!\n");
                    break;

                case "3":
                    Console.WriteLine("Hur mycket?");
                    int remove = int.Parse(Console.ReadLine());
                    if (found.Account.Withdraw(remove))
                        Console.WriteLine("✓ Uttag klart!\n");
                    else
                        Console.WriteLine("För lite pengar!\n");
                    break;

                case "4":
                    loggedIn = false;
                    break;

                default:
                    Console.WriteLine("Fel val!");
                    break;
            }
        }
    }
}
