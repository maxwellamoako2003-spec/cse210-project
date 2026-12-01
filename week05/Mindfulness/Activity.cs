
using System;
using System.Threading;

public class Activity
{
    // Private fields protect the data inside this class.
    private string _name;
    private string _description;
    private int _duration;

    protected string Name
    {
        get { return _name; }
        set { _name = value; }
    }

    protected string Description
    {
        get { return _description; }
        set { _description = value; }
    }

    protected int Duration
    {
        get { return _duration; }
    }

    public Activity()
    {
        _name = "";
        _description = "";
        _duration = 0;
    }

    public void DisplayStartingMessage()
    {
        Console.WriteLine($"Welcome to the {_name} Activity.");
        Console.WriteLine(_description);
        Console.Write("How long, in seconds, would you like for your session? ");
        _duration = int.Parse(Console.ReadLine());

        Console.WriteLine("\nGet ready...");
        ShowSpinner(3);
        Console.WriteLine();
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine("\nWell done!");
        ShowSpinner(2);

        Console.WriteLine($"You completed {_duration} seconds of the {_name} Activity.");
        ShowSpinner(2);
        Console.WriteLine();
    }

    public void ShowSpinner(int seconds)
    {
        string[] symbols = { "|", "/", "-", "\\" };

        for (int i = 0; i < seconds * 4; i++)
        {
            Console.Write(symbols[i % 4]);
            Thread.Sleep(250);
            Console.Write("\b");
        }
    }

    public void ShowCountDown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }
}
