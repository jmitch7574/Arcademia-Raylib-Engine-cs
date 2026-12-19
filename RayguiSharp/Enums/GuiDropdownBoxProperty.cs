// Port of raygui.h 5.0: Types and Structures Definition

namespace RayguiSharp;

/// <summary>
/// Extended properties of the DropdownBox control.
/// </summary>
public enum GuiDropdownBoxProperty
{
    /// <summary>
    /// DropdownBox arrow separation from the border and the items.
    /// </summary>
    ArrowPadding = 16,

    /// <summary>
    /// DropdownBox items separation.
    /// </summary>
    DropdownItemsSpacing,

    /// <summary>
    /// DropdownBox arrow hidden.
    /// </summary>
    DropdownArrowHidden,

    /// <summary>
    /// DropdownBox roll up flag: 0 to roll down, 1 to roll up.
    /// </summary>
    DropdownRollUp
}
