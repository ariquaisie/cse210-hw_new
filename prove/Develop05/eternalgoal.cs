using System;
using System.Collections.Generic;
using System.Diagnostics;

class EternalGoal : BaseGoal
{
    private int _numberOfCompletions;
    public EternalGoal(string name, string description, int points, bool status, int completions) : base(name, description, points, status, "Eternal Goal")
    {
        _numberOfCompletions = completions;
    }
    public override int RecordEvent()
    {
        _numberOfCompletions++;
        return GetPoints();
    }
    public override string GetConsoleString()
    {
        return $"[ ] {GetName()} ({GetDescription()})";
    }
    public override string GetFileSystemString()
    {
        return $"Eternal Goal|{GetName()}|{GetDescription()}|{GetPoints()}|{GetStatus()}|{_numberOfCompletions}";
    }
}