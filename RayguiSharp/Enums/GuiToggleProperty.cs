// Port of raygui.h 5.0: Types and Structures Definition

namespace RayguiSharp;

/// <summary>
/// Extended properties of the Toggle and ToggleGroup controls.
/// </summary>
public enum GuiToggleProperty
{
    /// <summary>
    /// ToggleGroup separation between toggles.
    /// </summary>
    Padding = 16,

    /// <summary>
    /// ToggleGroup bounds width considers all items: 0 for width per item, 1 for full width.
    /// </summary>
    WidthFull
}
