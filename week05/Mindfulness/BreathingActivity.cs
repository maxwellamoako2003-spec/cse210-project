
using System;

public class BreathingActivity : Activity
{
    public BreathingActivity()
    {
        Name = "Breathing";
        Description = "This activity will help you relax by guiding you through slow breathing.";
    }

    public void Run()
    {
        DisplayStartingMessage();

        int elapsed = 0;
        bool breatheIn = true;

        while (elapsed < Duration)
        {
            int time = Math.Min(5, Duration - elapsed);

            if (breatheIn)
            {
                Console.WriteLine("\nBreathe in...");
            }
            else
            {
                Console.WriteLine("\nBreathe out...");
            }

            ShowCountDown(time);

            elapsed += time;
            breatheIn = !breatheIn;
        }

        DisplayEndingMessage();
    }
}
