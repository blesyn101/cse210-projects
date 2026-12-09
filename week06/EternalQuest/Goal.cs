public abstract class Goal
{
    // Attributes
    protected string _shortName;
    protected string _description ;
    protected int _points;

    // Constructor
    public Goal(string shortName, string description, int points)
    {
        _shortName = shortName;
        _description = description;
        _points = points;
    }

    public string GetShortName()
    {
        return _shortName;
    }
    public string GetDescription()
    {
        return _description;
    }
    public int GetPoints()
    {
        return _points;
    }
    //methods
    public abstract void RecordEvent();
    
    public abstract bool IsComplete();

    public virtual string GetDetailsString()
    {
        string checkbox = "[ ]";

        if (IsComplete())
        {
            checkbox = "[X]";
        }

        return $"{checkbox} {_shortName} ({_description})";
    
    }
    public abstract string GetStringRepresentation();
}