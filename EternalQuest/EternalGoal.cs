
using System;

public class EternalGoal : Goal
{
    public EternalGoal(string title, string description, int points)
        : base(title, description, points) { }

    public EternalGoal(int id, string title, string description, int points)
        : base(id, title, description, points) { }

    public override bool IsComplete => false;

    public override int RecordEvent()
    {
        return Points;
    }

    public override string DisplayString()
    {
        return $"[∞] (Eternal) {Title} - {Description} ({Points} pts each time)";
    }

    public override string ToDataString()
    {
        // Eternal|id|title|desc|points
        return $"Eternal|{Id}|{Title}|{Description}|{Points}";
    }
}
