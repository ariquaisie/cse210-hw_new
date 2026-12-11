using System;

public class Cycling : Activity
{
    private double _distance;
    public Cycling(string date, int length, double distance) : base(date, length)
    {
        _distance = distance;
    }
    public override double GetDistance()
    {
        return _distance;
    }
    public override double GetSpeed()
    {
        return 60.0 * _distance / GetLength();
    }
    public override double GetPace()
    {
        return GetLength() / _distance;
    }
    public override string GetSummary()
    {
        return GetDate() + " Cycling (" + GetLength() + " min)\n" + "Distance: " + GetKilometers().ToString("F2") + " km (" + GetMiles().ToString("F2") + " miles)\n" + "Speed: " + GetSpeed().ToString("F2") + " kph (" + GetMilesPerHour().ToString("F2") + " mph)\n" + "Pace: " + GetPace().ToString("F2") + " min/km (" + GetMinutesPerMile().ToString("F2") + " min/mile)";
    }
}