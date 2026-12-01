
using System;
using System.Collections.Generic;

public class ListingActivity : Activity
{
    private int _count;
    private List<string> _prompts;
    private List<string> _unusedPrompts;
    private Random _random;

    public ListingActivity()
    {
        Name = "Listing";
        Description = "This activity will help you reflect on the good things in your life.";

        _count = 0;
        _random = new Random();

        _prompts = new List<string>
        {
            "Who are people that you appreciate?",
            "What are your personal strengths?",
            "Who have you helped recently?",
            "What are things you are grateful for?",
            "What are some good memories you have?"
        };

        _unusedPrompts = new List<string>(_prompts);
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine("\nList as many responses as you can to the following prompt:");
        Console.WriteLine(GetRandomPrompt());

        Console.WriteLine("\nGet ready...");
        ShowCountDown(5);

        List<string> responses = GetListFromUser();

        Console.WriteLine($"\nYou listed {_count} items.");

        DisplayEndingMessage();
    }

    public string GetRandomPrompt()
    {
        if (_unusedPrompts.Count == 0)
        {
            _unusedPrompts = new List<string>(_prompts);
        }

        int index = _random.Next(_unusedPrompts.Count);
        string prompt = _unusedPrompts[index];

        _unusedPrompts.RemoveAt(index);

        return prompt;
    }

    public List<string> GetListFromUser()
    {
        List<string> responses = new List<string>();

        Console.WriteLine("\nStart listing your answers:");

        DateTime startTime = DateTime.Now;

        while ((DateTime.Now - startTime).TotalSeconds < Duration)
        {
            Console.Write("> ");
            string answer = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(answer))
            {
                responses.Add(answer);
                _count++;
            }
        }

        return responses;
    }
}
