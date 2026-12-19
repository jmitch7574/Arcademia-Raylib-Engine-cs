using System.Runtime.InteropServices;

using ImGuiNET;

using Raylib_cs;

namespace ArcademiaEngine.Core;

/// <summary>
/// Draws details abotu the engine
/// </summary>
public sealed class ToastInspector : InspectorTab
{
    string ToastTitle = "";
    string ToastSubtitle = "";
    string ToastIconPath = "achievement";

    public ToastInspector() : base("Toast")
    {
    }

    protected override void DrawInspectorItems()
    {
        ImGui.InputText("Toast Title", ref ToastTitle, 32);
        ImGui.InputText("Toast Subtitle", ref ToastSubtitle, 32);
        ImGui.InputText("Toast Icon", ref ToastIconPath, 32);

        if (ImGui.Button("Spawn Toast"))
        {
            ToastManager.AddToast(new Toast(ToastTitle, ToastSubtitle, ToastIconPath));
        }
    }
}