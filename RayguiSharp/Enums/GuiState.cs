// Port of raygui.h 5.0: Types and Structures Definition

namespace RayguiSharp;

/// <summary>
/// Gui control state.
/// </summary>
public enum GuiState
{
    /// <summary>
    /// Control is idle.
    /// </summary>
    Normal = 0,

    /// <summary>
    /// Control is hovered.
    /// </summary>
    Focused,

    /// <summary>
    /// Control is being pressed.
    /// </summary>
    Pressed,

    /// <summary>
    /// Control does not accept input.
    /// </summary>
    Disabled
}
