public class ReflectingActivity : Activity
{
    // Attributes
    private List<string> _prompts = new List<string>();
    private List<string> _questions = new List<string>();
    private List<string> _usedPompts = new List<string>(); //enhancement

    // Constructoor
    public ReflectingActivity () : base("Reflecting Activity", "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.")
    {
        // User gets to reflect from this Random prompts
        _prompts.Add("Think of a time when you stood up for someone else.");
        _prompts.Add("Think of a time when you did something really difficult.");
        _prompts.Add("Think of a time when you helped someone in need.");
        _prompts.Add("Think of a time when you did something truly selfless.");

        // Quetions user will reflect on
        _questions.Add("Why was this experience meaningful to you?");
        _questions.Add("Have you ever done anything like this before?");
        _questions.Add("How did you get started?");
        _questions.Add("How did you feel when it was complete?");
        _questions.Add("What made this time different than other times when you were not as successful?");
        _questions.Add("What is your favorite thing about this experience?");
        _questions.Add("What could you learn from this experience that applies to other situations?");
        _questions.Add("What did you learn about yourself through this experience?");
        _questions.Add("How can you keep this experience in mind in the future?");
    }

    // Methods
    public void Run()
    {
        DisplayStartingMessage(); //Gives the satrt message and gets duration input from user

        Console.WriteLine("Consider the following prompt");

        DisplayPrompt();

        Console.WriteLine();
        Console.WriteLine("When you are ready, press Enter to continue");
        //Wait for user to press enter
        Console.ReadLine();

        ShowSpinner(5); //gives users time to think

        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(_duration); //Calculates when the activity should finish. 

        // Continue running this activity while the current time is still earlier than the end time
        while (DateTime.Now < endTime)
        {
            Console.Clear();
            DisplayQuestions();
        }

        // After everything, display ending message
        DisplayEndingMessage();

    }
    // Method to get random prompts
    public string GetRandomPrompt()
    {
        if (_usedPompts.Count == _prompts.Count)
        {
            Console.Clear();
        }
        Random random = new Random();
        int number = random.Next(0,_prompts.Count); //Generates a number from 0-list.
        string prompt = _prompts[number];

        // Resource https://www.codecademy.com/resources/docs/c-sharp/strings/contains
        // Check if it contains used prompt
        while (_usedPompts.Contains(prompt))
        {
            number = random.Next(0, _prompts.Count);
            prompt = _prompts[number];
        }
        _usedPompts.Add(prompt);
        return prompt;
    }
    public void DisplayPrompt()
    {
        string prompt = GetRandomPrompt();

        Console.WriteLine(prompt);
    }

    public void DisplayQuestions()
    {
        Random random = new Random();
        int number = random.Next(0, _questions.Count);

        Console.WriteLine(_questions[number]);

        // pause to delay after each question. USers get  seconds to reflect before moving on
        ShowSpinner(10);
    }
}