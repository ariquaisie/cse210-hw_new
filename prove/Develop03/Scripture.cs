using System;
using System.Collections.Generic;
class Scripture
{
    private List<Word> _words;
     private ScriptureReference _reference;

    public Scripture(string bookName, int chapter, int verse, string text)
    {
        _reference = new ScriptureReference(bookName, chapter, verse);
        _words = ConvertToWordList(text);
    }
    public Scripture (string bookName, int chapter, int startVerse, int endVerse, string text)
    {
        _reference = new ScriptureReference(bookName, chapter, startVerse, endVerse);
        _words = ConvertToWordList(text);
    }
    public void ShowScripture()
    {
        Console.WriteLine(_reference.GetScriptureReference());

        foreach (Word word in _words)
        {
            word.Display();
        }

        Console.WriteLine();
    }
    public void HideRandomWords(int number)
    {
        Random random = new Random();
        List<Word> visibleWords = new List<Word>();

        foreach (Word word in _words)
        {
            if (!word.IsHidden())
            {
                visibleWords.Add(word);
            }
        }
        int wordsToHide = Math.Min(number, visibleWords.Count);
        for (int i = 0; i < wordsToHide; i++)
        {
            int index = random.Next(visibleWords.Count);
            visibleWords[index].Hide();
            visibleWords.RemoveAt(index);
        }
    }
    public bool AllWordsHidden()
    {
        foreach (Word word in _words)
        {
            if (!word.IsHidden())
            {
                return false;
            }
        }

        return true;
    }
    /***************************************************************
    * ConvertToWordList() - this method will recieve a string parmater,
    * which is a paragraph of text.  It will split that text into words
    * and add those words to a List<word> and return the list
    *****************************************************************/
    private List<Word> ConvertToWordList(string text)
    {
        List<Word> tempWordList = new List<Word>();
        string[] tempWords = text.Split(' ');
        foreach(string w in tempWords)
        {
            Word tempWord = new Word(w);
            tempWordList.Add(tempWord);
        }

        return tempWordList;
    }

}