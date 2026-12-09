public class EternalGoal : Goal
{
    // constructor
    public EternalGoal(string shortName, string description, int points) : base(shortName, description, points)
    {
        
    }
    // methods
    public override void RecordEvent()
    {
        
    }
    public override bool IsComplete()
    {
        return false;
    }
    public override string GetStringRepresentation()
    {
        return $"EternalGoal:{GetShortName()},{GetDescription()},{GetPoints()}";
    }
}