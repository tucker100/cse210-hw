using System;
using System.Collections.Generic;

// EXCEEDING REQUIREMENTS:
// 1. No repeated prompts or questions: the Reflecting and Listing activities never show the same prompt or question again until every one in the list has been
//    used once in that session (see GetUnusedRandomItem in Activity.cs).
// 2. Session log: the program keeps count of how many times each activity was completed during the session and shows the totals when the user quits.
// 3. Input checking: the duration must be a whole number greater than 0, and an invalid menu choice shows a friendly message instead of crashing.

class Program
{
    static void Main(string[] args)
    {
        BreathingActivity breathing = new BreathingActivity();
        ReflectingActivity reflecting = new ReflectingActivity();
        ListingActivity listing = new ListingActivity();

        Dictionary<string, int> activityLog = new Dictionary<string, int>
        {
            { breathing.GetName(), 0 },
            { reflecting.GetName(), 0 },
            { listing.GetName(), 0 }
        };

        string choice = "";

        while (choice != "4")
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine() ?? "4";

            if (choice == "1")
            {
                breathing.Run();
                activityLog[breathing.GetName()]++;
            }
            else if (choice == "2")
            {
                reflecting.Run();
                activityLog[reflecting.GetName()]++;
            }
            else if (choice == "3")
            {
                listing.Run();
                activityLog[listing.GetName()]++;
            }
            else if (choice != "4")
            {
                Console.WriteLine("Please choose 1, 2, 3, or 4.");
                breathing.ShowSpinner(2);
            }
        }

        Console.WriteLine();
        Console.WriteLine("Session summary:");
        foreach (KeyValuePair<string, int> entry in activityLog)
        {
            Console.WriteLine($"  {entry.Key}: completed {entry.Value} time(s)");
        }
        Console.WriteLine("Thank you for taking time to be mindful. Goodbye!");
    }
}