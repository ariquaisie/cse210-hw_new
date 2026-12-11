using System;

public abstract class Activity
{
    private string _date;
    private int _length;
    public Activity(string date, int length)
    {
        _date = date;
        _length = length;
    }
    public string GetDate()
    {
        return _date;
    }
    public int GetLength()
    {
        return _length;
    }
    public double GetMiles()
    {
        return GetDistance() * 0.62;
    }
    public double GetMilesPerHour()
    {
        return GetSpeed() * 0.62;
    }
    public double GetMinutesPerMile()
    {
        return GetPace() / 0.62;
    }
    public double GetKilometers()
    {
        return GetDistance();
    }
    public virtual double GetDistance()
    {
        return 0;
    }
    public virtual double GetSpeed()
    {
        return 0;
    }
    public virtual double GetPace()
    {
        return 0;
    }
    public abstract string GetSummary();
}