class Menu
{
    public int ProcessMenu()
    {

        int response = 0;

        while (response < 1 || response > 4)
        {
            Console.WriteLine("Welcome to the Mindfulness Program");
            Console.WriteLine("You can do a breathing, reflecting, or listing activity");
            Console.WriteLine("1. Start breathing activity. ");
            Console.WriteLine("2. Start reflecting activity. ");
            Console.WriteLine("3. Start listing activity.  ");
            Console.WriteLine("4. Quit. ");
            Console.WriteLine("> ");

            response = int.Parse(Console.ReadLine());
        }

        return response;
    }
}