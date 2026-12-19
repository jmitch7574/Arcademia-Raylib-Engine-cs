// Port of raygui.h 5.0: Types and Structures Definition

namespace RayguiSharp;

/// <summary>
/// Extended properties of the TabBar control.
/// </summary>
public enum GuiTabBarProperty
{
    /// <summary>
    /// TabBar tab items width.
    /// </summary>
    ItemsWidth = 16,

    /// <summary>
    /// TabBar tab close button: 0 for not shown, 1 for shown.
    /// </summary>
    CloseButton,

    /// <summary>
    /// TabBar tabs side: 0 for bottom, 1 for top.
    /// </summary>
    LineSide
}
