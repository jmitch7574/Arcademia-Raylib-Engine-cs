namespace ArcademiaEngine.Core;

public class ArcademiaAchievementsProvider : IAchievementsProvider
{
    public ArcademiaAchievementsProvider()
    {
        ArcademiaAPI.Achievements.Configure();
    }

    public bool CanProvideAchievementsCollected()
    {
        return true;
    }

    public List<IAchievementsProvider.AchievementDisplayResult> GetAchivements()
    {
        throw new NotImplementedException();
    }

    public bool HasAchievement(string achievementKey)
    {
        return false;
    }

    public void UnlockAchievement(string achievementKey)
    {
        ArcademiaAPI.Achievements.UnlockAchievement(achievementKey);
    }

    public void ViewAchievements()
    {
        ArcademiaAPI.Achievements.OpenOverlay();
    }
}