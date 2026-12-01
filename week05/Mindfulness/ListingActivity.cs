public class ListingActivity :Activity
{
    // attribute
    private int _count = 0;
    private List<string> _prompts = new List<string>();

    // constructor
public ListingActivity () : base ("Listing Activity", "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.")
{
    // Prompts users will see
    _prompts.Add("Who are people that you appreciate?");
    _prompts.Add("What are personal strengths of yours?");
    _prompts.Add("Who are people that you have helped this week?");
    _prompts.Add("When have you felt the Holy Ghost this month?");
    _prompts.Add("Who are some of your personal heroes?");

}

    // Methods
    public void Run()
    {
        _count = 0; //initilize count to start from zero on evry run

        // Display the start message
        DisplayStartingMessage();

        // Show user random prompt
        Console.WriteLine(GetRandomPrompt());

        // Count down to thinkabout the prompt
        ShowSpinner(5);
        
        // Prompt user to keep listing
        GetListFromUser();

        Console.WriteLine();

        // The activity then displays back the number of items that were entered
        Console.WriteLine($"You listed {_count} items."); 

        Console.WriteLine();
        // Display end message
        DisplayEndingMessage();
    }

    public string GetRandomPrompt()
    {
        Random random = new Random();
        int number = random.Next(0, _prompts.Count);
        return _prompts[number];
    }

    public List<string> GetListFromUser()
    {
        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(_duration);

        List<string> _userList = new List<string>();

        while (DateTime.Now < endTime)
        {
        // User enter an item
        Console.WriteLine("List as many responses you can to the following prompt:");
        string response = Console.ReadLine();
        // add user response to the list
        _userList.Add(response);

        _count++; 
        }


        return _userList;

    }

}