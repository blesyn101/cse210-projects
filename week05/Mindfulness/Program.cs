//enhancement: Reflection prompts are randomly selected withou repeating until all prompts have been used.
using System;

class Program
{
    static void Main(string[] args)
    {   
        //initialize choce to zero
        int choice = 0;

        //run the program as far as the user doesnt choose quite
        while (choice != 4)
        {
            Console.Clear();
            // Display menu
            Console.WriteLine("Menu Option: ");
            Console.WriteLine("1. Start Breathing Activity");
            Console.WriteLine("2. Start Reflecting Activity");
            Console.WriteLine("3. Start Listing Activity");
            Console.WriteLine("4. Quit");
            Console.WriteLine("Select a choice from the menu");

            // reads the user's choice and converts it to an integer.
            choice = int.Parse(Console.ReadLine());

            //check user choice
            if (choice == 1)
            {
                BreathingActivity breathingActivity = new BreathingActivity();
                breathingActivity.Run();
            }
            else if (choice == 2)
            {
                ReflectingActivity reflection =new ReflectingActivity();
                reflection.Run();
            }
            else if (choice == 3)
            {
                ListingActivity listing = new ListingActivity();
                listing.Run();
            }
            else if (choice == 4)
            {
                Console.WriteLine("Thank you for using the mindfulness program");
            }
            else
            {
                Console.WriteLine("Invalid choice. Please select 1-4");
            }

        }
        
        
    }
}