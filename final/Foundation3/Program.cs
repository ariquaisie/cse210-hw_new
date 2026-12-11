using System;

public class Program
{
    public static void Main(string[] args)
    {
        Address lectureAddress = new Address("123 Main St", "Rexburg", "Idaho", "USA");
        Address receptionAddress = new Address("456 N So W St", "Rexburg", "Idaho", "USA");
        Address outdoorAddress = new Address("789 Park Avenue", "Rexburg", "Idaho", "USA");
        Lecture lecture = new Lecture("C# Class", "Polymorphism", "11/27/2026", "9:00 - 10:00 AM", lectureAddress, "Brother Helmp", 25);
        Reception reception = new Reception("Wedding Reception", "Eat, dance, watch the performances and have fun", "09/24/2025", "4:00 PM", receptionAddress, "myrsvp@gmail.com");
        OutdoorGathering outdoor = new OutdoorGathering("Girls Picnic", "Eating and chatting and playing in the park", "06/27/2026", "1:00 PM", outdoorAddress, "Sunny, 73 degrees");
        Console.WriteLine("\n-----------------------------------------\n");
        Console.WriteLine("===== LECTURE =====\n------------------------------------\n");
        Console.WriteLine(lecture.GetStandardDetails());
        Console.WriteLine("\n-----------------------------------------\n");
        Console.WriteLine(lecture.GetFullDetails());
        Console.WriteLine("\n-----------------------------------------\n");
        Console.WriteLine(lecture.GetShortDescription());
        Console.WriteLine("\n-----------------------------------------\n");
        Console.WriteLine("\n===== RECEPTION =====\n------------------------------------\n");
        Console.WriteLine(reception.GetStandardDetails());
        Console.WriteLine("\n-----------------------------------------\n");
        Console.WriteLine(reception.GetFullDetails());
        Console.WriteLine("\n-----------------------------------------\n");
        Console.WriteLine(reception.GetShortDescription());
        Console.WriteLine("\n-----------------------------------------\n");
        Console.WriteLine("\n===== OUTDOOR GATHERING =====\n-----------------------------------\n");
        Console.WriteLine(outdoor.GetStandardDetails());
        Console.WriteLine("\n-----------------------------------------\n");
        Console.WriteLine(outdoor.GetFullDetails());
        Console.WriteLine("\n-----------------------------------------\n");
        Console.WriteLine(outdoor.GetShortDescription());
        Console.WriteLine("\n-----------------------------------------\n");
    }
}