using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("How many words would you like to hide each time?");
        int number = int.Parse(Console.ReadLine());
        Scripture myScripture = new Scripture ("Moses", 1, 39, "Behold this is my work and my glory to bring to pass the immortality and eternal life of man.");
        string input = "";
        do
        {
            Console.Clear();
            myScripture.ShowScripture();
            if (myScripture.AllWordsHidden())
            {
                break;
            }
            Console.WriteLine();
            Console.WriteLine("Press Enter to continue or type 'quit' to finish.");
            input = Console.ReadLine();
            if (input == "quit")
            {
                break;
            }
            myScripture.HideRandomWords(number);
        } while (input != "quit");
        Console.Clear();
        myScripture.ShowScripture();
    }
}