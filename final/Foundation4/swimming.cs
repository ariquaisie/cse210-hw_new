using System;

public class Swimming : Activity
{
    private int _laps;
    public Swimming(string date, int length, int laps) : base(date, length)
    {
        _laps = laps;
    }
    public override double GetDistance()
    {
        return _laps * 50 / 1000.0;
    }
    public override double GetSpeed()
    {
        return 60.0* GetDistance() / GetLength();
    }
    public override double GetPace()
    {
        return GetLength() / GetDistance();
    }
    public override string GetSummary()
    {
        return GetDate() + " Swimming (" + GetLength() + " min)\n" + "Distance: " + GetKilometers().ToString("F2") + " km (" + GetMiles().ToString("F2") + " miles)\n" + "Speed: " + GetSpeed().ToString("F2") + " kph (" + GetMilesPerHour().ToString("F2") + " mph)\n" + "Pace: " + GetPace().ToString("F2") + " min/km (" + GetMinutesPerMile().ToString("F2") + " min/mile)";
    }
}