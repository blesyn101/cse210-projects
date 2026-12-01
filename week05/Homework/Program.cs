using System;

class Program
{
    static void Main(string[] args)
    {
        // create base assignment object
        Assignment assignment1 = new Assignment("Samuel Bennett", "Multiplication");
        string summary = assignment1.GetSummary();
        Console.WriteLine(summary);

        // Derived class assignment
        MathAssignment assignment2 = new MathAssignment("Roberto Rodriguez", "Fractions", "7.3", "8-19");
        Console.WriteLine(assignment2.GetHomeworkList());

        WritingAssignment assignment3 = new WritingAssignment("Mary Waters", "European History", "The Causes of World War II");
        Console.WriteLine(assignment3.GetWritingInformation());

    }
}