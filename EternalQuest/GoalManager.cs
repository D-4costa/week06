
using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals = new();
    private int _score = 0;

    public int Score => _score;
    public int Level => 1 + (_score / 1000); // Simple leveling: each 1000 points = +1 level

    public void AddGoal(Goal g) => _goals.Add(g);

    public void ListGoals()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals yet.");
            return;
        }
        foreach (var g in _goals)
        {
            Console.WriteLine($"Id:{g.Id} {g.DisplayString()}");
        }
    }

    public void CreateGoalInteractive()
    {
        Console.WriteLine("Choose goal type: 1=Simple, 2=Eternal, 3=Checklist");
        var t = Console.ReadLine();
        Console.Write("Title: ");
        var title = Console.ReadLine() ?? "";
        Console.Write("Description: ");
        var desc = Console.ReadLine() ?? "";
        Console.Write("Points for each event (integer): ");
        if (!int.TryParse(Console.ReadLine(), out int pts)) { Console.WriteLine("Bad points"); return; }

        switch (t)
        {
            case "1":
                AddGoal(new SimpleGoal(title, desc, pts));
                Console.WriteLine("Simple goal created.");
                break;
            case "2":
                AddGoal(new EternalGoal(title, desc, pts));
                Console.WriteLine("Eternal goal created.");
                break;
            case "3":
                Console.Write("Required count to complete: ");
                if (!int.TryParse(Console.ReadLine(), out int req)) { Console.WriteLine("Bad number"); return; }
                Console.Write("Bonus points on completion: ");
                if (!int.TryParse(Console.ReadLine(), out int bonus)) { Console.WriteLine("Bad number"); return; }
                AddGoal(new ChecklistGoal(title, desc, pts, req, bonus));
                Console.WriteLine("Checklist goal created.");
                break;
            default:
                Console.WriteLine("Unknown type.");
                break;
        }
    }

    public void RecordEventInteractive()
    {
        if (_goals.Count == 0) { Console.WriteLine("No goals to record."); return; }
        ListGoals();
        Console.Write("Enter goal Id to record an event: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("Bad id"); return; }
        var g = _goals.Find(x => x.Id == id);
        if (g == null) { Console.WriteLine("Goal not found."); return; }
        var gained = g.RecordEvent();
        _score += gained;
        Console.WriteLine($"Recorded event. Gained {gained} points. Total score: {_score}");
    }

    public void SaveToFile(string filename)
    {
        using var sw = new StreamWriter(filename);
        sw.WriteLine(_score);
        foreach (var g in _goals)
        {
            sw.WriteLine(g.ToDataString());
        }
    }

    public void LoadFromFile(string filename)
    {
        _goals.Clear();
        _score = 0;
        if (!File.Exists(filename)) return;
        var lines = File.ReadAllLines(filename);
        if (lines.Length == 0) return;
        if (!int.TryParse(lines[0], out int sc)) sc = 0;
        _score = sc;
        for (int i = 1; i < lines.Length; i++)
        {
            var line = lines[i];
            if (string.IsNullOrWhiteSpace(line)) continue;
            var g = Goal.CreateFromDataString(line);
            _goals.Add(g);
        }
    }

    public void ShowScoreBreakdown()
    {
        Console.WriteLine($"Score: {_score}");
        Console.WriteLine($"Level: {Level} (every 1000 pts = +1 level)");
        Console.WriteLine("Goals summary:");
        foreach (var g in _goals)
        {
            Console.WriteLine($"Id:{g.Id} - {g.Title} - {(g.IsComplete ? "Completed" : "Incomplete")}");
        }
    }
}
