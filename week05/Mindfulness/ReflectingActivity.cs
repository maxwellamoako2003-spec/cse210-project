
using System;
using System.Collections.Generic;

public class ReflectingActivity : Activity
{
    private List<string> _prompts;
    private List<string> _questions;
    private Random _random;

    public ReflectingActivity()
    {
        Name = "Reflecting";
        Description = "This activity will help you reflect on meaningful experiences and recognize your personal strengths.";

        _random = new Random();

        _prompts = new List<string>
        {
            "Think of a time when you helped someone.",
            "Think of a time when you showed courage.",
            "Think of a time when you learned something new."
        };

        _questions = new List<string>
        {
            "Why was this experience meaningful?",
            "How did you feel during this experience?",
            "What did you learn from it?",
            "What strengths did you demonstrate?",
            "How can you use this experience in the future?"
        };
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine("\nConsider the following prompt:");
        Console.WriteLine(GetRandomPrompt());

        Console.WriteLine("\nWhen you have something in mind, consider these questions:");

        List<string> unusedQuestions = new List<string>(_questions);
        DateTime endTime = DateTime.Now.AddSeconds(Duration);

        while (DateTime.Now < endTime)
        {
            if (unusedQuestions.Count == 0)
            {
                unusedQuestions = new List<string>(_questions);
            }

            int index = _random.Next(unusedQuestions.Count);
            string question = unusedQuestions[index];

            unusedQuestions.RemoveAt(index);

            Console.WriteLine($"\n{question}");

            int remaining = (int)Math.Ceiling((endTime - DateTime.Now).TotalSeconds);

            if (remaining > 0)
            {
                ShowSpinner(Math.Min(3, remaining));
            }
        }

        DisplayEndingMessage();
    }

    public string GetRandomPrompt()
    {
        List<string> unusedPrompts = new List<string>(_prompts);
        int index = _random.Next(unusedPrompts.Count);
        return unusedPrompts[index];
    }
}
