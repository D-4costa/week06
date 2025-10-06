
using System;

public class SimpleGoal : Goal
{
    private bool _completed;

    public SimpleGoal(string title, string description, int points)
        : base(title, description, points)
    {
        _completed = false;
    }

    public SimpleGoal(int id, string title, string description, int points, bool completed)
        : base(id, title, description, points)
    {
        _completed = completed;
    }

    public override bool IsComplete => _completed;

    public override int RecordEvent()
    {
        if (_completed)
            return 0;
        _completed = true;
        return Points;
    }

    public override string DisplayString()
    {
        var mark = _completed ? "[X]" : "[ ]";
        return $"{mark} (Simple) {Title} - {Description} ({Points} pts)";
    }

    public override string ToDataString()
    {
        // Simple|id|title|desc|points|completed
        return $"Simple|{Id}|{Title}|{Description}|{Points}|{_completed}";
    }
}
