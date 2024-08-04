public enum QuestType
{
    Daily,
    Weekly
}

public class Quest
{
    public string Title { get; set; }
    public string Description { get; set; }
    public QuestType Type { get; set; }
    public bool IsCompleted { get; set; }
    public int RewardPoints { get; set; }

    public Quest(string title, string description, QuestType type, int rewardPoints)
    {
        Title = title;
        Description = description;
        Type = type;
        RewardPoints = rewardPoints;
        IsCompleted = false;
    }

    public void CompleteQuest()
    {
        IsCompleted = true;
        // Add reward logic here
    }
}
