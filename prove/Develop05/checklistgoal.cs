using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;

class CheckListGoal : BaseGoal
{
    private int _numberOfCompletions;
    private int _maxGoals;
    private int _bonusPoints;
    public CheckListGoal(string name, string description, int points, bool status, int completions, int max, int bonus) : base(name, description, points, status, "Checklist Goal")
    {
        _numberOfCompletions = completions;
        _maxGoals = max;
        _bonusPoints = bonus;
    }
    public override int RecordEvent()
    {
        if (_numberOfCompletions < _maxGoals)
        {
            _numberOfCompletions++;
            if (_numberOfCompletions == _maxGoals)
            {
                MarkComplete();
                return GetPoints() + _bonusPoints;
            }
            return GetPoints();
        }
        return 0;
    }
    public override string GetConsoleString()
    {
        string status = GetStatus() ? "[X]" : "[ ]";
        return $"{status} {GetName()} ({GetDescription()}) ... " + $"Completed {_numberOfCompletions}/{_maxGoals} times";
    }
    public override string GetFileSystemString()
    {
        return $"Checklist Goal|{GetName()}|{GetDescription()}|" + $"{GetPoints()}|{GetStatus()}|{_numberOfCompletions}|" + $"{_maxGoals}|{_bonusPoints}";
    }
}