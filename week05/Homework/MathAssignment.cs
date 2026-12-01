public class MathAssignment : Assignment
{
    private string _textbookSection = "";
    private string _problems = "";

    // constructor 
    public MathAssignment (string studentName, string topic, string textbookSection, string problems) : base(studentName, topic)
    {
        _textbookSection = textbookSection;
        _problems = problems;
    }

    // getters 
    public string GetHomeworkList()
    {
        return $"Section Number: {_textbookSection} - Problems: ${_problems}";
    }
} 