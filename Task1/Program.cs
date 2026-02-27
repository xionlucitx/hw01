using System;
namespace Task1
{
    class Program
    {
        static void Main(string[] args)
        {

            // Gets the current year.
            int year = DateTime.Now.Year;

            // Asks for the users name.
            Console.WriteLine("what is your name?");
            string name = Console.ReadLine();

            // Asks for the users favorite color.
            Console.WriteLine("what is your favorite color?"); 
            string color = Console.ReadLine();
            
            /*
                User variables are year, name and color.
                Below is the console reply.
            */

            // Console replies with the year, name and favorite color.
            Console.WriteLine("The year is " + year);
            Console.WriteLine("Your name is: " + name);
            Console.WriteLine("Your favorite color is: " + color);

        }
    }
}