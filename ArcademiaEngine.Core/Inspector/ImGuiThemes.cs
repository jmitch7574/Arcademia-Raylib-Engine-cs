using System.Numerics;

using ImGuiNET;

public static class ImGuiThemes
{
    public static void ApplyTheme()
    {
        ImGuiStylePtr style = ImGui.GetStyle();
        var colors = style.Colors;

        // Corners
        style.WindowRounding = 8.0f;
        style.ChildRounding = 8.0f;
        style.FrameRounding = 6.0f;
        style.PopupRounding = 6.0f;
        style.ScrollbarRounding = 6.0f;
        style.GrabRounding = 6.0f;
        style.TabRounding = 6.0f;
    }
}