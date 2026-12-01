using System;

public class BreathingActivity : Activity
{
    public BreathingActivity()
    {
        _name = "Breathing";
        _description = "This activity will help you relax by guiding you through slow breathing.";
    }

    public void Run()
    {
        DisplayStartingMessage();

        int elapsed = 0;
        bool breatheIn = true;

        while (elapsed < _duration)
        {
            int time = Math.Min(5, _duration - elapsed);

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