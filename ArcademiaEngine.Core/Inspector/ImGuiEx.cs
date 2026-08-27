using System.Numerics;

using ImGuiNET;

using Raylib_cs;

namespace ArcademiaEngine.Core;

/// <summary>
/// Extension functions for DearImGui.
/// </summary>
public static class ImGuiEx
{
    /// <summary>
    /// Draw a Raylib Color to ImGui and allow for live updates.
    /// </summary>
    /// <param name="label"></param>
    /// <param name="col"></param>
    public static void RaylibColorEdit(string label, ref Color col)
    {
        Vector4 vCol = Raylib.ColorNormalize(col);

        ImGui.ColorEdit4(label, ref vCol);

        col = Raylib.ColorFromNormalized(vCol);
    }
}