using System;
using System.Collections.Generic;
using System.Threading;

class Listing : Activity
{
    private List<string> _prompts;
    private List<string> _answers;
    private Random _random;
    public Listing(int duration) : base("listing ","\nThis activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area. \n", duration)
    {
        _random = new Random();
        _answers = new List<string>();
        _prompts = new List<string>
        {
            "Who are people that you appreciate?",
            "What are personal strengths you have?",
            "Who are people that you have helped recently?",
            "When have you felt the Holy Ghost this month?",
            "What are things that you are grateful for?",
            "Who are people that you admire?",
            "What are some good things about your life?"
        };
    }
    public void Run()
    {
        Console.WriteLine("Consider the following prompt:");
        int promptIndex = _random.Next(_prompts.Count);
        Console.WriteLine(_prompts[promptIndex]);
        Console.WriteLine("\nGet ready...");
        Thread.Sleep(3000);
        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());
        Console.WriteLine("\nStart listing your answers!");
        while (DateTime.Now < endTime)
        {
            endTime = endTime.Add(PauseActivity());
            if (DateTime.Now >= endTime)
            {
                break;
            }
            Console.Write("> ");
            string answer = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(answer))
            {
                _answers.Add(answer);
            }
        }
        Console.WriteLine("\nYou listed " + _answers.Count + " items!");
    }
}