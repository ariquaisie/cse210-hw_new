using System;

class Program
{
    static void Main(string[] args)
    {
        List<Comment> comments = new List<Comment>();
        Comment c1 = new Comment("Sheryl", "Great drama need season 2");
        Comment c2 = new Comment("John", "Season 2 please");
        Comment c3 = new Comment("Mary", "Next part please");
        comments.Add(c1);
        comments.Add(c2);
        comments.Add(c3);

        Video v1 = new Video("The court can hear my thoughts", "DramaLab", 125, comments);
        v1.Display();
    }
}