// Port of raygui.h 5.0: Types and Structures Definition

namespace RayguiSharp;

/// <summary>
/// Extended properties of the ListView control.
/// </summary>
public enum GuiListViewProperty
{
    /// <summary>
    /// ListView items height.
    /// </summary>
    ListItemsHeight = 16,

    /// <summary>
    /// ListView items separation.
    /// </summary>
    ListItemsSpacing,

    /// <summary>
    /// ListView scrollbar size, usually the width.
    /// </summary>
    ScrollbarWidth,

    /// <summary>
    /// ListView scrollbar side: 0 for the left side, 1 for the right side.
    /// </summary>
    ScrollbarSide,

    /// <summary>
    /// ListView items border enabled in the normal state.
    /// </summary>
    ListItemsBorderNormal,

    /// <summary>
    /// ListView items border width.
    /// </summary>
    ListItemsBorderWidth
}
