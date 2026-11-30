using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score;

    private List<string> _levelTitles = new List<string>
    {
        "Beginner", "Seeker", "Disciple", "Steady Climber", "Faithful Servant",
        "Mighty Warrior", "Valiant Leader", "Eternal Champion"
    };

    public GoalManager()
    {
        _score = 0;
    }

    public void Start()
    {
        string choice = "";

        while (choice != "6")
        {
            Console.WriteLine();
            DisplayPlayerInfo();
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine() ?? "6";

            if (choice == "1")
            {
                CreateGoal();
            }
            else if (choice == "2")
            {
                ListGoalDetails();
            }
            else if (choice == "3")
            {
                SaveGoals();
            }
            else if (choice == "4")
            {
                LoadGoals();
            }
            else if (choice == "5")
            {
                RecordEvent();
            }
            else if (choice != "6")
            {
                Console.WriteLine("Please choose a number from 1 to 6.");
            }
        }

        Console.WriteLine("Keep going on your Eternal Quest. Goodbye!");
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine($"Level {GetLevel()}: {GetLevelTitle()} ({GetPointsToNextLevel()} points to the next level)");
    }

    public void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_goals[i].GetName()}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You don't have any goals yet.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (a bad habit that costs points)");
        Console.Write("Which type of goal would you like to create? ");
        string type = Console.ReadLine() ?? "";

        if (type != "1" && type != "2" && type != "3" && type != "4")
        {
            Console.WriteLine("That is not a goal type.");
            return;
        }

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine() ?? "";
        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine() ?? "";
        int points = ReadNumber("What is the amount of points associated with this goal? ");

        if (type == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (type == "2")
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else if (type == "3")
        {
            int target = ReadNumber("How many times does this goal need to be accomplished for a bonus? ");
            int bonus = ReadNumber("What is the bonus for accomplishing it that many times? ");
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
        else
        {
            _goals.Add(new NegativeGoal(name, description, points));
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You don't have any goals to record yet.");
            return;
        }

        Console.WriteLine("The goals are:");
        ListGoalNames();
        int index = ReadNumber("Which goal did you accomplish? ") - 1;

        if (index < 0 || index >= _goals.Count)
        {
            Console.WriteLine("That is not a goal on the list.");
            return;
        }

        int oldLevel = GetLevel();
        int earned = _goals[index].RecordEvent();
        _score += earned;

        if (earned > 0)
        {
            Console.WriteLine($"Congratulations! You have earned {earned} points!");
        }
        else if (earned < 0)
        {
            Console.WriteLine($"You lost {-earned} points.");
        }

        Console.WriteLine($"You now have {_score} points.");

        if (GetLevel() > oldLevel)
        {
            Console.WriteLine($"*** LEVEL UP! You are now Level {GetLevel()}: {GetLevelTitle()}! ***");
        }
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string fileName = Console.ReadLine() ?? "goals.txt";

        using (StreamWriter outputFile = new StreamWriter(fileName))
        {
            outputFile.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine("Goals saved.");
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string fileName = Console.ReadLine() ?? "goals.txt";

        if (!File.Exists(fileName))
        {
            Console.WriteLine("That file was not found.");
            return;
        }

        string[] lines = File.ReadAllLines(fileName);
        _goals.Clear();
        _score = int.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] typeAndData = lines[i].Split(":", 2);
            string goalType = typeAndData[0];
            string[] parts = typeAndData[1].Split("|");

            string name = parts[0];
            string description = parts[1];
            int points = int.Parse(parts[2]);

            if (goalType == "SimpleGoal")
            {
                _goals.Add(new SimpleGoal(name, description, points, bool.Parse(parts[3])));
            }
            else if (goalType == "EternalGoal")
            {
                _goals.Add(new EternalGoal(name, description, points));
            }
            else if (goalType == "ChecklistGoal")
            {
                int bonus = int.Parse(parts[3]);
                int target = int.Parse(parts[4]);
                int amountCompleted = int.Parse(parts[5]);
                _goals.Add(new ChecklistGoal(name, description, points, target, bonus, amountCompleted));
            }
            else if (goalType == "NegativeGoal")
            {
                _goals.Add(new NegativeGoal(name, description, points));
            }
        }

        Console.WriteLine("Goals loaded.");
    }

    // Every 1,000 points earns a new level (level 1 starts at 0 points).
    private int GetLevel()
    {
        return Math.Max(_score, 0) / 1000 + 1;
    }

    private string GetLevelTitle()
    {
        int index = Math.Min(GetLevel() - 1, _levelTitles.Count - 1);
        return _levelTitles[index];
    }

    private int GetPointsToNextLevel()
    {
        return GetLevel() * 1000 - Math.Max(_score, 0);
    }

    private int ReadNumber(string prompt)
    {
        Console.Write(prompt);
        int number;

        while (!int.TryParse(Console.ReadLine(), out number) || number < 0)
        {
            Console.Write("Please enter a whole number (0 or more): ");
        }

        return number;
    }
}
