public class Activity
{
    protected string _name = "";
    protected string _description = "";
    protected int _duration = 0;

    // constructor
    public Activity()
    {
        _name = "";
        _description = "";
        _duration = 0;
    }
    public Activity(string name)
    {
        _name = name;
        _description = "";
        _duration = 0;
    } 
    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
        _duration = 0;
    }
    public Activity (string name, string description, int duration)
    {
        _name = name;
        _description = description;
        _duration = duration;
    }

    // Methods
    public void DisplayStartingMessage()
    {
        Console.Clear(); // initialize the console to be empty
        Console.WriteLine($"Welcome to {_name}. \n"); // We where thought \n in python to give a space/line
        Console.WriteLine($"{_description}\n");
        Console.WriteLine("How long in seconds, would you like for your session? ");
        // int.Parse() convert the input which the user enters to int. Originally inputs are usually parsed as strings but this method converts it to int so the duration can use it as i declared int in the attribute
        // I forgot how to do it before but googled it out. Resource: https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/types/how-to-convert-a-string-to-a-number
        _duration = int.Parse(Console.ReadLine());

        Console.Clear(); //clear the introduction
        Console.WriteLine("Get ready...");
        // call ShowPinner method
        ShowSpinner(3);
        // call count down
        ShowCountDown(5);
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine("Well done");
        ShowSpinner(5);
        Console.WriteLine($"You have completed the {_name}.");
        Console.WriteLine($"You spent {_duration} seconds  in this activity");
        // call Showspin 
        ShowSpinner(30);
    }

    public void ShowSpinner(int seconds)
    {
        // DateTime startTime =DateTime.Now;
        // DateTime endTime = startTime.AddSeconds(seconds);

        // ShowCountDown(seconds);

        // DateTime currentTime = DateTime.Now;
        // if (startTime < endTime)
        // {
        //     Console.WriteLine("Good Job");
        // }

         // To show spin inastead of i, we first have to create a list of the symbol, we weill show as spin
        // |/-\|/-\|
        List<string> animationStrings = new List<string>();
        animationStrings.Add("|"); //add each animation character per time to the new animation list object created
        animationStrings.Add("/");
        animationStrings.Add("-");
        animationStrings.Add("\\");
        animationStrings.Add("|"); //add each animation character per time to the new animation list object created
        animationStrings.Add("/");
        animationStrings.Add("-");
        animationStrings.Add("\\");

        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(seconds);
        // Use a whileloop to run till the amount of time

        int i = 0;
        while (DateTime.Now < endTime)
        {
            // foreach (string s in animationStrings)
            // {
            //     Console.Write(s); //THis display the number from 5
            //     Thread.Sleep(500); //This delay/pause with 1 second
            //     Console.Write("\b \b"); // This make the countdown write untop each other because it goes back arrow soace, back arrow.

            // }

            string s = animationStrings[i];
            Console.Write(s); //THis display the number from 5
            Thread.Sleep(500); //This delay/pause with 1 second
            Console.Write("\b \b"); // This make the countdown write untop each other because it goes back arrow soace, back arrow.

            i++;

            // to avoid err at the end of the spin, initiliaze the index to go and re-start from zero
            if (i >= animationStrings.Count)
            {
                i=0;
            }
        
    } }
    

    public void ShowCountDown(int seconds)
    {
       for (int i= seconds; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }
}