using System;
using System.Collections.Generic;
using System.IO;

class Goals
{
    private List<BaseGoal> _goals;
    private string _filename;
    private int _totalScore;
    public Goals(List<BaseGoal> goals, string name, int score)
    {
        _goals = goals;
        _filename = name;
        _totalScore = score;
    }
    public void AddGoal(BaseGoal goal)
    {
        _goals.Add(goal);
    }
    public void LoadGoals()
    {
        _goals.Clear();
        string[] lines = File.ReadAllLines(_filename);
        if (lines.Length == 0)
        {
            _totalScore = 0;
            return;
        }
        _totalScore = int.Parse(lines[0]);
        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split('|');
            string goalType = parts[0];
            if (goalType == "Simple Goal")
            {
                SimpleGoal goal = new SimpleGoal(
                    parts[1], parts[2],
                    int.Parse(parts[3]),
                    bool.Parse(parts[4]));
                _goals.Add(goal);
            }
            else if (goalType == "Eternal Goal")
            {
                EternalGoal goal = new EternalGoal(
                    parts[1], parts[2],
                    int.Parse(parts[3]),
                    bool.Parse(parts[4]),
                    int.Parse(parts[5]));
                _goals.Add(goal);
            }
            else if (goalType == "Checklist Goal")
            {
                CheckListGoal goal = new CheckListGoal(
                    parts[1], parts[2],
                    int.Parse(parts[3]),
                    bool.Parse(parts[4]),
                    int.Parse(parts[5]),
                    int.Parse(parts[6]),
                    int.Parse(parts[7]));
                _goals.Add(goal);
            }
        }
    }
    public void SaveGoals()
    {
        using (StreamWriter outputFile = new StreamWriter(_filename))
        {
            outputFile.WriteLine(_totalScore);
            foreach (BaseGoal goal in _goals)
            {
                outputFile.WriteLine(goal.GetFileSystemString());
            }
        }
    }
    public void DisplayGoals()
    {
        int number = 1;
        foreach (BaseGoal goal in _goals)
        {
            Console.WriteLine($"{number}. {goal.GetConsoleString()}");
            number++;
        }
    }
    public void DisplayScore()
    {
        Console.WriteLine($"\nYou have {_totalScore} points.\n");
    }
    public void SetFileName(string filename)
    {
        _filename = filename;
    }
    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You don't have any goals yet.");
            return;
        }
        DisplayGoals();
        Console.Write("Which goal do you want to record? ");
        if (int.TryParse(Console.ReadLine(), out int number))
        {
            if (number >= 1 && number <= _goals.Count)
            {
                BaseGoal goal = _goals[number - 1];
                int points = goal.RecordEvent();
                _totalScore += points;
                Console.WriteLine($"You earned {points} points!");
            }
            else
            {
                Console.WriteLine("Invalid goal number.");
            }
        }
        else
        {
            Console.WriteLine("Please enter a valid number.");
        }
    }
}