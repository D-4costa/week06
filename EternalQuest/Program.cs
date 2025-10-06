
using System;
using System.Collections.Generic;
using System.IO;

/*
Eternal Quest Program - Program.cs

Creativity / Exceeded requirements:
- Implemented a simple leveling system: every 1000 points the user gains a level.
- Added "GoalManager" class to encapsulate loading/saving and scoring.
- Added unique IDs to goals so saved/loaded goals remain stable.
- All classes follow encapsulation (private fields), inheritance (Goal base class),
  and polymorphism (override RecordEvent and ToDataString).
- Each class is in its own file (see repository).

*/

class Program
{
    static void Main(string[] args)
    {
        var manager = new GoalManager();
        manager.LoadFromFile("goals.txt"); // try to load existing data if present

        bool exit = false;
        while (!exit)
        {
            Console.WriteLine("\n--- Eternal Quest ---");
            Console.WriteLine($"Score: {manager.Score}  Level: {manager.Level}");
            Console.WriteLine("1. List goals");
            Console.WriteLine("2. Create goal");
            Console.WriteLine("3. Record event (complete a goal)");
            Console.WriteLine("4. Save goals");
            Console.WriteLine("5. Load goals");
            Console.WriteLine("6. Show score breakdown");
            Console.WriteLine("7. Exit");
            Console.Write("Choose an option: ");
            var input = Console.ReadLine();
            switch (input)
            {
                case "1":
                    manager.ListGoals();
                    break;
                case "2":
                    manager.CreateGoalInteractive();
                    break;
                case "3":
                    manager.RecordEventInteractive();
                    break;
                case "4":
                    manager.SaveToFile("goals.txt");
                    Console.WriteLine("Saved to goals.txt");
                    break;
                case "5":
                    manager.LoadFromFile("goals.txt");
                    Console.WriteLine("Loaded from goals.txt");
                    break;
                case "6":
                    manager.ShowScoreBreakdown();
                    break;
                case "7":
                    manager.SaveToFile("goals.txt");
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }

        Console.WriteLine("Goodbye! Progress saved to goals.txt.");
    }
}
