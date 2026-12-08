using System;
using System.Collections.Generic;
using System.Threading;

class Reflection : Activity
{
    private List<string> _prompts;
    private List<string> _questions;
    private Random _random;
    public Reflection(int duration) : base("reflection ","\nThis activity will help you reflect on times in your life when you have shown strength and resilience. \nThis will help you recognize the power you have and how you can use it in other aspects of your life. \n", duration)
    {
        _random = new Random();
        _prompts = new List<string>
        {
            "Think of a time when you stood up for someone else.",
            "Think of a time when you did something difficult.",
            "Think of a time when you helped someone in need.",
            "Think of a time when you accomplished something important.",
            "Think of a time when you showed courage."
        };
        _questions = new List<string>
        {
            "Why was this experience meaningful to you?",
            "How did you feel during this experience?",
            "What did you learn about yourself?",
            "What made this experience difficult?",
            "How did you overcome the challenge?",
            "What can you learn from this experience?",
            "How can you use this experience in the future?"
        };
    }
    public void Run()
    {
        Console.WriteLine("Consider the following prompt:");
        int promptIndex = _random.Next(_prompts.Count);
        Console.WriteLine(_prompts[promptIndex]);
        Console.WriteLine("\nGet ready...");
        Thread.Sleep(3000);
        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(GetDuration());
        while (DateTime.Now < endTime)
        {
            endTime = endTime.Add(PauseActivity());
            if (DateTime.Now >= endTime)
            {
                break;
            }
            int questionIndex = _random.Next(_questions.Count);
            Console.WriteLine("\n" + _questions[questionIndex]);
            Console.Write("Your answer: ");
            string answer = Console.ReadLine();
        }
        Console.WriteLine("\nTime is up!");
    }
}