using System.Numerics;

using ImGuiNET;

using Raylib_cs;

namespace ArcademiaEngine.Core;

/// <summary>
/// Inspect the current scene and swap scenes.
/// </summary>
public class SceneInspector : InspectorTab
{
    /// <summary>
    /// The current search in the scene swapper.
    /// </summary>
    private string searchQuery = "";

    /// <summary>
    /// The scene selected from the scene swapper.
    /// </summary>
    private string selectedSceneKey = null;

    public SceneInspector() : base("Scene")
    {

    }

    /// <summary>
    /// Draw the scene inspector.
    /// </summary>
    protected override void DrawInspectorItems()
    {
        Scene scene = SceneManager.GetScene();

        ImGui.SeparatorText("Scene Control");
        if (ImGui.Button("Load Scene"))
            ImGui.OpenPopup("Load Scene");

        if (ImGui.IsPopupOpen("Load Scene"))
        {
            ImGui.SetNextWindowPos(new Vector2(Raylib.GetScreenWidth() - Inspector.InspectorWidth * 2, 0));
            ImGui.SetNextWindowSize(new Vector2(Inspector.InspectorWidth, Raylib.GetScreenHeight()));
        }


        // If the Load Scene button has been pressed.
        if (ImGui.BeginPopupModal("Load Scene", ImGuiWindowFlags.AlwaysAutoResize))
        {
            // Create search bar.
            ImGui.SetNextItemWidth(300);
            ImGui.InputText("Search", ref searchQuery, 100);

            ImGui.Spacing();

            // Scrollable selection box.
            if (ImGui.BeginChild("SceneList", new Vector2(Raylib.GetScreenWidth() - 100, Raylib.GetScreenHeight() - 100)))
            {
                foreach (KeyValuePair<string, Type> kvp in SceneManager.SceneMap)
                {
                    string sceneName = kvp.Key;
                    Type sceneType = kvp.Value;

                    // Filter check (case-insensitive).
                    if (!string.IsNullOrWhiteSpace(searchQuery) &&
                        !sceneName.Contains(searchQuery, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    // Selection state check using dictionary key.
                    bool isSelected = (selectedSceneKey == sceneName);
                    if (ImGui.Selectable(sceneName, isSelected))
                    {
                        selectedSceneKey = sceneName;
                    }

                    // Double-click shortcut to load immediately.
                    if (ImGui.IsItemHovered() && ImGui.IsMouseClicked(ImGuiMouseButton.Left))
                    {
                        SceneManager.SetScene((Scene)Activator.CreateInstance(sceneType));
                        ImGui.CloseCurrentPopup();
                    }
                }
                ImGui.EndChild();
            }

            // Allow the user to cancel.
            if (ImGui.Button("Cancel", new Vector2(120, 0)))
            {
                ImGui.CloseCurrentPopup();
            }

            ImGui.EndPopup();
        }

        // Draw generic scene info.
        ImGui.SeparatorText(scene.Name);
        ImGui.Text($@"Scene Lifetime: {TimeSpan.FromSeconds(scene.Lifetime):hh\:mm\:ss}");

        // Draw the current scene's inspector if it has one.
        if (scene is ISceneInspector sceneInspector)
        {
            sceneInspector.DrawInspector();
        }
    }
}