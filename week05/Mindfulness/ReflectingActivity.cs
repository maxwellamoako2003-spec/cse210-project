using System;
using System.Collections.Generic;

public class ReflectingActivity : Activity
{
    private List<string> _prompts;
    private List<string> _questions;

    public ReflectingActivity()
    {
        _name = "Reflecting";
        _description = "This activity will help you reflect on meaningful experiences.";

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
            "What did you learn from it?"
        };
    }

    public void Run()
{
    DisplayStartingMessage();

    Console.WriteLine("\nPrepare to reflect on a meaningful experience.");
    ShowSpinner(3);

    Console.WriteLine("\nConsider this prompt:");
    DisplayPrompt();

    ShowSpinner(3);

    DisplayQuestions();

    DisplayEndingMessage();
}
    public string GetRandomPrompt()
    {
        Random random = new Random();
        int index = random.Next(_prompts.Count);
        return _prompts[index];
    }
    public string GetRandomQuestion()
    {
        Random random = new Random();
        int index = random.Next(_questions.Count);
        return _questions[index];
    }
    public void DisplayPrompt()
    {
        Console.WriteLine(GetRandomPrompt());
    }
    public void DisplayQuestions()
    {
        foreach (string question in _questions)
        {
            Console.WriteLine(question);
            ShowSpinner(3);
        }
    }
}