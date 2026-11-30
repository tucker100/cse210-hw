using System;

// EXCEEDING REQUIREMENTS:
// 1. Levels: every 1,000 points the player levels up and earns a new title
//    (Beginner, Seeker, Disciple, ... Eternal Champion). The menu shows the
//    current level and how many points remain until the next one, and a
//    "LEVEL UP!" message appears when a new level is reached.
// 2. Negative goals: a fourth goal type for bad habits. Recording one subtracts
//    points instead of adding them. It inherits from Goal and overrides
//    RecordEvent, IsComplete, GetDetailsString, and GetStringRepresentation.
// 3. Friendlier input: invalid menu choices, goal numbers, and number entries
//    show a helpful message instead of crashing, and recording an already
//    completed goal does not give extra points.

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
