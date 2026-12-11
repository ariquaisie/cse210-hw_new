using System;

public class Running : Activity
{
    private double _speed;
    public Running(string date, int length, double speed) : base(date, length)
    {
        _speed = speed;
    }
    public override double GetDistance()
    {
        return _speed * (GetLength() / 60.0);
    }
    public override double GetSpeed()
    {
        return _speed;
    }
    public override double GetPace()
    {
        return 60.0 / _speed;
    }
    public override string GetSummary()
    {
        return GetDate() + " Running (" + GetLength() + " min)\n" + "Distance: " + GetKilometers().ToString("F2") + " km (" + GetMiles().ToString("F2") + " miles)\n" + "Speed: " + GetSpeed().ToString("F2") + " kph (" + GetMilesPerHour().ToString("F2") + " mph)\n" + "Pace: " + GetPace().ToString("F2") + " min/km (" + GetMinutesPerMile().ToString("F2") + " min/mile)";
    }
}