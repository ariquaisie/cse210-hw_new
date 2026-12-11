using System;
using System.Collections.Generic;

public class Program
{
    public static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();
        Running r1 = new Running("12/1/2026", 50, 5);
        Cycling c1 = new Cycling("12/1/2026", 60, 20);
        Swimming s1 = new Swimming("12/1/2026", 40, 30);
        activities.Add(r1);
        activities.Add(c1);
        activities.Add(s1);
        foreach (Activity activity in activities)
        {
            Console.WriteLine("\n-----------------------------");
            Console.WriteLine(activity.GetSummary());
            Console.WriteLine("-----------------------------\n");
        }
    }
}