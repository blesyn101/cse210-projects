public class Assignment
{
    protected string _studentName = "" ;
    protected string _topic = "";

    // constructor 
    public Assignment ( string studentName, string topic)
    {
        _studentName = studentName;
        _topic = topic;
    }

    public string GetStudenName()
    {
        return _studentName;
    }

    public string GetTopic()
    {
        return _topic;
    }

    // Method to return summary of assignment
    public string GetSummary()
    {
        return $"{_studentName} - {_topic}";
    }
}