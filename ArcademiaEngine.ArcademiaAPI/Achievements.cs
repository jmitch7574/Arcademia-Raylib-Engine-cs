using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.X86;
using System.Text.Json;

using Arcademia.Achievements;

using ArcademiaEngine.Core;

namespace ArcademiaEngine.ArcademiaAPI;

public static class Achievements
{
    static Achievements()
    {
    }

    public static void Configure()
    {
#if ARCADEMIA
        ArcademiaAchievements.Configure(new ArcademiaAchievementSettings
        {
            apiBase = "https://manager.arcademia.ac",
            achievementsKey = "YOUR_ACHIEVEMENTS_KEY_HERE",
        });

        _ = ArcademiaAchievements.GetAchievementsAsync();


        ConfirmConnection();
#endif
    }

    public static async void ConfirmConnection()
    {
        AchievementsPingResult result = await ArcademiaAchievements.PingAsync();

        if (!result.Success)
        {
            Inspector.Error($"ARCADEMIA ACHIEVEMENTS API: {result.ToString()}");
        }
        else
        {
            Inspector.Log($"ARCADEMIA ACHIEVEMENTS API: {result.ToString()}");
            ArcademiaAPIInspector.LoadAchievements();
        }
    }

    public static async void UnlockAchievement(string achievementKey)
    {
#if ARCADEMIA
        UnlockResult result = await ArcademiaAchievements.UnlockAsync(achievementKey);

        if (!result.Success)
        {
            Inspector.Error($"ARCADEMIA ACHIEVEMENTS API: {result.ToString()}");
        }
        else
        {
            Inspector.Log($"ARCADEMIA ACHIEVEMENTS API: {result.ToString()}");
        }
#endif
    }

    public static async void OpenOverlay()
    {
#if ARCADEMIA
        OverlayResult result = await ArcademiaAchievements.OpenOverlayAsync();

        if (!result.Success)
        {
            Inspector.Error($"ARCADEMIA ACHIEVEMENTS API: {result.ToString()}");
        }
        else
        {
            Inspector.Log($"ARCADEMIA ACHIEVEMENTS API: {result.ToString()}");     
        }
#endif
    }
}
