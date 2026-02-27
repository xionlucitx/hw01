using System;
namespace Task1
{
    class Program
    {
        static void Main(string[] args)
        {

            /* 
             Task 1
            */

            // Gets the current year.
            int year = DateTime.Now.Year;

            // Asks for the users name.
            Console.WriteLine("what is your name?");
            string name = Console.ReadLine();

            // Asks for the users favorite color.
            Console.WriteLine("what is your favorite color?"); 
            string color = Console.ReadLine();
            
             /* 
             Task 3
            */
            
            // Asks for the users age.
            Console.WriteLine("What is your age?");
            int age = int.Parse(Console.ReadLine());

            // Asks for the users height in meters.
            Console.WriteLine("What is your height in meters?");
            double height = double.Parse(Console.ReadLine());

            // Asks for the users favorite letter.
            Console.WriteLine("What is your favorite letter?");
            char letter = char.Parse(Console.ReadLine());

            // Asks if the user likes programming.
            Console.WriteLine("Do you like programming? (True/False)");
            bool Programmer = bool.Parse(Console.ReadLine());


            /*
                User variables are year, name and color.
                Below is the console reply.
            */

            // Console replies with the year, name and favorite color.
            Console.WriteLine("The year is " + year);
            Console.WriteLine("Your name is: " + name);
            Console.WriteLine("Your favorite color is: " + color);
            Console.WriteLine("Your age is: " + name);
            Console.WriteLine("Your height is: " + height);
            Console.WriteLine("Your favorite letter is: " + letter);
            Console.WriteLine("Do you like programming?" + Programmer);

        }
    }
}