using System;
using System.Collections.Generic;
class Comment
{
    private string _commenter;
    private string _commentText;
    public Comment(string name, string text)
    {
        _commenter=name;
        _commentText=text;
    }
    public string GetComment()
    {
        return _commenter + ": " + _commentText;
    }
}