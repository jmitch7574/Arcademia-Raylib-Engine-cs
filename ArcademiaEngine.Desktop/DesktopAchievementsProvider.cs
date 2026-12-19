using System.Reflection.Metadata;
using System.Text.Json;

using ArcademiaEngine.Core;

namespace ArcademiaEngine.Desktop;

public class DesktopAchievementsProvider : IAchievementsProvider
{

    public class AchievementSaveRecord
    {
        public string AchievementKey { get; set; }
        public DateTime AchievedAt { get; set; }

        public AchievementSaveRecord(string achievementKey, DateTime achievedAt)
        {
            AchievementKey = achievementKey;
            AchievedAt = achievedAt;
        }

        public AchievementDisplayResult GetDisplayResult()
        {
            return new AchievementDisplayResult(Achievements[AchievementKey], AchievedAt);
        }
    }

    public static Dictionary<string, Achievement> Achievements;

    const string FileName = "achievements.json";
    readonly string FilePath;

    List<AchievementSaveRecord> UnlockedAchievements;

    public DesktopAchievementsProvider()
    {
        FilePath = UserDataProvider.CreatePath(FileName);

        LoadAchievements();
    }

    public bool CanProvideAchievementsCollected()
    {
        return true;
    }

    public List<AchievementDisplayResult> GetAchievements()
    {
        return UnlockedAchievements.Select(e => e.GetDisplayResult()).ToList();
    }

    public void UnlockAchievement(string achievementKey)
    {
        if (!Achievements.ContainsKey(achievementKey)) return;

        if (UnlockedAchievements.Any(e => e.AchievementKey == achievementKey))
        {
#if DEBUG
            ToastManager.AddToast(new Toast("DEBUG: REPEAT ACHIEVEMENT", Achievements[achievementKey].Name, "achievement"));
#endif
            return;
        }
        UnlockedAchievements.Add(new AchievementSaveRecord(achievementKey, DateTime.Now));
        ToastManager.AddToast(new Toast("Achievement Got!", Achievements[achievementKey].Name, "achievement"));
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

        UnlockedAchievements = JsonSerializer.Deserialize<List<AchievementSaveRecord>>(File.ReadAllText(FilePath));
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