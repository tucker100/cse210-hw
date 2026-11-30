using System;

public abstract class Goal
{
    protected string _shortName;
    protected string _description;
    protected int _points;

    public Goal(string name, string description, int points)
    {
        _shortName = name;
        _description = description;
        _points = points;
    }

    public string GetName()
    {
        return _shortName;
    }

    // Records one event for this goal and returns the points earned.
    public abstract int RecordEvent();

    public abstract bool IsComplete();

    // Default display used by simple and eternal goals: "[ ] Name (Description)"
    public virtual string GetDetailsString()
    {
        string checkbox = IsComplete() ? "[X]" : "[ ]";
        return $"{checkbox} {_shortName} ({_description})";
    }

    // One line of text used to save this goal to a file.
    public abstract string GetStringRepresentation();
}
