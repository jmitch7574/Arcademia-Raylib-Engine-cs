using ImGuiNET;

namespace ArcademiaEngine.Core;

/// <summary>
/// Represents a section or tab in the inspector.
/// </summary>
public abstract class InspectorTab
{
    /// <summary>
    /// The name of the tab displayed in the inspector.
    /// </summary>
    /// <value></value>
    public string Name { get; protected set; } = "Unnamed Tab";

    public InspectorTab(string name)
    {
        Name = name;
    }

    public void DrawInspector()
    {
        if (ImGui.BeginTabItem(Name))
        {
            DrawInspectorItems();
            ImGui.EndTabItem();
        }
    }

    protected abstract void DrawInspectorItems();
}