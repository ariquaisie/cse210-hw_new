using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void DisplayDailyMotivation()
    {
        string[] motivations =
        {
            "Small steps every day lead to big results!",
            "Don't give up. Great things take time!",
            "Believe in yourself and keep moving forward!",
            "Every goal you complete is a victory!",
            "Your future is created by what you do today!",
            "Progress, not perfection!",
            "You are stronger than your excuses!",
            "Keep going! You are closer than you think!"
        };

        int day = DateTime.Today.DayOfYear;
        int index = day % motivations.Length;

        Console.WriteLine("\n********************************");
        Console.WriteLine("       DAILY MOTIVATION");
        Console.WriteLine("********************************");
        Console.WriteLine(motivations[index]);
        Console.WriteLine("********************************\n");
    }
    static void Main(string[] args)
    {
        Menu menu = new Menu();
        DisplayDailyMotivation();
        Goals goals = new Goals(new List<BaseGoal>(), "", 0);
        int response = 0;
        while (response != 6)
        {
            goals.DisplayScore();
            response = menu.DisplayMenu();
            if (response == 1)
            {
                int goalType = menu.DisplayCreateGoalMenu();
                Console.Write("What is the name of your goal? ");
                string name = Console.ReadLine();
                Console.Write("What is a short description of it? ");
                string description = Console.ReadLine();
                Console.Write("What is the amount of points associated with this goal? ");
                int points = int.Parse(Console.ReadLine());
                if (goalType == 1)
                {
                    SimpleGoal goal = new SimpleGoal(name, description, points, false);
                    goals.AddGoal(goal);
                }
                else if (goalType == 2)
                {
                    EternalGoal goal = new EternalGoal(name, description, points, false, 0);
                    goals.AddGoal(goal);
                }
                else if (goalType == 3)
                {
                    Console.Write("How many times does this goal need to be completed? ");
                    int maxGoals = int.Parse(Console.ReadLine());
                    Console.Write("How many bonus points should be awarded? ");
                    int bonusPoints = int.Parse(Console.ReadLine());
                    CheckListGoal goal = new CheckListGoal(name, description, points, false, 0, maxGoals, bonusPoints);
                    goals.AddGoal(goal);
                }
            }
            else if (response == 2)
            {
                goals.DisplayGoals();
            }
            else if (response == 3)
            {
                Console.Write("Enter the filename to save your goals: ");
                string filename = Console.ReadLine();
                goals.SetFileName(filename);
                goals.SaveGoals();
                Console.WriteLine("Goals saved successfully!");
            }
            else if (response == 4)
            {
                Console.Write("Enter the filename to load your goals: ");
                string filename = Console.ReadLine();
                goals.SetFileName(filename);
                if (File.Exists(filename))
                {
                    goals.LoadGoals();
                    Console.WriteLine("Goals loaded successfully!");
                }
                else
                {
                    Console.WriteLine("The file does not exist.");
                }
            }
            else if (response == 5)
            {
                goals.RecordEvent();
            }
        }
        Console.WriteLine("Goodbye!");
    }
}