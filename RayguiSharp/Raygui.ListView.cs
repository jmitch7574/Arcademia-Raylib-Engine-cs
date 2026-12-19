// Port of raygui.h 5.0: Gui Controls Functions Definition, advanced controls (list view)

using System;
using System.Buffers;
using System.Numerics;
using RayguiSharp.Internal;
using Raylib_cs;

namespace RayguiSharp;

public static unsafe partial class Raygui
{
    private const int ListViewPointerStackThreshold = 32;

    /// <summary>
    /// List View control.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the active item changed.</returns>
    public static int GuiListView(Rectangle bounds, sbyte* text, int* scrollIndex, int* active)
    {
        int result = (int)GuiResult.None;
        int itemCount = 0;
        sbyte** items = null;

        if (text != null) items = GuiTextSplit(text, (sbyte)';', out itemCount);

        result = GuiListViewEx(bounds, items, itemCount, scrollIndex, active, null);

        return result;
    }

    /// <summary>
    /// List View control.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the active item changed.</returns>
    public static GuiResult GuiListView(Rectangle bounds, string? text, ref int scrollIndex, ref int active)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (int* scrollIndexPointer = &scrollIndex)
            fixed (int* activePointer = &active)
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiListView(bounds, (sbyte*)pointer, scrollIndexPointer, activePointer);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }

    /// <summary>
    /// List View control, using text entries list and returning focus entry.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the active item changed.</returns>
    /// <remarks>
    /// raygui.h:3863 dereferences <paramref name="active"/> unconditionally at the very end, even
    /// though every earlier use of it is null-checked. Passing a null <paramref name="active"/>
    /// crashes here exactly as it does in the pinned header; the Managed overload always
    /// supplies one, so this can only be reached through this Base layer.
    /// </remarks>
    public static int GuiListViewEx(Rectangle bounds, sbyte** text, int count, int* scrollIndex, int* active, int* focus)
    {
        int result = (int)GuiResult.None;
        GuiState state = guiState;

        int itemFocused = focus == null ? -1 : *focus;
        int itemSelected = active == null ? -1 : *active;
        int prevActive = active == null ? 0 : *active;

        // Check if scroll bar is needed
        bool useScrollBar = false;
        if ((GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ListItemsHeight) + GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ListItemsSpacing)) * count > bounds.Height) useScrollBar = true;

        // Define base item rectangle [0]
        Rectangle itemBounds = default;
        itemBounds.X = bounds.X + GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ListItemsSpacing);
        itemBounds.Y = bounds.Y + GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ListItemsSpacing) + GuiGetStyle(0, (int)GuiControlProperty.BorderWidth);
        itemBounds.Width = bounds.Width - (2 * GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ListItemsSpacing)) - GuiGetStyle(0, (int)GuiControlProperty.BorderWidth);
        itemBounds.Height = GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ListItemsHeight);
        if (useScrollBar) itemBounds.Width -= GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ScrollbarWidth);

        // Get items on the list
        int visibleItems = (int)bounds.Height / (GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ListItemsHeight) + GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ListItemsSpacing));
        if (visibleItems > count) visibleItems = count;

        int startIndex = scrollIndex == null ? 0 : *scrollIndex;
        if ((startIndex < 0) || (startIndex > (count - visibleItems))) startIndex = 0;
        int endIndex = startIndex + visibleItems;

        // Update control
        //--------------------------------------------------------------------
        if ((state != GuiState.Disabled) && !guiLocked && !guiControlExclusiveMode)
        {
            Vector2 mousePoint = GuiInput.PointerPosition;

            // Check mouse inside list view
            if (RaylibBackend.CheckCollisionPointRec(mousePoint, bounds))
            {
                state = GuiState.Focused;

                // Check focused and selected item
                for (int i = 0; i < visibleItems; i++)
                {
                    if (RaylibBackend.CheckCollisionPointRec(mousePoint, itemBounds))
                    {
                        itemFocused = startIndex + i;
                        if (GuiInput.ButtonPressed)
                        {
                            itemSelected = itemSelected == (startIndex + i) ? -1 : startIndex + i;
                        }

                        break;
                    }

                    // Update item rectangle y position for next item
                    itemBounds.Y += GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ListItemsHeight) + GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ListItemsSpacing);
                }

                if (useScrollBar)
                {
                    float scrollDelta = GuiInput.ScrollDelta;
                    startIndex -= (int)scrollDelta;

                    if (startIndex < 0)
                    {
                        startIndex = 0;
                    }
                    else if (startIndex > (count - visibleItems))
                    {
                        startIndex = count - visibleItems;
                    }

                    endIndex = startIndex + visibleItems;
                    if (endIndex > count) endIndex = count;
                }
            }
            else
            {
                itemFocused = -1;
            }

            // Reset item rectangle y to [0]
            itemBounds.Y = bounds.Y + GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ListItemsSpacing) + GuiGetStyle(0, (int)GuiControlProperty.BorderWidth);
        }
        //--------------------------------------------------------------------

        // Draw control
        //--------------------------------------------------------------------
        GuiDrawRectangle(
            bounds,
            GuiGetStyle((int)GuiControl.ListView, (int)GuiControlProperty.BorderWidth),
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ListView, (int)GuiPropertyElement.Border + ((int)state * 3))),
            RaylibBackend.GetColor(GuiGetStyle(0, (int)GuiDefaultProperty.BackgroundColor)));

        // Draw visible items
        for (int i = 0; (i < visibleItems) && (text != null); i++)
        {
            if (GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ListItemsBorderNormal) != 0)
            {
                GuiDrawRectangle(
                    itemBounds,
                    GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ListItemsBorderWidth),
                    RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ListView, (int)GuiControlProperty.BorderColorNormal)),
                    Color.Blank);
            }

            if (state == GuiState.Disabled)
            {
                if ((startIndex + i) == itemSelected)
                {
                    GuiDrawRectangle(
                        itemBounds,
                        GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ListItemsBorderWidth),
                        RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ListView, (int)GuiControlProperty.BorderColorDisabled)),
                        RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ListView, (int)GuiControlProperty.BaseColorDisabled)));
                }

                GuiDrawText(
                    text[startIndex + i],
                    GetTextBounds((int)GuiControl.ListView, itemBounds),
                    GuiGetStyle((int)GuiControl.ListView, (int)GuiControlProperty.TextAlignment),
                    RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ListView, (int)GuiControlProperty.TextColorDisabled)));
            }
            else
            {
                if (((startIndex + i) == itemSelected) && (active != null))
                {
                    // Draw item selected
                    GuiDrawRectangle(
                        itemBounds,
                        GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ListItemsBorderWidth),
                        RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ListView, (int)GuiControlProperty.BorderColorPressed)),
                        RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ListView, (int)GuiControlProperty.BaseColorPressed)));
                    GuiDrawText(
                        text[startIndex + i],
                        GetTextBounds((int)GuiControl.ListView, itemBounds),
                        GuiGetStyle((int)GuiControl.ListView, (int)GuiControlProperty.TextAlignment),
                        RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ListView, (int)GuiControlProperty.TextColorPressed)));
                }
                else if ((startIndex + i) == itemFocused)
                {
                    // Draw item focused
                    GuiDrawRectangle(
                        itemBounds,
                        GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ListItemsBorderWidth),
                        RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ListView, (int)GuiControlProperty.BorderColorFocused)),
                        RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ListView, (int)GuiControlProperty.BaseColorFocused)));
                    GuiDrawText(
                        text[startIndex + i],
                        GetTextBounds((int)GuiControl.ListView, itemBounds),
                        GuiGetStyle((int)GuiControl.ListView, (int)GuiControlProperty.TextAlignment),
                        RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ListView, (int)GuiControlProperty.TextColorFocused)));
                }
                else
                {
                    // Draw item normal (no rectangle)
                    GuiDrawText(
                        text[startIndex + i],
                        GetTextBounds((int)GuiControl.ListView, itemBounds),
                        GuiGetStyle((int)GuiControl.ListView, (int)GuiControlProperty.TextAlignment),
                        RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ListView, (int)GuiControlProperty.TextColorNormal)));
                }
            }

            // Update item rectangle y position for next item
            itemBounds.Y += GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ListItemsHeight) + GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ListItemsSpacing);
        }

        if (useScrollBar)
        {
            Rectangle scrollBarBounds = new Rectangle
            {
                X = bounds.X + bounds.Width - GuiGetStyle((int)GuiControl.ListView, (int)GuiControlProperty.BorderWidth) - GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ScrollbarWidth),
                Y = bounds.Y + GuiGetStyle((int)GuiControl.ListView, (int)GuiControlProperty.BorderWidth),
                Width = GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ScrollbarWidth),
                Height = bounds.Height - (2 * GuiGetStyle(0, (int)GuiControlProperty.BorderWidth))
            };

            // Calculate percentage of visible items and apply same percentage to scrollbar
            float percentVisible = (float)(endIndex - startIndex) / count;
            float sliderSize = bounds.Height * percentVisible;

            int prevSliderSize = GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ScrollSliderSize); // Save default slider size
            int prevScrollSpeed = GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ScrollSpeed); // Save default scroll speed
            GuiSetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ScrollSliderSize, (int)sliderSize); // Change slider size
            GuiSetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ScrollSpeed, count - visibleItems); // Change scroll speed

            startIndex = GuiScrollBar(scrollBarBounds, startIndex, 0, count - visibleItems);

            GuiSetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ScrollSpeed, prevScrollSpeed); // Reset scroll speed to default
            GuiSetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ScrollSliderSize, prevSliderSize); // Reset slider size to default
        }
        //--------------------------------------------------------------------

        if (active != null) *active = itemSelected;
        if (focus != null) *focus = itemFocused;
        if (scrollIndex != null) *scrollIndex = startIndex;

        if (prevActive != *active) result = (int)GuiResult.Changed;

        return result;
    }

    /// <summary>
    /// List View control, using text entries list and returning focus entry.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the active item changed.</returns>
    /// <remarks>Allocates only above <see cref="ListViewPointerStackThreshold"/> items.</remarks>
    public static GuiResult GuiListViewEx(Rectangle bounds, string[]? text, int count, ref int scrollIndex, ref int active, ref int focus)
    {
        Span<byte> byteScratch = stackalloc byte[Utf8TextArray.StackThreshold];
        Span<int> offsetScratch = stackalloc int[ListViewPointerStackThreshold];
        Utf8TextArray array = new Utf8TextArray(text, byteScratch, offsetScratch);

        try
        {
            IntPtr[]? rentedPointers = count > ListViewPointerStackThreshold ? ArrayPool<IntPtr>.Shared.Rent(count) : null;

            try
            {
                // Declared and initialized in one statement: the stackalloc branch's safe-to-escape
                // scope (this block only) is what makes assigning it here legal.
                Span<IntPtr> pointers = rentedPointers != null ? rentedPointers.AsSpan(0, count) : stackalloc IntPtr[count];

                fixed (byte* origin = array.Bytes)
                fixed (IntPtr* pointersPointer = pointers)
                fixed (int* scrollIndexPointer = &scrollIndex)
                fixed (int* activePointer = &active)
                fixed (int* focusPointer = &focus)
                {
                    array.FillPointers(origin, pointers);
                    return (GuiResult)GuiListViewEx(bounds, (sbyte**)pointersPointer, count, scrollIndexPointer, activePointer, focusPointer);
                }
            }
            finally
            {
                if (rentedPointers != null)
                {
                    ArrayPool<IntPtr>.Shared.Return(rentedPointers);
                }
            }
        }
        finally
        {
            array.Dispose();
        }
    }
}
