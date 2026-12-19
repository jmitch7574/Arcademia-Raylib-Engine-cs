using System.Numerics;
using System.Runtime.CompilerServices;

using Arcademia.Achievements;

using ArcademiaEngine.Core;

using ImGuiNET;

using Raylib_cs;

using Achievement = Arcademia.Achievements.Achievement;

namespace ArcademiaEngine.ArcademiaAPI;

/// <summary>
/// Inspect the current scene and swap scenes.
/// </summary>
public class ArcademiaAPIInspector : InspectorTab
{
    static Achievement[] loadedAchievements = [];

    public ArcademiaAPIInspector() : base("ArcademiaAPI")
    {
    }

    [ModuleInitializer]
    public static void Init()
    {
#if ARCADEMIA
        if (Inspector.Initialised)
        {
            Inspector.RegisterInspector(new ArcademiaAPIInspector());
        }
        else
        {
            Inspector.OnInspectorInit += () =>
            {
                Inspector.RegisterInspector(new ArcademiaAPIInspector());
            };
        }
#endif
    }

    public async static void LoadAchievements()
    {
#if ARCADEMIA
        var result = await ArcademiaAchievements.GetAchievementsAsync();

        if (!result.Success)
        {
            Inspector.Error($"ARCADEMIA API: {result.ToString()}");
        }
        else
        {
            Inspector.Log($"ARCADEMIA API: {result.ToString()}");
            loadedAchievements = result.Achievements;
        }
#endif
    }

    /// <summary>
    /// Draw the scene inspector.
    /// </summary>
    protected override void DrawInspectorItems()
    {
#if ARCADEMIA
        if (ImGui.Button("Open Overlay")) ArcademiaAPI.Achievements.OpenOverlay();

        if (ImGui.CollapsingHeader("Achievements"))
        {
            foreach (Achievement achievement in loadedAchievements)
            {
                ImGui.SeparatorText(achievement.Name);
                ImGui.PushTextWrapPos(Inspector.InspectorWidth - 50);
                ImGui.TextWrapped($"Api Name: {achievement.ApiName}");
                ImGui.TextWrapped($"Description: {achievement.Description}");
            }
        }
#endif
    }
}