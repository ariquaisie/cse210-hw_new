using System;
using System.Collections.Generic;
class Video
{
    private string _title;
    private string _author;
    private int _length;
    private List<Comment> _comments;
    public Video(string title, string author, int length, List<Comment> comments)
    {
        _title=title;
        _author=author;
        _length=length;
        _comments=comments;
    }
    public int GetCommentCount()
    {
        return _comments.Count;
    }
    public void AddComment(Comment comment)
    {
        _comments.Add(comment);
    }
    public void Display()
    {
        Console.WriteLine($"Video: {_title} \nAuthor: {_author} \nLength:{_length} seconds \nNumber of comments: {GetCommentCount()}\n\nThe comments are: ");

        foreach (Comment comment in _comments)
        {
            Console.WriteLine(comment.GetComment());
        }
    }
}