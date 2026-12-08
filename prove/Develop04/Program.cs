using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        Menu myMenu = new Menu();
        int choose = 0;
        int sec = 0;
        do
        {
            choose = myMenu.ProcessMenu();

            if (choose != 4)
            {
                Console.WriteLine("How long do you want to practice (Write your answer in seconds): ");
                string nxt = Console.ReadLine();
                sec = int.Parse(nxt);
            }
            
            if (choose == 1)
            {
                Breathing a1 = new Breathing(sec);
                Console.WriteLine(a1.GetIntroMessage());
                Thread.Sleep(3000);
                a1.Run();
                a1.GetOutMessage();
                Thread.Sleep(3000);
            }
            else if (choose == 2)
            {
                Reflection a2 = new Reflection(sec);
                Console.WriteLine(a2.GetIntroMessage());
                Thread.Sleep(3000);
                a2.Run();
                a2.GetOutMessage();
                Thread.Sleep(3000);
            }
            else if (choose == 3)
            {
                Listing a3 = new Listing(sec);
                Console.WriteLine(a3.GetIntroMessage());
                Thread.Sleep(3000);
                a3.Run();
                a3.GetOutMessage();
                Thread.Sleep(3000);
            }
            else if (choose == 4)
            {
                Console.WriteLine("Goodbye"); 
                break;
            }
            else
            {
                Console.WriteLine("Please enter a correct number");
            }
        }while (choose != 4);
    }
}