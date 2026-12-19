// Port of raygui.h 5.0: Gui Controls Functions Definition, advanced controls (tab bar)

using System;
using System.Buffers;
using RayguiSharp.Internal;
using Raylib_cs;

namespace RayguiSharp;

public static unsafe partial class Raygui
{
    private const int TabBarPointerStackThreshold = 32;

    /// <summary>
    /// Tab Bar control.
    /// </summary>
    /// <returns><see cref="GuiResult.TabClose"/> on a middle-click over a tab, otherwise
    /// <see cref="GuiResult.Changed"/> when the active tab changed.</returns>
    /// <remarks>
    /// <paramref name="hscroll"/> is accepted for signature parity with raygui but is never
    /// read or written by this version.
    /// </remarks>
    public static int GuiTabBar(Rectangle bounds, sbyte* text, int* hscroll, int* active)
    {
        int result = (int)GuiResult.None;
        int itemCount = 0;
        sbyte** items = null;

        if (text != null) items = GuiTextSplit(text, (sbyte)';', out itemCount);

        result = GuiTabBarEx(bounds, items, itemCount, hscroll, active, null);

        return result;
    }

    /// <summary>
    /// Tab Bar control.
    /// </summary>
    /// <returns><see cref="GuiResult.TabClose"/> on a middle-click over a tab, otherwise
    /// <see cref="GuiResult.Changed"/> when the active tab changed.</returns>
    /// <remarks>
    /// <paramref name="hscroll"/> is accepted for signature parity with raygui but is never
    /// read or written by this version.
    /// </remarks>
    public static GuiResult GuiTabBar(Rectangle bounds, string? text, ref int hscroll, ref int active)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (int* hscrollPointer = &hscroll)
            fixed (int* activePointer = &active)
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiTabBar(bounds, (sbyte*)pointer, hscrollPointer, activePointer);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }

    /// <summary>
    /// Tab Bar control, using text entries list and returning focus entry.
    /// </summary>
    /// <returns><see cref="GuiResult.TabClose"/> on a middle-click over a tab, otherwise
    /// <see cref="GuiResult.Changed"/> when the active tab changed.</returns>
    /// <remarks>
    /// <paramref name="hscroll"/> and <paramref name="focus"/> are accepted for signature parity
    /// with raygui but are never read or written by this version.
    /// </remarks>
    public static int GuiTabBarEx(Rectangle bounds, sbyte** text, int count, int* hscroll, int* active, int* focus)
    {
        int result = (int)GuiResult.None;

        int tabItemsWidth = GuiGetStyle((int)GuiControl.TabBar, (int)GuiTabBarProperty.ItemsWidth);
        Rectangle tabBounds = new Rectangle { X = bounds.X, Y = bounds.Y, Width = tabItemsWidth, Height = bounds.Height };

        if (*active < 0) *active = 0;
        else if (*active > count - 1) *active = count - 1;

        int prevActive = active == null ? 0 : *active;

        int offsetX = 0;     // Required in case tabs go out of screen
        offsetX = (*active * tabItemsWidth) - RaylibBackend.GetScreenWidth();
        if (offsetX < 0) offsetX = 0;

        bool toggle = false; // Required for individual toggles

        // Draw control
        //--------------------------------------------------------------------
        //if ((state != STATE_DISABLED) && !guiLocked && !guiControlExclusiveMode) // TODO: Support disabled

        for (int i = 0; i < count; i++)
        {
            tabBounds.X = bounds.X + ((tabItemsWidth + 4) * i) + offsetX;

            if (tabBounds.X < RaylibBackend.GetScreenWidth())
            {
                // Draw tabs as toggle controls
                int textAlignment = GuiGetStyle((int)GuiControl.Toggle, (int)GuiControlProperty.TextAlignment);
                int textPadding = GuiGetStyle((int)GuiControl.Toggle, (int)GuiControlProperty.TextPadding);
                GuiSetStyle((int)GuiControl.Toggle, (int)GuiControlProperty.TextAlignment, (int)GuiTextAlignment.Left);
                GuiSetStyle((int)GuiControl.Toggle, (int)GuiControlProperty.TextPadding, 8);

                if (i == *active)
                {
                    toggle = true;
                    GuiToggle(tabBounds, text[i], &toggle);
                }
                else
                {
                    toggle = false;
                    GuiToggle(tabBounds, text[i], &toggle);
                    if (toggle) *active = i;
                }

                // Close tab with middle mouse button pressed
                if (RaylibBackend.CheckCollisionPointRec(GuiInput.PointerPosition, tabBounds) && GuiInput.ButtonPressedMid) result = (int)GuiResult.TabClose;

                GuiSetStyle((int)GuiControl.Toggle, (int)GuiControlProperty.TextPadding, textPadding);
                GuiSetStyle((int)GuiControl.Toggle, (int)GuiControlProperty.TextAlignment, textAlignment);

                if (GuiGetStyle((int)GuiControl.TabBar, (int)GuiTabBarProperty.CloseButton) != 0)
                {
                    // Draw tab close button
                    // NOTE: Only draw close button for current tab: if (CheckCollisionPointRec(mousePosition, tabBounds))
                    int tempBorderWidth = GuiGetStyle((int)GuiControl.Button, (int)GuiControlProperty.BorderWidth);
                    int tempTextAlignment = GuiGetStyle((int)GuiControl.Button, (int)GuiControlProperty.TextAlignment);
                    GuiSetStyle((int)GuiControl.Button, (int)GuiControlProperty.BorderWidth, 1);
                    GuiSetStyle((int)GuiControl.Button, (int)GuiControlProperty.TextAlignment, (int)GuiTextAlignment.Center);
                    if (GuiButton(
                        new Rectangle { X = tabBounds.X + tabBounds.Width - 14 - 5, Y = tabBounds.Y + 5, Width = 14, Height = 14 },
                        GuiIconText((int)GuiIconName.IconCrossSmall, null)) != 0)
                    {
                        result = (int)GuiResult.TabClose;
                    }

                    GuiSetStyle((int)GuiControl.Button, (int)GuiControlProperty.BorderWidth, tempBorderWidth);
                    GuiSetStyle((int)GuiControl.Button, (int)GuiControlProperty.TextAlignment, tempTextAlignment);
                }
            }
        }

        // Draw tab-bar bottom line
        GuiDrawRectangle(
            new Rectangle { X = bounds.X, Y = bounds.Y + bounds.Height - 1, Width = bounds.Width, Height = 1 },
            0,
            Color.Blank,
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.TabBar, (int)GuiControlProperty.BorderColorNormal)));
        //--------------------------------------------------------------------

        // NOTE: In case of tab close result, consider focused tab
        if ((result != (int)GuiResult.TabClose) && (prevActive != *active)) result = (int)GuiResult.Changed;

        return result;
    }

    /// <summary>
    /// Tab Bar control, using text entries list and returning focus entry.
    /// </summary>
    /// <returns><see cref="GuiResult.TabClose"/> on a middle-click over a tab, otherwise
    /// <see cref="GuiResult.Changed"/> when the active tab changed.</returns>
    /// <remarks>
    /// Allocates only above <see cref="TabBarPointerStackThreshold"/> tabs.
    /// <paramref name="hscroll"/> and <paramref name="focus"/> are accepted for signature parity
    /// with raygui but are never read or written by this version.
    /// </remarks>
    public static GuiResult GuiTabBarEx(Rectangle bounds, string[]? text, ref int hscroll, ref int active, ref int focus)
    {
        int count = text?.Length ?? 0;
        Span<byte> byteScratch = stackalloc byte[Utf8TextArray.StackThreshold];
        Span<int> offsetScratch = stackalloc int[TabBarPointerStackThreshold];
        Utf8TextArray array = new Utf8TextArray(text, byteScratch, offsetScratch);

        try
        {
            IntPtr[]? rentedPointers = count > TabBarPointerStackThreshold ? ArrayPool<IntPtr>.Shared.Rent(count) : null;

            try
            {
                // Declared and initialized in one statement: the stackalloc branch's safe-to-escape
                // scope (this block only) is what makes assigning it here legal.
                Span<IntPtr> pointers = rentedPointers != null ? rentedPointers.AsSpan(0, count) : stackalloc IntPtr[count];

                fixed (byte* origin = array.Bytes)
                fixed (IntPtr* pointersPointer = pointers)
                fixed (int* hscrollPointer = &hscroll)
                fixed (int* activePointer = &active)
                fixed (int* focusPointer = &focus)
                {
                    array.FillPointers(origin, pointers);
                    return (GuiResult)GuiTabBarEx(bounds, (sbyte**)pointersPointer, count, hscrollPointer, activePointer, focusPointer);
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
