using System;
using System.Collections.Generic;

class User
{
    public string Name { get; set; }
    public int Pin { get; set; }
    public int EmergencyPin { get; set; }
    public decimal Balance { get; set; }

    public User(string name, int pin, int emergencyPin, decimal balance)
    {
        Name = name;
        Pin = pin;
        EmergencyPin = emergencyPin;
        Balance = balance;
    }
}

class Program
{
    static void Main(string[] args)
    {
        var users = new List<User>
        {
            new User("Alice", 1234, 9991, 1000),
            new User("Bob", 5678, 9992, 500)
        };

        Console.WriteLine("Welcome to MAZE Bank");
        Console.WriteLine("Enter your name:");
        string name = Console.ReadLine();

        Console.WriteLine("Enter your pin:");
        int pin = int.Parse(Console.ReadLine());

        User currentUser = users.Find(u => u.Name.Trim().ToLower() == name.Trim().ToLower());

        if (currentUser == null)
        {
            Console.WriteLine("User not found.");
        }
        else if (pin == currentUser.Pin)
        {
            Console.WriteLine($"Welcome {currentUser.Name}, your balance is R{currentUser.Balance}");
        }
        else if (pin == currentUser.EmergencyPin)
        {
            Console.WriteLine("This account has R0.00 available");
        }
        else
        {
            Console.WriteLine("Incorrect pin.");
        }
    }
}