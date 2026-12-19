using System.Reflection.Metadata;
using System.Text.Json;

using Arcademia.Achievements;

namespace ArcademiaEngine.Core;

public class DesktopAchievementsProvider : IAchievementsProvider
{
    const string FileName = "achievements.json";
    readonly string FilePath;

    List<IAchievementsProvider.AchievementSaveRecord> UnlockedAchievements;

    public DesktopAchievementsProvider()
    {
        FilePath = UserDataProvider.CreatePath(FileName);

        LoadAchievements();
    }

    public bool CanProvideAchievementsCollected()
    {
        return true;
    }

    public List<IAchievementsProvider.AchievementDisplayResult> GetAchivements()
    {
        return UnlockedAchievements.Select(e => e.GetDisplayResult()).ToList();
    }

    public void UnlockAchievement(string achievementKey)
    {
        if (!IAchievementsProvider.Achievements.ContainsKey(achievementKey)) return;

        if (UnlockedAchievements.Any(e => e.AchievementKey == achievementKey))
        {
#if DEBUG
            ToastManager.AddToast(new Toast("DEBUG: REPEAT ACHIEVEMENT", IAchievementsProvider.Achievements[achievementKey].Name, "achievement"));
#endif
            return;
        }
        UnlockedAchievements.Add(new IAchievementsProvider.AchievementSaveRecord(achievementKey, DateTime.Now));
        ToastManager.AddToast(new Toast("Achievement Got!", IAchievementsProvider.Achievements[achievementKey].Name, "achievement"));
        SaveAchievements();

        Inspector.Log($"DESKTOP ACHIEVEMENTS: {achievementKey} UNLOCKED");
    }

    public void LoadAchievements()
    {
        if (!File.Exists(FilePath))
        {
            UnlockedAchievements = [];
            return;
        }

        UnlockedAchievements = JsonSerializer.Deserialize<List<IAchievementsProvider.AchievementSaveRecord>>(File.ReadAllText(FilePath));
    }

    public void SaveAchievements()
    {
        string text = JsonSerializer.Serialize(UnlockedAchievements);

        File.WriteAllText(FilePath, text);
    }

    public bool HasAchievement(string achievementKey)
    {
        return UnlockedAchievements.Any(ua => ua.AchievementKey == achievementKey);
    }

    public void ViewAchievements()
    {

    }
}