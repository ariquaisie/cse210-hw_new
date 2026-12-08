using System;
using System.Drawing;

class Program
{
    static void Main(string[] args)
    {
        List<Shapes> shapes = new List<Shapes>();
        
        Square s1 = new Square ("Pink", 4);
        shapes.Add(s1);

        Rectangle s2 = new Rectangle ("Red", 2, 5);
        shapes.Add(s2);

        Circle s3 = new Circle ("Blue", 3);
        shapes.Add(s3);

        foreach (Shapes s in shapes)
        {
            string color = s.GetColor();
            double shape = s.GetArea();
            Console.WriteLine($"The {color} shape's area is {shape}.");
        }
    }
}