// Port of raygui.h 5.0: Types and Structures Definition

namespace RayguiSharp;

/// <summary>
/// Gui control text wrap mode, used for multiline text.
/// </summary>
public enum GuiTextWrapMode
{
    /// <summary>
    /// Do not wrap text.
    /// </summary>
    None = 0,

    /// <summary>
    /// Wrap text at the character that overflows the bounds.
    /// </summary>
    Char,

    /// <summary>
    /// Wrap text at the word that overflows the bounds.
    /// </summary>
    Word
}
