using System;
namespace Task1
{
    class Program
    {
        static void Main(string[] args)
        {

            /* 
             Task 1!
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
             Task 3!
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
             Task 4!
            */

            // Life of Pi.
            const double Pi = 3.14159;

            // Circle radius.
            double radius = 5;

            // Area of a circle calculation.
            double area = Pi * radius * radius;

             /* 
             Task 5!
            */

            // Asks for a name.
            Console.WriteLine("Enter a name:");
            String name2 = Console.ReadLine();

            // Asks for a population.
            Console.WriteLine("Enter a population:");
            long population = long.Parse(Console.ReadLine());

            // Asks for a temperature.
            Console.WriteLine("Enter the temparature in Celsius:");
            double temp = double.Parse(Console.ReadLine());

            // Asks if the user is a student.
            Console.WriteLine("Are you a student? (True/False):");
            bool isStudent = bool.Parse(Console.ReadLine());

            // Console replies with the year, name and favorite color.
            Console.WriteLine("======Task 1=====");
            Console.WriteLine("The year is " + year);
            Console.WriteLine("Your name is: " + name);
            Console.WriteLine("Your favorite color is: " + color);
            Console.WriteLine("======Task 3=====");
            Console.WriteLine("Your age is: " + name);
            Console.WriteLine("Your height is: " + height);
            Console.WriteLine("Your favorite letter is: " + letter);
            Console.WriteLine("Do you like programming?" + Programmer);
            Console.WriteLine("======Task 4=====");
            Console.WriteLine("The area of a circle with a radius of" + radius + " is " + area + ".");
            Console.WriteLine("======Task 5=====");
            Console.WriteLine("A person's name is " + name2 + ".");
            Console.WriteLine("The population of a city is " + population + ".");
            Console.WriteLine("The temperature is " + temp + " degrees Celsius.");
            Console.WriteLine("Is the person a student? " + isStudent);

        }
    }
}