// Port of raygui.h 5.0: Gui Controls Functions Definition, container and separator controls

using System;
using System.Numerics;
using RayguiSharp.Internal;
using Raylib_cs;

namespace RayguiSharp;

public static unsafe partial class Raygui
{
    // C defines this inside GuiWindowBox (also used by GuiMessageBox() and GuiTextInputBox()),
    // but GuiPanel and GuiScrollPanel read it too, so it is declared here instead, shared by all
    // of them.
    private const int RAYGUI_WINDOWBOX_STATUSBAR_HEIGHT = 24;

    private const int RAYGUI_PANEL_BORDER_WIDTH = 1;

    /// <summary>
    /// Panel control.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when the title bar was clicked.</returns>
    public static int GuiPanel(Rectangle bounds, sbyte* text)
    {
        int result = (int)GuiResult.None;
        GuiState state = guiState;

        // Text will be drawn as a header bar (if provided)
        Rectangle statusBar = new Rectangle { X = bounds.X, Y = bounds.Y, Width = bounds.Width, Height = RAYGUI_WINDOWBOX_STATUSBAR_HEIGHT };
        if ((text != null) && (bounds.Height < RAYGUI_WINDOWBOX_STATUSBAR_HEIGHT * 2.0f)) bounds.Height = RAYGUI_WINDOWBOX_STATUSBAR_HEIGHT * 2.0f;

        if (text != null)
        {
            // Move panel bounds after the header bar
            bounds.Y += RAYGUI_WINDOWBOX_STATUSBAR_HEIGHT - 1;
            bounds.Height -= RAYGUI_WINDOWBOX_STATUSBAR_HEIGHT - 1;
        }

        // Draw control
        //--------------------------------------------------------------------
        if (text != null) result = GuiStatusBar(statusBar, text);  // Draw panel header as status bar

        GuiDrawRectangle(
            bounds,
            RAYGUI_PANEL_BORDER_WIDTH,
            RaylibBackend.GetColor(GuiGetStyle(0, state == GuiState.Disabled ? (int)GuiControlProperty.BorderColorDisabled : (int)GuiDefaultProperty.LineColor)),
            RaylibBackend.GetColor(GuiGetStyle(0, state == GuiState.Disabled ? (int)GuiControlProperty.BaseColorDisabled : (int)GuiDefaultProperty.BackgroundColor)));
        //--------------------------------------------------------------------

        return result;
    }

    /// <summary>
    /// Panel control.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when the title bar was clicked.</returns>
    public static GuiResult GuiPanel(Rectangle bounds, string? text)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiPanel(bounds, (sbyte*)pointer);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }

    // C defines this inside GuiWindowBox too; declared here since it is the only other reader.
    private const int RAYGUI_WINDOWBOX_CLOSEBUTTON_HEIGHT = 18;

    /// <summary>
    /// Window Box control.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when the close button was clicked.</returns>
    public static int GuiWindowBox(Rectangle bounds, sbyte* title)
    {
        int result = (int)GuiResult.None;
        //GuiState state = guiState;

        int statusBarHeight = RAYGUI_WINDOWBOX_STATUSBAR_HEIGHT;
        int statusBorderWidth = GuiGetStyle((int)GuiControl.StatusBar, (int)GuiControlProperty.BorderWidth);

        Rectangle statusBar = new Rectangle { X = bounds.X, Y = bounds.Y, Width = bounds.Width, Height = statusBarHeight };
        if (bounds.Height < statusBarHeight * 2.0f) bounds.Height = statusBarHeight * 2.0f;

        float vPadding = (statusBarHeight / 2.0f) - (RAYGUI_WINDOWBOX_CLOSEBUTTON_HEIGHT / 2.0f);
        Rectangle windowPanel = new Rectangle
        {
            X = bounds.X,
            Y = bounds.Y + statusBarHeight - statusBorderWidth,
            Width = bounds.Width,
            Height = bounds.Height - statusBarHeight + statusBorderWidth
        };
        Rectangle closeButtonRec = new Rectangle
        {
            X = statusBar.X + statusBar.Width - statusBorderWidth - RAYGUI_WINDOWBOX_CLOSEBUTTON_HEIGHT - vPadding,
            Y = statusBar.Y + vPadding,
            Width = RAYGUI_WINDOWBOX_CLOSEBUTTON_HEIGHT,
            Height = RAYGUI_WINDOWBOX_CLOSEBUTTON_HEIGHT
        };

        // Update control
        //--------------------------------------------------------------------
        // NOTE: Logic is directly managed by button
        //--------------------------------------------------------------------

        // Draw control
        //--------------------------------------------------------------------
        GuiPanel(windowPanel, (sbyte*)null);    // Draw window base

        int tempTextAlignment = GuiGetStyle((int)GuiControl.StatusBar, (int)GuiControlProperty.TextAlignment);
        GuiSetStyle((int)GuiControl.StatusBar, (int)GuiControlProperty.TextAlignment, (int)GuiTextAlignment.Left);
        GuiStatusBar(statusBar, title); // Draw window header as status bar
        GuiSetStyle((int)GuiControl.StatusBar, (int)GuiControlProperty.TextAlignment, tempTextAlignment);

        // Draw window close button
        int tempBorderWidth = GuiGetStyle((int)GuiControl.Button, (int)GuiControlProperty.BorderWidth);
        tempTextAlignment = GuiGetStyle((int)GuiControl.Button, (int)GuiControlProperty.TextAlignment);
        GuiSetStyle((int)GuiControl.Button, (int)GuiControlProperty.BorderWidth, 1);
        GuiSetStyle((int)GuiControl.Button, (int)GuiControlProperty.TextAlignment, (int)GuiTextAlignment.Center);
        result = GuiButton(closeButtonRec, GuiIconText((int)GuiIconName.IconCrossSmall, null));
        GuiSetStyle((int)GuiControl.Button, (int)GuiControlProperty.BorderWidth, tempBorderWidth);
        GuiSetStyle((int)GuiControl.Button, (int)GuiControlProperty.TextAlignment, tempTextAlignment);
        //--------------------------------------------------------------------

        return result;
    }

    /// <summary>
    /// Window Box control.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when the close button was clicked.</returns>
    public static GuiResult GuiWindowBox(Rectangle bounds, string? title)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(title, scratch);

        try
        {
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiWindowBox(bounds, (sbyte*)pointer);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }

    private const int RAYGUI_GROUPBOX_LINE_THICK = 1;

    /// <summary>
    /// Group Box control with text name.
    /// </summary>
    /// <returns>Always <see cref="GuiResult.None"/>: the group box does not react to input.</returns>
    public static int GuiGroupBox(Rectangle bounds, sbyte* text)
    {
        int result = (int)GuiResult.None;
        GuiState state = guiState;

        // Draw control
        //--------------------------------------------------------------------
        GuiDrawRectangle(
            new Rectangle { X = bounds.X, Y = bounds.Y, Width = RAYGUI_GROUPBOX_LINE_THICK, Height = bounds.Height },
            0,
            Color.Blank,
            RaylibBackend.GetColor(GuiGetStyle(0, state == GuiState.Disabled ? (int)GuiControlProperty.BorderColorDisabled : (int)GuiDefaultProperty.LineColor)));
        GuiDrawRectangle(
            new Rectangle { X = bounds.X, Y = bounds.Y + bounds.Height - 1, Width = bounds.Width, Height = RAYGUI_GROUPBOX_LINE_THICK },
            0,
            Color.Blank,
            RaylibBackend.GetColor(GuiGetStyle(0, state == GuiState.Disabled ? (int)GuiControlProperty.BorderColorDisabled : (int)GuiDefaultProperty.LineColor)));
        GuiDrawRectangle(
            new Rectangle { X = bounds.X + bounds.Width - 1, Y = bounds.Y, Width = RAYGUI_GROUPBOX_LINE_THICK, Height = bounds.Height },
            0,
            Color.Blank,
            RaylibBackend.GetColor(GuiGetStyle(0, state == GuiState.Disabled ? (int)GuiControlProperty.BorderColorDisabled : (int)GuiDefaultProperty.LineColor)));

        GuiLine(
            new Rectangle { X = bounds.X, Y = bounds.Y - (GuiGetStyle(0, (int)GuiDefaultProperty.TextSize) / 2), Width = bounds.Width, Height = GuiGetStyle(0, (int)GuiDefaultProperty.TextSize) },
            text);
        //--------------------------------------------------------------------

        return result;
    }

    /// <summary>
    /// Group Box control with text name.
    /// </summary>
    /// <returns>Always <see cref="GuiResult.None"/>: the group box does not react to input.</returns>
    public static GuiResult GuiGroupBox(Rectangle bounds, string? text)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiGroupBox(bounds, (sbyte*)pointer);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }

    private const int RAYGUI_LINE_MARGIN_TEXT = 12;

    private const int RAYGUI_LINE_TEXT_PADDING = 4;

    /// <summary>
    /// Line control.
    /// </summary>
    /// <returns>Always <see cref="GuiResult.None"/>: the line does not react to input.</returns>
    public static int GuiLine(Rectangle bounds, sbyte* text)
    {
        int result = (int)GuiResult.None;
        GuiState state = guiState;

        Color color = RaylibBackend.GetColor(GuiGetStyle(0, state == GuiState.Disabled ? (int)GuiControlProperty.BorderColorDisabled : (int)GuiDefaultProperty.LineColor));

        // Draw control
        //--------------------------------------------------------------------
        if (text == null)
        {
            GuiDrawRectangle(new Rectangle { X = bounds.X, Y = bounds.Y + (bounds.Height / 2), Width = bounds.Width, Height = 1 }, 0, Color.Blank, color);
        }
        else
        {
            Rectangle textBounds = default;
            textBounds.Width = GuiGetTextWidth(text) + 2;
            textBounds.Height = bounds.Height;
            textBounds.X = bounds.X + RAYGUI_LINE_MARGIN_TEXT;
            textBounds.Y = bounds.Y;

            // Draw line with embedded text label: "--- text --------------"
            GuiDrawRectangle(new Rectangle { X = bounds.X, Y = bounds.Y + (bounds.Height / 2), Width = RAYGUI_LINE_MARGIN_TEXT - RAYGUI_LINE_TEXT_PADDING, Height = 1 }, 0, Color.Blank, color);
            GuiDrawText(text, textBounds, (int)GuiTextAlignment.Left, color);
            GuiDrawRectangle(
                new Rectangle
                {
                    X = bounds.X + 12 + textBounds.Width + 4,
                    Y = bounds.Y + (bounds.Height / 2),
                    Width = bounds.Width - textBounds.Width - RAYGUI_LINE_MARGIN_TEXT - RAYGUI_LINE_TEXT_PADDING,
                    Height = 1
                },
                0,
                Color.Blank,
                color);
        }
        //--------------------------------------------------------------------

        return result;
    }

    /// <summary>
    /// Line control.
    /// </summary>
    /// <returns>Always <see cref="GuiResult.None"/>: the line does not react to input.</returns>
    public static GuiResult GuiLine(Rectangle bounds, string? text)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiLine(bounds, (sbyte*)pointer);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }

    // Scroll bar control, used by GuiScrollPanel(). Internal, not private: a property list
    // component calls it directly for its own scrollbar and per-channel color sliders, the same
    // access its own C original has for free by being compiled into the same translation unit as
    // this file.
    internal static int GuiScrollBar(Rectangle bounds, int value, int minValue, int maxValue)
    {
        GuiState state = guiState;

        // Is the scrollbar horizontal or vertical?
        bool isVertical = !(bounds.Width > bounds.Height);

        // The size (width or height depending on scrollbar type) of the spinner buttons
        int spinnerSize = GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ArrowsVisible) != 0
            ? (isVertical ? (int)bounds.Width - (2 * GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiControlProperty.BorderWidth))
                : (int)bounds.Height - (2 * GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiControlProperty.BorderWidth)))
            : 0;

        // Arrow buttons [<] [>] [∧] [∨]
        Rectangle arrowUpLeft = default;
        Rectangle arrowDownRight = default;

        // Actual area of the scrollbar excluding the arrow buttons
        Rectangle scrollbar = default;

        // Slider bar that moves     --[///]-----
        Rectangle slider = default;

        // Normalize value
        if (value > maxValue) value = maxValue;
        if (value < minValue) value = minValue;

        int valueRange = maxValue - minValue;
        if (valueRange <= 0) valueRange = 1;

        int sliderSize = GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ScrollSliderSize);
        if (sliderSize < 1) sliderSize = 1;  // Consider a minimum slider size of 1 pixel

        // Calculate rectangles for all of the components
        arrowUpLeft = new Rectangle
        {
            X = bounds.X + GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiControlProperty.BorderWidth),
            Y = bounds.Y + GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiControlProperty.BorderWidth),
            Width = spinnerSize,
            Height = spinnerSize
        };

        if (isVertical)
        {
            arrowDownRight = new Rectangle
            {
                X = bounds.X + GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiControlProperty.BorderWidth),
                Y = bounds.Y + bounds.Height - spinnerSize - GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiControlProperty.BorderWidth),
                Width = spinnerSize,
                Height = spinnerSize
            };
            scrollbar = new Rectangle
            {
                X = bounds.X + GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiControlProperty.BorderWidth) + GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ScrollPadding),
                Y = arrowUpLeft.Y + arrowUpLeft.Height,
                Width = bounds.Width - (2 * (GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiControlProperty.BorderWidth) + GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ScrollPadding))),
                Height = bounds.Height - arrowUpLeft.Height - arrowDownRight.Height - (2 * GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiControlProperty.BorderWidth))
            };

            // Make sure the slider won't get outside of the scrollbar
            sliderSize = sliderSize >= scrollbar.Height ? (int)scrollbar.Height - 2 : sliderSize;
            slider = new Rectangle
            {
                X = bounds.X + GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiControlProperty.BorderWidth) + GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ScrollSliderPadding),
                Y = scrollbar.Y + (int)(((value - minValue) / (float)valueRange) * (scrollbar.Height - sliderSize)),
                Width = bounds.Width - (2 * (GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiControlProperty.BorderWidth) + GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ScrollSliderPadding))),
                Height = sliderSize
            };
        }
        else    // horizontal
        {
            arrowDownRight = new Rectangle
            {
                X = bounds.X + bounds.Width - spinnerSize - GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiControlProperty.BorderWidth),
                Y = bounds.Y + GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiControlProperty.BorderWidth),
                Width = spinnerSize,
                Height = spinnerSize
            };
            scrollbar = new Rectangle
            {
                X = arrowUpLeft.X + arrowUpLeft.Width,
                Y = bounds.Y + GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiControlProperty.BorderWidth) + GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ScrollPadding),
                Width = bounds.Width - arrowUpLeft.Width - arrowDownRight.Width - (2 * GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiControlProperty.BorderWidth)),
                Height = bounds.Height - (2 * (GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiControlProperty.BorderWidth) + GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ScrollPadding)))
            };

            // Make sure the slider won't get outside of the scrollbar
            sliderSize = sliderSize >= scrollbar.Width ? (int)scrollbar.Width - 2 : sliderSize;
            slider = new Rectangle
            {
                X = scrollbar.X + (int)(((value - minValue) / (float)valueRange) * (scrollbar.Width - sliderSize)),
                Y = bounds.Y + GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiControlProperty.BorderWidth) + GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ScrollSliderPadding),
                Width = sliderSize,
                Height = bounds.Height - (2 * (GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiControlProperty.BorderWidth) + GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ScrollSliderPadding)))
            };
        }

        // Update control
        //--------------------------------------------------------------------
        if ((state != GuiState.Disabled) && !guiLocked)
        {
            Vector2 mousePoint = GuiInput.PointerPosition;

            if (guiControlExclusiveMode) // Allows to keep dragging outside of bounds
            {
                if (GuiInput.ButtonDown
                    && !RaylibBackend.CheckCollisionPointRec(mousePoint, arrowUpLeft)
                    && !RaylibBackend.CheckCollisionPointRec(mousePoint, arrowDownRight))
                {
                    if (((int)bounds.X == (int)guiControlExclusiveRec.X) && ((int)bounds.Y == (int)guiControlExclusiveRec.Y)
                        && ((int)bounds.Width == (int)guiControlExclusiveRec.Width) && ((int)bounds.Height == (int)guiControlExclusiveRec.Height))
                    {
                        state = GuiState.Pressed;

                        if (isVertical) value = (int)((((mousePoint.Y - scrollbar.Y - (slider.Height / 2)) * valueRange) / (scrollbar.Height - slider.Height)) + minValue);
                        else value = (int)((((mousePoint.X - scrollbar.X - (slider.Width / 2)) * valueRange) / (scrollbar.Width - slider.Width)) + minValue);
                    }
                }
                else
                {
                    guiControlExclusiveMode = false;
                    guiControlExclusiveRec = new Rectangle { X = 0, Y = 0, Width = 0, Height = 0 };
                }
            }
            else if (RaylibBackend.CheckCollisionPointRec(mousePoint, bounds))
            {
                state = GuiState.Focused;

                // Handle mouse wheel
                float scrollDelta = GuiInput.ScrollDelta;
                if (scrollDelta != 0) value += (int)scrollDelta;

                // Handle mouse button down
                if (GuiInput.ButtonPressed)
                {
                    guiControlExclusiveMode = true;
                    guiControlExclusiveRec = bounds; // Store bounds as an identifier when dragging starts

                    // Check arrows click
                    if (RaylibBackend.CheckCollisionPointRec(mousePoint, arrowUpLeft))
                    {
                        value -= valueRange / GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ScrollSpeed);
                    }
                    else if (RaylibBackend.CheckCollisionPointRec(mousePoint, arrowDownRight))
                    {
                        value += valueRange / GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ScrollSpeed);
                    }
                    else if (!RaylibBackend.CheckCollisionPointRec(mousePoint, slider))
                    {
                        // If click on scrollbar position but not on slider, place slider directly on that position
                        if (isVertical) value = (int)((((mousePoint.Y - scrollbar.Y - (slider.Height / 2)) * valueRange) / (scrollbar.Height - slider.Height)) + minValue);
                        else value = (int)((((mousePoint.X - scrollbar.X - (slider.Width / 2)) * valueRange) / (scrollbar.Width - slider.Width)) + minValue);
                    }

                    state = GuiState.Pressed;
                }

                // Keyboard control on mouse hover scrollbar
                /*
                if (isVertical)
                {
                if (GUI_KEY_DOWN(KEY_DOWN)) value += 5;
                else if (GUI_KEY_DOWN(KEY_UP)) value -= 5;
                }
                else
                {
                if (GUI_KEY_DOWN(KEY_RIGHT)) value += 5;
                else if (GUI_KEY_DOWN(KEY_LEFT)) value -= 5;
                }
                */
            }

            // Normalize value
            if (value > maxValue) value = maxValue;
            if (value < minValue) value = minValue;
        }
        //--------------------------------------------------------------------

        // Draw control
        //--------------------------------------------------------------------
        GuiDrawRectangle(
            bounds,
            GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiControlProperty.BorderWidth),
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ListView, (int)GuiPropertyElement.Border + ((int)state * 3))),
            RaylibBackend.GetColor(GuiGetStyle(0, (int)GuiControlProperty.BorderColorDisabled)));   // Draw the background

        GuiDrawRectangle(scrollbar, 0, Color.Blank, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Button, (int)GuiControlProperty.BaseColorNormal)));     // Draw the scrollbar active area background
        GuiDrawRectangle(slider, 0, Color.Blank, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Slider, (int)GuiPropertyElement.Border + ((int)state * 3))));         // Draw the slider bar

        // Draw arrows (using icon if available)
        if (GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ArrowsVisible) != 0)
        {
            GuiDrawText(
                isVertical ? GuiIconText((int)GuiIconName.IconArrowUpFill, null) : GuiIconText((int)GuiIconName.IconArrowLeftFill, null),
                new Rectangle { X = arrowUpLeft.X, Y = arrowUpLeft.Y, Width = isVertical ? bounds.Width : bounds.Height, Height = isVertical ? bounds.Width : bounds.Height },
                (int)GuiTextAlignment.Center,
                RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiPropertyElement.Text + ((int)state * 3))));   // ICON_ARROW_UP_FILL / ICON_ARROW_LEFT_FILL
            GuiDrawText(
                isVertical ? GuiIconText((int)GuiIconName.IconArrowDownFill, null) : GuiIconText((int)GuiIconName.IconArrowRightFill, null),
                new Rectangle { X = arrowDownRight.X, Y = arrowDownRight.Y, Width = isVertical ? bounds.Width : bounds.Height, Height = isVertical ? bounds.Width : bounds.Height },
                (int)GuiTextAlignment.Center,
                RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiPropertyElement.Text + ((int)state * 3))));   // ICON_ARROW_DOWN_FILL / ICON_ARROW_RIGHT_FILL
        }
        //--------------------------------------------------------------------

        return value;
    }

    private const int RAYGUI_MIN_SCROLLBAR_WIDTH = 40;

    private const int RAYGUI_MIN_SCROLLBAR_HEIGHT = 40;

    private const int RAYGUI_MIN_MOUSE_WHEEL_SPEED = 20;

    /// <summary>
    /// Scroll Panel control.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when the title bar was clicked.</returns>
    public static int GuiScrollPanel(Rectangle bounds, sbyte* text, Rectangle content, Vector2* scroll, Rectangle* view)
    {
        int result = (int)GuiResult.None;
        GuiState state = guiState;

        Rectangle temp = default;
        if (view == null) view = &temp;

        Vector2 scrollPos = new Vector2(0.0f, 0.0f);
        if (scroll != null) scrollPos = *scroll;

        // Text will be drawn as a header bar (if provided)
        Rectangle statusBar = new Rectangle { X = bounds.X, Y = bounds.Y, Width = bounds.Width, Height = RAYGUI_WINDOWBOX_STATUSBAR_HEIGHT };
        if (bounds.Height < RAYGUI_WINDOWBOX_STATUSBAR_HEIGHT * 2.0f) bounds.Height = RAYGUI_WINDOWBOX_STATUSBAR_HEIGHT * 2.0f;

        if (text != null)
        {
            // Move panel bounds after the header bar
            bounds.Y += RAYGUI_WINDOWBOX_STATUSBAR_HEIGHT - 1;
            bounds.Height -= RAYGUI_WINDOWBOX_STATUSBAR_HEIGHT + 1;
        }

        bool hasHorizontalScrollBar = content.Width > bounds.Width - (2 * GuiGetStyle(0, (int)GuiControlProperty.BorderWidth));
        bool hasVerticalScrollBar = content.Height > bounds.Height - (2 * GuiGetStyle(0, (int)GuiControlProperty.BorderWidth));

        // Recheck to account for the other scrollbar being visible
        if (!hasHorizontalScrollBar) hasHorizontalScrollBar = hasVerticalScrollBar && (content.Width > (bounds.Width - (2 * GuiGetStyle(0, (int)GuiControlProperty.BorderWidth)) - GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ScrollbarWidth)));
        if (!hasVerticalScrollBar) hasVerticalScrollBar = hasHorizontalScrollBar && (content.Height > (bounds.Height - (2 * GuiGetStyle(0, (int)GuiControlProperty.BorderWidth)) - GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ScrollbarWidth)));

        int horizontalScrollBarWidth = hasHorizontalScrollBar ? GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ScrollbarWidth) : 0;
        int verticalScrollBarWidth = hasVerticalScrollBar ? GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ScrollbarWidth) : 0;
        Rectangle horizontalScrollBar = new Rectangle
        {
            X = (GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ScrollbarSide) == SCROLLBAR_LEFT_SIDE ? bounds.X + verticalScrollBarWidth : bounds.X) + GuiGetStyle(0, (int)GuiControlProperty.BorderWidth),
            Y = bounds.Y + bounds.Height - horizontalScrollBarWidth - GuiGetStyle(0, (int)GuiControlProperty.BorderWidth),
            Width = bounds.Width - verticalScrollBarWidth - (2 * GuiGetStyle(0, (int)GuiControlProperty.BorderWidth)),
            Height = horizontalScrollBarWidth
        };
        Rectangle verticalScrollBar = new Rectangle
        {
            X = GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ScrollbarSide) == SCROLLBAR_LEFT_SIDE ? bounds.X + GuiGetStyle(0, (int)GuiControlProperty.BorderWidth) : bounds.X + bounds.Width - verticalScrollBarWidth - GuiGetStyle(0, (int)GuiControlProperty.BorderWidth),
            Y = bounds.Y + GuiGetStyle(0, (int)GuiControlProperty.BorderWidth),
            Width = verticalScrollBarWidth,
            Height = bounds.Height - horizontalScrollBarWidth - (2 * GuiGetStyle(0, (int)GuiControlProperty.BorderWidth))
        };

        // Make sure scroll bars have a minimum width/height
        if (horizontalScrollBar.Width < RAYGUI_MIN_SCROLLBAR_WIDTH) horizontalScrollBar.Width = RAYGUI_MIN_SCROLLBAR_WIDTH;
        if (verticalScrollBar.Height < RAYGUI_MIN_SCROLLBAR_HEIGHT) verticalScrollBar.Height = RAYGUI_MIN_SCROLLBAR_HEIGHT;

        // Calculate view area (area without the scrollbars)
        *view = GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ScrollbarSide) == SCROLLBAR_LEFT_SIDE
            ? new Rectangle { X = bounds.X + verticalScrollBarWidth + GuiGetStyle(0, (int)GuiControlProperty.BorderWidth), Y = bounds.Y + GuiGetStyle(0, (int)GuiControlProperty.BorderWidth), Width = bounds.Width - (2 * GuiGetStyle(0, (int)GuiControlProperty.BorderWidth)) - verticalScrollBarWidth, Height = bounds.Height - (2 * GuiGetStyle(0, (int)GuiControlProperty.BorderWidth)) - horizontalScrollBarWidth }
            : new Rectangle { X = bounds.X + GuiGetStyle(0, (int)GuiControlProperty.BorderWidth), Y = bounds.Y + GuiGetStyle(0, (int)GuiControlProperty.BorderWidth), Width = bounds.Width - (2 * GuiGetStyle(0, (int)GuiControlProperty.BorderWidth)) - verticalScrollBarWidth, Height = bounds.Height - (2 * GuiGetStyle(0, (int)GuiControlProperty.BorderWidth)) - horizontalScrollBarWidth };

        // Clip view area to the actual content size
        if (view->Width > content.Width) view->Width = content.Width;
        if (view->Height > content.Height) view->Height = content.Height;

        float horizontalMin = hasHorizontalScrollBar
            ? (GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ScrollbarSide) == SCROLLBAR_LEFT_SIDE ? -verticalScrollBarWidth : 0) - GuiGetStyle(0, (int)GuiControlProperty.BorderWidth)
            : (GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ScrollbarSide) == SCROLLBAR_LEFT_SIDE ? -verticalScrollBarWidth : 0) - GuiGetStyle(0, (int)GuiControlProperty.BorderWidth);
        float horizontalMax = hasHorizontalScrollBar
            ? content.Width - bounds.Width + verticalScrollBarWidth + GuiGetStyle(0, (int)GuiControlProperty.BorderWidth) - (GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ScrollbarSide) == SCROLLBAR_LEFT_SIDE ? verticalScrollBarWidth : 0)
            : -GuiGetStyle(0, (int)GuiControlProperty.BorderWidth);
        float verticalMin = -GuiGetStyle(0, (int)GuiControlProperty.BorderWidth);
        float verticalMax = hasVerticalScrollBar
            ? content.Height - bounds.Height + horizontalScrollBarWidth + GuiGetStyle(0, (int)GuiControlProperty.BorderWidth)
            : -GuiGetStyle(0, (int)GuiControlProperty.BorderWidth);

        // Update control
        //--------------------------------------------------------------------
        if ((state != GuiState.Disabled) && !guiLocked)
        {
            Vector2 mousePoint = GuiInput.PointerPosition;

            if (RaylibBackend.CheckCollisionPointRec(mousePoint, bounds))
            {
                if (GuiInput.ButtonDown) state = GuiState.Pressed;
                else state = GuiState.Focused;

                float scrollDelta = GuiInput.ScrollDelta;

                // Set scrolling speed with mouse wheel based on ratio between bounds and content
                Vector2 scrollSpeed = new Vector2(content.Width / bounds.Width, content.Height / bounds.Height);
                if (scrollSpeed.X < RAYGUI_MIN_MOUSE_WHEEL_SPEED) scrollSpeed.X = RAYGUI_MIN_MOUSE_WHEEL_SPEED;
                if (scrollSpeed.Y < RAYGUI_MIN_MOUSE_WHEEL_SPEED) scrollSpeed.Y = RAYGUI_MIN_MOUSE_WHEEL_SPEED;

                // Horizontal and vertical scrolling with mouse wheel
                if (hasHorizontalScrollBar && (GuiInput.KeyDown((int)KeyboardKey.LeftControl) || GuiInput.KeyDown((int)KeyboardKey.LeftShift))) scrollPos.X += scrollDelta * scrollSpeed.X;
                else scrollPos.Y += scrollDelta * scrollSpeed.Y; // Vertical scroll
            }
        }

        // Normalize scroll values
        if (scrollPos.X > -horizontalMin) scrollPos.X = -horizontalMin;
        if (scrollPos.X < -horizontalMax) scrollPos.X = -horizontalMax;
        if (scrollPos.Y > -verticalMin) scrollPos.Y = -verticalMin;
        if (scrollPos.Y < -verticalMax) scrollPos.Y = -verticalMax;
        //--------------------------------------------------------------------

        // Draw control
        //--------------------------------------------------------------------
        if (text != null) result = GuiStatusBar(statusBar, text);  // Draw panel header as status bar

        GuiDrawRectangle(bounds, 0, Color.Blank, RaylibBackend.GetColor(GuiGetStyle(0, (int)GuiDefaultProperty.BackgroundColor)));        // Draw background

        // Save size of the scrollbar slider
        int slider = GuiGetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ScrollSliderSize);

        // Draw horizontal scrollbar if visible
        if (hasHorizontalScrollBar)
        {
            // Change scrollbar slider size to show the diff in size between the content width and the widget width
            GuiSetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ScrollSliderSize, (int)(((bounds.Width - (2 * GuiGetStyle(0, (int)GuiControlProperty.BorderWidth)) - verticalScrollBarWidth) / (int)content.Width) * ((int)bounds.Width - (2 * GuiGetStyle(0, (int)GuiControlProperty.BorderWidth)) - verticalScrollBarWidth)));
            scrollPos.X = -GuiScrollBar(horizontalScrollBar, (int)-scrollPos.X, (int)horizontalMin, (int)horizontalMax);
        }
        else
        {
            scrollPos.X = 0.0f;
        }

        // Draw vertical scrollbar if visible
        if (hasVerticalScrollBar)
        {
            // Change scrollbar slider size to show the diff in size between the content height and the widget height
            GuiSetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ScrollSliderSize, (int)(((bounds.Height - (2 * GuiGetStyle(0, (int)GuiControlProperty.BorderWidth)) - horizontalScrollBarWidth) / (int)content.Height) * ((int)bounds.Height - (2 * GuiGetStyle(0, (int)GuiControlProperty.BorderWidth)) - horizontalScrollBarWidth)));
            scrollPos.Y = -GuiScrollBar(verticalScrollBar, (int)-scrollPos.Y, (int)verticalMin, (int)verticalMax);
        }
        else
        {
            scrollPos.Y = 0.0f;
        }

        // Draw detail corner rectangle if both scroll bars are visible
        if (hasHorizontalScrollBar && hasVerticalScrollBar)
        {
            Rectangle corner = new Rectangle
            {
                X = GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ScrollbarSide) == SCROLLBAR_LEFT_SIDE ? bounds.X + GuiGetStyle(0, (int)GuiControlProperty.BorderWidth) + 2 : horizontalScrollBar.X + horizontalScrollBar.Width + 2,
                Y = verticalScrollBar.Y + verticalScrollBar.Height + 2,
                Width = horizontalScrollBarWidth - 4,
                Height = verticalScrollBarWidth - 4
            };
            GuiDrawRectangle(corner, 0, Color.Blank, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ListView, (int)GuiPropertyElement.Text + ((int)state * 3))));
        }

        // Draw scrollbar lines depending on current state
        GuiDrawRectangle(bounds, GuiGetStyle((int)GuiControl.ListView, (int)GuiControlProperty.BorderWidth), RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ListView, (int)GuiPropertyElement.Border + ((int)state * 3))), Color.Blank);

        // Set scrollbar slider size back to the way it was before
        GuiSetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ScrollSliderSize, slider);
        //--------------------------------------------------------------------

        if (scroll != null) *scroll = scrollPos;

        return result;
    }

    /// <summary>
    /// Scroll Panel control.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when the title bar was clicked.</returns>
    public static GuiResult GuiScrollPanel(Rectangle bounds, string? text, Rectangle content, ref Vector2 scroll, ref Rectangle view)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (Vector2* scrollPointer = &scroll)
            fixed (Rectangle* viewPointer = &view)
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiScrollPanel(bounds, (sbyte*)pointer, content, scrollPointer, viewPointer);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }
}
