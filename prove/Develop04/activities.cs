using System;
using System.Threading;

class Activity
{
    private string _name;
    private string _description;
    private int _duration;
    private TimeSpan _pauseTime;
    public Activity(string name, string description, int duration)
    {
        _name = name;
        _description = description;
        _duration = duration;
        _pauseTime = TimeSpan.Zero;
    }
    public int GetDuration()
    {
        return _duration;
    }
    public TimeSpan PauseActivity()
    {
        if (Console.KeyAvailable)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Spacebar)
            {
                DateTime pauseStart = DateTime.Now;
                Console.WriteLine("\nActivity paused. Press SPACEBAR to continue.");
                while (true)
                {
                    Console.Write("\rPaused   ");
                    Thread.Sleep(500);
                    Console.Write("\rPaused.  ");
                    Thread.Sleep(500);
                    Console.Write("\rPaused.. ");
                    Thread.Sleep(500);
                    Console.Write("\rPaused...");
                    Thread.Sleep(500);
                    if (Console.KeyAvailable)
                    {
                        ConsoleKeyInfo resumeKey = Console.ReadKey(true);
                        if (resumeKey.Key == ConsoleKey.Spacebar)
                        {
                            break;
                        }
                    }
                }
                TimeSpan pauseDuration = DateTime.Now - pauseStart;
                _pauseTime += pauseDuration;
                Console.WriteLine("\nActivity resumed!");
                return pauseDuration;
            }
        }
        return TimeSpan.Zero;
    }
    public string GetIntroMessage()
    {
        return "Welcome to the " + _name + " activity. " + _description + " We will practice for " + _duration + " seconds.";
    }
    public void GetOutMessage()
    {
        Console.WriteLine("You've done a good job!");
        Thread.Sleep(3000);
        Console.WriteLine("You completed the " + _name + " activity.");
        Thread.Sleep(3000);
        Console.WriteLine("You practiced for " + _duration + " seconds and paused for a total time of " + (int)_pauseTime.TotalSeconds + " seconds.");
        Thread.Sleep(3000);
    }
}