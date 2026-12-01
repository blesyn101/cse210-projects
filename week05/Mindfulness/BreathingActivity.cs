public class BreathingActivity : Activity // :Activity means it inherites from the class Activity
{
    
    // Constructor with base constructor
    public BreathingActivity() : base("Breathing Activity", "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
        
    }
    // Method run to control the breathing session
    public void Run()
    {
        // It displays the welcome message and collects the duration
        DisplayStartingMessage();

        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(_duration);

        while (DateTime.Now < endTime) //Continue running this activity while thecurrent time is still earlier than the end time
        {
            Console.WriteLine("Breathe in...");
            ShowCountDown(5);

            Console.WriteLine("Breathe out...");
            ShowCountDown(5);

            Console.WriteLine();
        }

        DisplayEndingMessage();
    }
}