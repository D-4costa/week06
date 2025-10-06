
using System;

public abstract class Goal
{
    private static int _nextId = 1;
    private int _id;
    private string _title;
    private string _description;
    private int _points;

    protected Goal(string title, string description, int points)
    {
        _id = _nextId++;
        _title = title;
        _description = description;
        _points = points;
    }

    // Constructor used when loading from saved data to preserve ID
    protected Goal(int id, string title, string description, int points)
    {
        _id = id;
        _title = title;
        _description = description;
        _points = points;
        if (id >= _nextId) _nextId = id + 1;
    }

    public int Id => _id;
    public string Title => _title;
    public string Description => _description;
    public int Points => _points;

    public abstract bool IsComplete { get; }
    public abstract int RecordEvent(); // returns points awarded for this event (may include bonus)
    public abstract string DisplayString(); // used for listing
    public abstract string ToDataString(); // used for saving
    public static Goal CreateFromDataString(string data)
    {
        // format: Type|id|title|description|points|...
        var parts = data.Split('|', StringSplitOptions.None);
        if (parts.Length < 5) throw new FormatException("Bad data line");

        var type = parts[0];
        var id = int.Parse(parts[1]);
        var title = parts[2];
        var desc = parts[3];
        var points = int.Parse(parts[4]);

        switch (type)
        {
            case "Simple":
                // Simple|id|title|desc|points|completedTrueFalse
                var completed = bool.Parse(parts[5]);
                return new SimpleGoal(id, title, desc, points, completed);
            case "Eternal":
                // Eternal|id|title|desc|points
                return new EternalGoal(id, title, desc, points);
            case "Checklist":
                // Checklist|id|title|desc|points|currentCount|requiredCount|bonus
                var current = int.Parse(parts[5]);
                var required = int.Parse(parts[6]);
                var bonus = int.Parse(parts[7]);
                return new ChecklistGoal(id, title, desc, points, required, bonus, current);
            default:
                throw new FormatException("Unknown goal type");
        }
    }
}
