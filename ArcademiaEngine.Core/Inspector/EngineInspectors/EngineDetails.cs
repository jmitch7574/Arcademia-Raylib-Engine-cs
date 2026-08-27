using System.Runtime.InteropServices;

using ImGuiNET;

using Raylib_cs;

namespace ArcademiaEngine.Core;

/// <summary>
/// Draws details abotu the engine
/// </summary>
public sealed class EngineDetails : InspectorTab
{
    public EngineDetails() : base("Engine")
    {
    }

    protected override void DrawInspectorItems()
    {
        ImGui.Text($"{DateTime.Now:t}");

        // Engine and packages versions.
        ImGui.SeparatorText("Arcademia Cross Platform Raylib Engine (ACRE)");
        ImGui.Text($"Engine Version: {Engine.EngineVersion}");
        ImGui.Text($"{RuntimeInformation.FrameworkDescription}");
        ImGui.Text($"Raylib v{Raylib.RAYLIB_VERSION}");
        ImGui.Text($"DearImGui v{ImGui.GetVersion()}");

        // Draw internal details.
        ImGui.SeparatorText("Engine Details");
        ImGui.Text($"Arcademia Mode: {Engine.IsArcademia()}");
        ImGui.Text($"Web Mode: {Engine.IsWeb()}"); // NOTE: Technically redundant since ImGui is always disabled on web for now.
    }
}