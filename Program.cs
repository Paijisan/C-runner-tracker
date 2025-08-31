using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Welcome to runner tracker!");


        //Ask for name
        Console.Write("What is your name?");

        string name = Console.ReadLine();

        //Ask for miles
        Console.Write("How many miles did you run today?");
        string input = Console.ReadLine();
        int miles = Convert.ToInt32(Console.ReadLine());

        //Print results
        Console.WriteLine($"Hello {name} you ran {miles} miles!");

        //Calculate weekly miles (miles * 7)
        

    }
}