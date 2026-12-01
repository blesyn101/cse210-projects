public class WritingAssignment : Assignment 
{
    private string _title = "";

    // constructor, including calling constructor from the parent class
    public WritingAssignment (string studentName, string topic, string title) : base(studentName, topic)
    {
        _title = title;
    }

    // Getter/ Method to get Writing information
    public string GetWritingInformation()
    {
        string studentName = GetStudenName();
        return $" {_title} by {_studentName} ";
    }
    

}