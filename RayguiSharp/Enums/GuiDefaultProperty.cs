// Port of raygui.h 5.0: Types and Structures Definition

namespace RayguiSharp;

/// <summary>
/// Extended properties of the Default control. These are global for all controls and cannot be
/// set per control.
/// </summary>
public enum GuiDefaultProperty
{
    /// <summary>
    /// Text size, the maximum glyph height.
    /// </summary>
    TextSize = 16,

    /// <summary>
    /// Text spacing between glyphs.
    /// </summary>
    TextSpacing = 17,

    /// <summary>
    /// Line control color.
    /// </summary>
    LineColor = 18,

    /// <summary>
    /// Background color.
    /// </summary>
    BackgroundColor = 19,

    /// <summary>
    /// Text spacing between lines.
    /// </summary>
    TextLineSpacing = 20,

    /// <summary>
    /// Text vertical alignment inside the text bounds, after border and padding.
    /// </summary>
    TextAlignmentVertical = 21,

    /// <summary>
    /// Text wrap mode inside the text bounds.
    /// </summary>
    TextWrapMode = 22,

    /// <summary>
    /// Not used yet.
    /// </summary>
    ExtProp08 = 23
}
