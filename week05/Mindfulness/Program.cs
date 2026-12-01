
using System;

class Program
{
    static void Main(string[] args)
    {
        string choice = "";

        // Creativity features:
        // 1. Reflection questions are randomly selected without repetition
        //   until all questions have been used in the session.
        // 2. Listing prompts are randomly selected without repetition
        //    until all prompts have been used.

        while (choice != "4")
        {
            Console.WriteLine("\nMenu Options:");
            Console.WriteLine("1. Start breathing activity");
            Console.WriteLine("2. Start reflecting activity");
            Console.WriteLine("3. Start listing activity");
            Console.WriteLine("4. Quit");
            Console.Write("Select a choice from the menu: ");

            choice = Console.ReadLine();

            if (choice == "1")
            {
                BreathingActivity activity = new BreathingActivity();
                activity.Run();
            }
            else if (choice == "2")
            {
                ReflectingActivity activity = new ReflectingActivity();
                activity.Run();
            }
            else if (choice == "3")
            {
                ListingActivity activity = new ListingActivity();
                activity.Run();
            }
            else if (choice != "4")
            {
                Console.WriteLine("Invalid choice. Please select 1, 2, 3, or 4.");
            }
        }

        Console.WriteLine("Thank you for using the Mindfulness Program!");
    }
}
