// Port of raygui.h 5.0: Types and Structures Definition

namespace RayguiSharp;

/// <summary>
/// Extended properties of the ColorPicker control.
/// </summary>
public enum GuiColorPickerProperty
{
    /// <summary>
    /// ColorPicker selector square size.
    /// </summary>
    ColorSelectorSize = 16,

    /// <summary>
    /// ColorPicker right hue bar width.
    /// </summary>
    HuebarWidth,

    /// <summary>
    /// ColorPicker right hue bar separation from the panel.
    /// </summary>
    HuebarPadding,

    /// <summary>
    /// ColorPicker right hue bar selector height.
    /// </summary>
    HuebarSelectorHeight,

    /// <summary>
    /// ColorPicker right hue bar selector overflow.
    /// </summary>
    HuebarSelectorOverflow
}
