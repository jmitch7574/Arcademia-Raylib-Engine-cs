// Port of raygui.h 5.0: Types and Structures Definition

namespace RayguiSharp;

/// <summary>
/// Gui control result.
/// </summary>
public enum GuiResult
{
    /// <summary>
    /// The control was not interacted with.
    /// </summary>
    None = 0,

    /// <summary>
    /// The control was pressed.
    /// </summary>
    Pressed = 1,

    /// <summary>
    /// The control's value changed.
    /// </summary>
    Changed = 2,

    /// <summary>
    /// Tab close request, returned by GuiTabBar().
    /// </summary>
    TabClose = 4
}
