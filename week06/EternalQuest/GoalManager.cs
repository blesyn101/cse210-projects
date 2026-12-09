using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    protected int _score;

    // constructor
    public GoalManager()
    {
        _score = 0;
    }

    // methods
    public void Start()
    {
        int choice = 0;

        while (choice != 6)
        {
            DisplayPlayerInfo();

            Console.WriteLine();

            // Menu display
            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = int.Parse(Console.ReadLine()); // Get user input

            if (choice == 1)
            {
                CreateGoal();
            }
            else if (choice == 2)
            {
                ListGoalDetails();
            }
            else if (choice == 3)
            {
                SaveGoals();
            }
            else if (choice == 4)
            {
                LoadGoals();
            }
            else if (choice == 5)
            {
                RecordEvent();
            } else if (choice == 6)
            {
                Console.WriteLine("Exiting the program.");
            }
            else
            {
                Console.WriteLine("Invalid choice. Please try again.");
            }
        }
    }
    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"You have {_score} points.");
    }

    public void ListGoalNames()
    {
        Console.WriteLine("The goals are:");
        foreach (Goal goal in _goals)
        {
            Console.WriteLine($"- {goal.GetShortName()}");
        }
    }

    public void ListGoalDetails()
    {
        Console.WriteLine("The goals are:");
        foreach (Goal goal in _goals)
        {
            Console.WriteLine(goal.GetDetailsString());
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");

        int choice = int.Parse(Console.ReadLine());

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();

        Console.Write("What is the amount of points associated with this goal? ");
        int points = int.Parse(Console.ReadLine());

        if (choice ==1)
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (choice == 2)
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else if (choice == 3)
        {
            Console.Write("How many times does this goal need to be accomplished for a bonus? ");
            int target = int.Parse(Console.ReadLine());

            Console.Write("What is the bonus for accomplishing it that many times? ");
            int bonus = int.Parse(Console.ReadLine());
            
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
        else
        {
            Console.WriteLine("Invalid goal type selected. Goal not created.");
        }

    }

    public void RecordEvent()
    {
        ListGoalNames();
        Console.Write("Which goal did you accomplish? ");
        int choice = int.Parse(Console.ReadLine()); //read user input for goal accomplishment and convert to int

        if (choice > 0 && choice <= _goals.Count)
        {
            Goal goal = _goals[choice - 1]; // Get the selected goal 

            if (goal.IsComplete())
            {
                Console.WriteLine("The goal has already been completed.");
            } else
            {
                goal.RecordEvent();
                _score += goal.GetPoints();

                // Check if the goal is a ChecklistGoal and if it is complete, then add the bonus points
                if (goal is ChecklistGoal && goal.IsComplete())
                {
                    ChecklistGoal checklistGoal = (ChecklistGoal)goal;
                    _score += checklistGoal.GetBonus();
                }

                Console.WriteLine($"Congratulations! You have earned {goal.GetPoints()} points.");
                Console.WriteLine();
                Console.WriteLine($"You now have {_score} points.");
            }
        }
        else
        {
            Console.WriteLine("Invalid goal selection.");
        }
    }

    public void SaveGoals()
{
    // Ask the user for the name of the file.
    Console.Write("What is the filename for the goal file? ");
    string filename = Console.ReadLine();

    // Create a text file and write the player's score.
    using (StreamWriter outputFile = new StreamWriter(filename))
    {
        outputFile.WriteLine(_score);

        // Go through each goal and save its string representation.
        foreach (Goal goal in _goals)
        {
            outputFile.WriteLine(goal.GetStringRepresentation());
        }
    }

    Console.WriteLine("Goals saved successfully.");
}

    public void LoadGoals()
{
    // Ask the user for the name of the file to load.
    Console.Write("What is the filename for the goal file? ");
    string filename = Console.ReadLine();

    // Check if the file exists before loading it.
    if (File.Exists(filename))
    {

    // Read all the lines from the text file.
    string[] lines = File.ReadAllLines(filename);

    _goals.Clear(); // Clear the current goals before loading the saved ones.

    foreach (string line in lines)
    {
        string[] parts = line.Split(":"); // Split the line to identify the goal type and its details.

        if (parts[0] == "SimpleGoal")
        {
            string[] details = parts[1].Split(",");

            // Create a simple goal using its saved information
            SimpleGoal goal = new SimpleGoal(
                details[0],
                details[1],
                int.Parse(details[2])
            );

            if (bool.Parse(details[3]))
            {
                goal.RecordEvent();
            }

            _goals.Add(goal);
        }
        else if (parts[0] == "EternalGoal")
        {
            string[] details = parts[1].Split(",");

            // Create an eternal goal using its saved information.
            EternalGoal goal = new EternalGoal(
                details[0],
                details[1],
                int.Parse(details[2])
            );

            _goals.Add(goal);
        }
        else if (parts[0] == "ChecklistGoal")
        {
            string[] details = parts[1].Split(",");

            // Create a checklist goal using its saved information
            ChecklistGoal goal = new ChecklistGoal(
                details[0],
                details[1],
                int.Parse(details[2]),
                int.Parse(details[4]),
                int.Parse(details[5])
            );

            int amountCompleted = int.Parse(details[3]);

            for (int i = 0; i < amountCompleted; i++)
            {
                goal.RecordEvent();
            }

            _goals.Add(goal);
        }
        else
        {
            _score = int.Parse(line);
        }
    }

        Console.WriteLine("Goals loaded successfully.");
    }
    else
    {
        Console.WriteLine("File not found. Please save your goals first.");
    }
}


}