using System;

class Menu
{
    public int DisplayMenu()
    {
        int response = 0;
        while (response < 1 || response > 6)
        {
            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Create new goal");
            Console.WriteLine("2. List goals");
            Console.WriteLine("3. Save goals");
            Console.WriteLine("4. Load goals");
            Console.WriteLine("5. Record Events");
            Console.WriteLine("6. Quit");
            Console.Write("> ");
            if (!int.TryParse(Console.ReadLine(), out response))
            {
                response = 0;
            }
        }
        return response;
    }
    public int DisplayCreateGoalMenu()
    {
        int response = 0;
        while (response < 1 || response > 3)
        {
            Console.WriteLine("The types of goals are:");
            Console.WriteLine("1. Simple Goal");
            Console.WriteLine("2. Eternal Goal");
            Console.WriteLine("3. Checklist Goal");
            Console.Write("> ");
            if (!int.TryParse(Console.ReadLine(), out response))
            {
                response = 0;
            }
        }
        return response;
    }
}