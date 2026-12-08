using System;
using System.Linq.Expressions;

class Program
{
    static void Main(string[] args)
    {
        //Assignment a1 = new Assignment("Aba", "Drawing");
        //Console.WriteLine(a1.GetSummary());

        MathAssignment a2 = new MathAssignment("Jess","Derivatives","Book 5: Calculating","Find the derivative of 58c.");
        Console.WriteLine(a2.GetSummary());
        Console.WriteLine(a2.GetHomeworkList());

        WritingAssignment a3 = new WritingAssignment("Happy", "Children's book", "The Pretty Fairy");
        Console.WriteLine(a3.GetSummary());
        Console.WriteLine(a3.GetWritingInformation());
    }
}