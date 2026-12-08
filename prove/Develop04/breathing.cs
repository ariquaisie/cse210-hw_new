using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

class Breathing : Activity
{
    private string _breathin;
    private string _breathout;

    public Breathing (int duration) : base ("breathing ", "\nThis activity will help you relax by walking your through breathing in and out slowly. \nClear your mind and focus on your breathing.\n", duration)
    {
        _breathin="Breathe in ...";
        _breathout="Breathe out ...";
    }
    public void Run()
    {
        int time = 0;
        Console.WriteLine("\nStart your breathing exercise!");
        Thread.Sleep(3000);
        Console.WriteLine("\nSit up straight in a relaxing position");
        Thread.Sleep(3000);
        Console.WriteLine("\nPut your hands on your leg or table face flat either on your palm or the back of your hands, whichever is more comfortable.");
        Thread.Sleep(3000);
        Console.WriteLine("How long do you want each brathing time to last (Write your answer in seconds less than your total time): ");
        string log = Console.ReadLine();
        time = int.Parse(log);
        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());
        while (DateTime.Now < endTime)
        {
            endTime = endTime.Add(PauseActivity());
            if (DateTime.Now >= endTime)
            {
                break;
            }
            Console.Write("> ");
            Console.WriteLine(_breathin);
            CountDown(time, endTime);
            if (DateTime.Now >= endTime)
            {
                Console.WriteLine("Breathe out");
                Thread.Sleep(2000);
                break;
            } 
            Console.WriteLine(_breathout); 
            CountDown (time, endTime);
        }
    }
    private void CountDown(int sec, DateTime endTime)
    {
        for (int i = sec; i > 0 && DateTime.Now < endTime; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }
}