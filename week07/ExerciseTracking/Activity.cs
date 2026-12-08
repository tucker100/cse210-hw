using System;
using System.Globalization;

public abstract class Activity
{
    private DateTime _date;
    private int _minutes;

    public Activity(DateTime date, int minutes)
    {
        _date = date;
        _minutes = minutes;
    }

    protected int GetMinutes()
    {
        return _minutes;
    }

    // Distance in miles
    public abstract double GetDistance();

    // Speed in miles per hour
    public abstract double GetSpeed();

    // Pace in minutes per mile
    public abstract double GetPace();

    // The activity's name for the summary, such as "Running"
    public abstract string GetActivityName();

    public string GetSummary()
    {
        string date = _date.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
        return $"{date} {GetActivityName()} ({_minutes} min): Distance {GetDistance():F1} miles, Speed {GetSpeed():F1} mph, Pace: {GetPace():F1} min per mile";
    }
}
