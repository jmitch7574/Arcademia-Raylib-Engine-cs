// Port of raygui.h 5.0: Types and Structures Definition

namespace RayguiSharp;

/// <summary>
/// Base properties shared by every control. The Default control sets their default values, which
/// can be overridden per control.
/// </summary>
public enum GuiControlProperty
{
    /// <summary>
    /// Control border color in GuiState.Normal.
    /// </summary>
    BorderColorNormal = 0,

    /// <summary>
    /// Control base color in GuiState.Normal.
    /// </summary>
    BaseColorNormal = 1,

    /// <summary>
    /// Control text color in GuiState.Normal.
    /// </summary>
    TextColorNormal = 2,

    /// <summary>
    /// Control border color in GuiState.Focused.
    /// </summary>
    BorderColorFocused = 3,

    /// <summary>
    /// Control base color in GuiState.Focused.
    /// </summary>
    BaseColorFocused = 4,

    /// <summary>
    /// Control text color in GuiState.Focused.
    /// </summary>
    TextColorFocused = 5,

    /// <summary>
    /// Control border color in GuiState.Pressed.
    /// </summary>
    BorderColorPressed = 6,

    /// <summary>
    /// Control base color in GuiState.Pressed.
    /// </summary>
    BaseColorPressed = 7,

    /// <summary>
    /// Control text color in GuiState.Pressed.
    /// </summary>
    TextColorPressed = 8,

    /// <summary>
    /// Control border color in GuiState.Disabled.
    /// </summary>
    BorderColorDisabled = 9,

    /// <summary>
    /// Control base color in GuiState.Disabled.
    /// </summary>
    BaseColorDisabled = 10,

    /// <summary>
    /// Control text color in GuiState.Disabled.
    /// </summary>
    TextColorDisabled = 11,

    /// <summary>
    /// Control border size, 0 for no border.
    /// </summary>
    BorderWidth = 12,

    /// <summary>
    /// Control text padding, not considering the border.
    /// </summary>
    TextPadding = 13,

    /// <summary>
    /// Control text horizontal alignment inside the text bounds, after border and padding.
    /// </summary>
    TextAlignment = 14,

    /// <summary>
    /// Not used yet.
    /// </summary>
    BaseProp16 = 15
}
