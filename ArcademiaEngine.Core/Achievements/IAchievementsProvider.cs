namespace ArcademiaEngine.Core;

public interface IAchievementsProvider
{
    public bool CanProvideAchievementsCollected();

    public void ViewAchievements();

    public List<AchievementDisplayResult> GetAchievements();

    public void UnlockAchievement(string achievementKey);

    public bool HasAchievement(string achievementKey);
}

public class Achievement
{
    public string Name;
    public string Description;
    public string? IconName;

    public Achievement(string name, string description, string iconName)
    {
        Name = name;
        Description = description;
        IconName = iconName;
    }

    public Achievement(string name, string description)
    {
        Name = name;
        Description = description;
        IconName = null;
    }
}

public class AchievementDisplayResult
{
    public Achievement Achievement;
    public DateTime AchievedAt;

    public AchievementDisplayResult(Achievement achievement, DateTime achievedAt)
    {
        Achievement = achievement;
        AchievedAt = achievedAt;
    }
}