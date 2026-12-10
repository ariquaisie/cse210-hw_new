using System;
using System.Collections.Generic;

class BaseGoal
{
    private string _name;
    private string _description;
    private int _numberOfPoints;
    private bool _status;
    private string _goalType;
    public BaseGoal(string name, string description, int points, bool status, string goalType)
    {
        _name = name;
        _description = description;
        _numberOfPoints = points;
        _status = status;
        _goalType = goalType;
    }
    protected string GetName()
    {
        return _name;
    }
    protected string GetDescription()
    {
        return _description;
    }
    protected int GetPoints()
    {
        return _numberOfPoints;
    }
    protected bool GetStatus()
    {
        return _status;
    }
    protected string MarkComplete()
    {
        _status = true;
        return "[X]";
    }
    public virtual string GetConsoleString()
    {
        string status = _status ? "[X]" : "[ ]";
        return $"{status} {_name} ({_description})";
    }
    public virtual string GetFileSystemString()
    {
        return $"{_goalType}|{_name}|{_description}|{_numberOfPoints}|{_status}";
    }
    public virtual int RecordEvent()
    {
        if (!_status)
        {
            _status = true;
            return _numberOfPoints;
        }
        return 0;
    }
}