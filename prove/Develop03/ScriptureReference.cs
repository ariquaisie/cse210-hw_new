public class ScriptureReference
{
    private string _scriptureName;
    private int _chapter;
    private int _startVerse;
    private int _endVerse;

    public ScriptureReference(string name, int chapter, int verse)
    {
        _scriptureName = name;
        _chapter = chapter;
        _startVerse = verse;
        _endVerse = verse;
    }

    public ScriptureReference(string name, int chapter, int startVerse, int endVerse)
    {
        _scriptureName = name;
        _chapter = chapter;
        _startVerse = startVerse;
        _endVerse = endVerse;
    }

    public string GetScriptureReference()
    {
        if (_startVerse == _endVerse)
        {
            return $"{_scriptureName} {_chapter}:{_startVerse}";
        }
        else
        {
            return $"{_scriptureName} {_chapter}:{_startVerse}-{_endVerse}";   
        }
    }
}