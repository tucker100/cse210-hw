using System;

// A bad habit to avoid. Recording it takes points away instead of adding them.
public class NegativeGoal : Goal
{
    public NegativeGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    public override int RecordEvent()
    {
        Console.WriteLine("Oops! That habit costs you points. You can do better next time.");
        return -_points;
    }

    // A habit to avoid is never "finished."
    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[!] {_shortName} ({_description}) -- lose {_points} points each time";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{_shortName}|{_description}|{_points}";
    }
}
