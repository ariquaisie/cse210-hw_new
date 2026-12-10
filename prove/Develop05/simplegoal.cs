using System;
using System.Collections.Generic;
using System.Diagnostics;

class SimpleGoal : BaseGoal
{
    public SimpleGoal(string name, string description, int points, bool status) : base(name, description, points, status, "Simple Goal")
    {
    }
    public override int RecordEvent()
    {
        if (!GetStatus())
        {
            MarkComplete();
            return GetPoints();
        }
        return 0;
    }
}