
using System;

public class ChecklistGoal : Goal
{
    private int _currentCount;
    private int _requiredCount;
    private int _bonus;

    public ChecklistGoal(string title, string description, int points, int requiredCount, int bonus)
        : base(title, description, points)
    {
        _currentCount = 0;
        _requiredCount = requiredCount;
        _bonus = bonus;
    }

    public ChecklistGoal(int id, string title, string description, int points, int requiredCount, int bonus, int currentCount)
        : base(id, title, description, points)
    {
        _currentCount = currentCount;
        _requiredCount = requiredCount;
        _bonus = bonus;
    }

    public override bool IsComplete => _currentCount >= _requiredCount;

    public override int RecordEvent()
    {
        if (IsComplete) return 0;
        _currentCount++;
        var awarded = Points;
        if (_currentCount >= _requiredCount)
        {
            awarded += _bonus;
        }
        return awarded;
    }

    public override string DisplayString()
    {
        var mark = IsComplete ? "[X]" : "[ ]";
        return $"{mark} (Checklist) {Title} - {Description} ({Points} pts each) Completed {_currentCount}/{_requiredCount} (bonus {_bonus})";
    }

    public override string ToDataString()
    {
        // Checklist|id|title|desc|points|current|required|bonus
        return $"Checklist|{Id}|{Title}|{Description}|{Points}|{_currentCount}|{_requiredCount}|{_bonus}";
    }
}
