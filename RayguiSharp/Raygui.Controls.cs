// Port of raygui.h 5.0: Gui Controls Functions Definition, basic controls

using System;
using System.Numerics;
using RayguiSharp.Internal;
using Raylib_cs;

namespace RayguiSharp;

public static unsafe partial class Raygui
{
    // Set by the controls that keep the pointer while dragging, such as the color bars.
    private static bool guiControlExclusiveMode = false;

    // The dragged control's bounds, compared field by field as its identity for as long as
    // exclusive mode lasts.
    private static Rectangle guiControlExclusiveRec = default;

    /// <summary>
    /// Label control.
    /// </summary>
    /// <returns>Always <see cref="GuiResult.None"/>: the label does not react to input.</returns>
    public static int GuiLabel(Rectangle bounds, sbyte* text)
    {
        int result = (int)GuiResult.None;
        GuiState state = guiState;

        // Draw control
        //--------------------------------------------------------------------
        GuiDrawText(
            text,
            GetTextBounds((int)GuiControl.Label, bounds),
            GuiGetStyle((int)GuiControl.Label, (int)GuiControlProperty.TextAlignment),
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Label, (int)GuiPropertyElement.Text + ((int)state * 3))));
        //--------------------------------------------------------------------

        return result;
    }

    /// <summary>
    /// Label control.
    /// </summary>
    /// <returns>Always <see cref="GuiResult.None"/>: the label does not react to input.</returns>
    public static GuiResult GuiLabel(Rectangle bounds, string? text)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiLabel(bounds, (sbyte*)pointer);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }

    /// <summary>
    /// Button control.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when the button was clicked.</returns>
    public static int GuiButton(Rectangle bounds, sbyte* text)
    {
        int result = (int)GuiResult.None;
        GuiState state = guiState;

        // Update control
        //--------------------------------------------------------------------
        if ((state != GuiState.Disabled) && !guiLocked && !guiControlExclusiveMode)
        {
            Vector2 mousePoint = GuiInput.PointerPosition;

            // Check button state
            if (RaylibBackend.CheckCollisionPointRec(mousePoint, bounds))
            {
                if (GuiInput.ButtonDown) state = GuiState.Pressed;
                else state = GuiState.Focused;

                if (GuiInput.ButtonReleased) result = (int)GuiResult.Pressed;
            }
        }
        //--------------------------------------------------------------------

        // Draw control
        //--------------------------------------------------------------------
        GuiDrawRectangle(
            bounds,
            GuiGetStyle((int)GuiControl.Button, (int)GuiControlProperty.BorderWidth),
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Button, (int)GuiPropertyElement.Border + ((int)state * 3))),
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Button, (int)GuiPropertyElement.Base + ((int)state * 3))));

        GuiDrawText(
            text,
            GetTextBounds((int)GuiControl.Button, bounds),
            GuiGetStyle((int)GuiControl.Button, (int)GuiControlProperty.TextAlignment),
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Button, (int)GuiPropertyElement.Text + ((int)state * 3))));

        if (state == GuiState.Focused) GuiTooltip(bounds);
        //--------------------------------------------------------------------

        return result;
    }

    /// <summary>
    /// Button control.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when the button was clicked.</returns>
    public static GuiResult GuiButton(Rectangle bounds, string? text)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiButton(bounds, (sbyte*)pointer);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }

    /// <summary>
    /// Check Box control.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the checked state was toggled.</returns>
    public static int GuiCheckBox(Rectangle bounds, sbyte* text, bool* @checked)
    {
        int result = (int)GuiResult.None;
        GuiState state = guiState;

        bool temp = false;
        if (@checked == null) @checked = &temp;

        Rectangle textBounds = default;

        if (text != null)
        {
            textBounds.Width = GuiGetTextWidth(text) + 2;
            textBounds.Height = GuiGetStyle(0, (int)GuiDefaultProperty.TextSize);
            textBounds.X = bounds.X + bounds.Width + GuiGetStyle((int)GuiControl.CheckBox, (int)GuiControlProperty.TextPadding);
            textBounds.Y = bounds.Y + (bounds.Height / 2) - (GuiGetStyle(0, (int)GuiDefaultProperty.TextSize) / 2);

            if (GuiGetStyle((int)GuiControl.CheckBox, (int)GuiControlProperty.TextAlignment) == (int)GuiTextAlignment.Left)
            {
                textBounds.X = bounds.X - textBounds.Width - GuiGetStyle((int)GuiControl.CheckBox, (int)GuiControlProperty.TextPadding);
            }
        }

        // Update control
        //--------------------------------------------------------------------
        if ((state != GuiState.Disabled) && !guiLocked && !guiControlExclusiveMode)
        {
            Vector2 mousePoint = GuiInput.PointerPosition;

            Rectangle totalBounds = new Rectangle
            {
                X = GuiGetStyle((int)GuiControl.CheckBox, (int)GuiControlProperty.TextAlignment) == (int)GuiTextAlignment.Left ? textBounds.X : bounds.X,
                Y = bounds.Y,
                Width = bounds.Width + textBounds.Width + GuiGetStyle((int)GuiControl.CheckBox, (int)GuiControlProperty.TextPadding),
                Height = bounds.Height
            };

            // Check checkbox state
            if (RaylibBackend.CheckCollisionPointRec(mousePoint, totalBounds))
            {
                if (GuiInput.ButtonDown) state = GuiState.Pressed;
                else state = GuiState.Focused;

                if (GuiInput.ButtonReleased)
                {
                    *@checked = !*@checked;

                    result = (int)GuiResult.Changed;
                }
            }
        }
        //--------------------------------------------------------------------

        // Draw control
        //--------------------------------------------------------------------
        GuiDrawRectangle(
            bounds,
            GuiGetStyle((int)GuiControl.CheckBox, (int)GuiControlProperty.BorderWidth),
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.CheckBox, (int)GuiPropertyElement.Border + ((int)state * 3))),
            Color.Blank);

        if (*@checked)
        {
            int inset = GuiGetStyle((int)GuiControl.CheckBox, (int)GuiControlProperty.BorderWidth)
                + GuiGetStyle((int)GuiControl.CheckBox, (int)GuiCheckBoxProperty.CheckPadding);

            Rectangle check = new Rectangle
            {
                X = bounds.X + inset,
                Y = bounds.Y + inset,
                Width = bounds.Width - (2 * inset),
                Height = bounds.Height - (2 * inset)
            };

            GuiDrawRectangle(
                check,
                0,
                Color.Blank,
                RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.CheckBox, (int)GuiPropertyElement.Text + ((int)state * 3))));
        }

        GuiDrawText(
            text,
            textBounds,
            GuiGetStyle((int)GuiControl.CheckBox, (int)GuiControlProperty.TextAlignment) == (int)GuiTextAlignment.Right
                ? (int)GuiTextAlignment.Left
                : (int)GuiTextAlignment.Right,
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Label, (int)GuiPropertyElement.Text + ((int)state * 3))));
        //--------------------------------------------------------------------

        return result;
    }

    /// <summary>
    /// Check Box control.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the checked state was toggled.</returns>
    public static GuiResult GuiCheckBox(Rectangle bounds, string? text, ref bool @checked)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (bool* checkedPointer = &@checked)
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiCheckBox(bounds, (sbyte*)pointer, checkedPointer);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }

    /// <summary>
    /// Label Button control.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when the button was clicked.</returns>
    public static int GuiLabelButton(Rectangle bounds, sbyte* text)
    {
        int result = (int)GuiResult.None;
        GuiState state = guiState;

        // NOTE: Force bounds.width to be all text
        float textWidth = GuiGetTextWidth(text);
        if ((bounds.Width - (2 * GuiGetStyle((int)GuiControl.Label, (int)GuiControlProperty.BorderWidth)) - (2 * GuiGetStyle((int)GuiControl.Label, (int)GuiControlProperty.TextPadding))) < textWidth)
        {
            bounds.Width = textWidth + (2 * GuiGetStyle((int)GuiControl.Label, (int)GuiControlProperty.BorderWidth)) + (2 * GuiGetStyle((int)GuiControl.Label, (int)GuiControlProperty.TextPadding)) + 2;
        }

        // Update control
        //--------------------------------------------------------------------
        if ((state != GuiState.Disabled) && !guiLocked && !guiControlExclusiveMode)
        {
            Vector2 mousePoint = GuiInput.PointerPosition;

            // Check checkbox state
            if (RaylibBackend.CheckCollisionPointRec(mousePoint, bounds))
            {
                if (GuiInput.ButtonDown) state = GuiState.Pressed;
                else state = GuiState.Focused;

                if (GuiInput.ButtonReleased) result = (int)GuiResult.Pressed;
            }
        }
        //--------------------------------------------------------------------

        // Draw control
        //--------------------------------------------------------------------
        GuiDrawText(
            text,
            GetTextBounds((int)GuiControl.Label, bounds),
            GuiGetStyle((int)GuiControl.Label, (int)GuiControlProperty.TextAlignment),
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Label, (int)GuiPropertyElement.Text + ((int)state * 3))));
        //--------------------------------------------------------------------

        return result;
    }

    /// <summary>
    /// Label Button control.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when the button was clicked.</returns>
    public static GuiResult GuiLabelButton(Rectangle bounds, string? text)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiLabelButton(bounds, (sbyte*)pointer);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }

    /// <summary>
    /// Toggle Button control.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the active state was toggled.</returns>
    public static int GuiToggle(Rectangle bounds, sbyte* text, bool* active)
    {
        int result = (int)GuiResult.None;
        GuiState state = guiState;

        bool temp = false;
        if (active == null) active = &temp;

        // Update control
        //--------------------------------------------------------------------
        if ((state != GuiState.Disabled) && !guiLocked && !guiControlExclusiveMode)
        {
            Vector2 mousePoint = GuiInput.PointerPosition;

            // Check toggle button state
            if (RaylibBackend.CheckCollisionPointRec(mousePoint, bounds))
            {
                if (GuiInput.ButtonDown)
                {
                    state = GuiState.Pressed;
                }
                else if (GuiInput.ButtonReleased)
                {
                    state = GuiState.Normal;
                    *active = !*active;

                    result = (int)GuiResult.Changed;
                }
                else
                {
                    state = GuiState.Focused;
                }
            }
        }
        //--------------------------------------------------------------------

        // Draw control
        //--------------------------------------------------------------------
        if (state == GuiState.Normal)
        {
            GuiDrawRectangle(
                bounds,
                GuiGetStyle((int)GuiControl.Toggle, (int)GuiControlProperty.BorderWidth),
                RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Toggle, *active ? (int)GuiControlProperty.BorderColorPressed : (int)GuiPropertyElement.Border + ((int)state * 3))),
                RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Toggle, *active ? (int)GuiControlProperty.BaseColorPressed : (int)GuiPropertyElement.Base + ((int)state * 3))));
            GuiDrawText(
                text,
                GetTextBounds((int)GuiControl.Toggle, bounds),
                GuiGetStyle((int)GuiControl.Toggle, (int)GuiControlProperty.TextAlignment),
                RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Toggle, *active ? (int)GuiControlProperty.TextColorPressed : (int)GuiPropertyElement.Text + ((int)state * 3))));
        }
        else
        {
            GuiDrawRectangle(
                bounds,
                GuiGetStyle((int)GuiControl.Toggle, (int)GuiControlProperty.BorderWidth),
                RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Toggle, (int)GuiPropertyElement.Border + ((int)state * 3))),
                RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Toggle, (int)GuiPropertyElement.Base + ((int)state * 3))));
            GuiDrawText(
                text,
                GetTextBounds((int)GuiControl.Toggle, bounds),
                GuiGetStyle((int)GuiControl.Toggle, (int)GuiControlProperty.TextAlignment),
                RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Toggle, (int)GuiPropertyElement.Text + ((int)state * 3))));
        }

        if (state == GuiState.Focused) GuiTooltip(bounds);
        //--------------------------------------------------------------------

        return result;
    }

    /// <summary>
    /// Toggle Button control.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the active state was toggled.</returns>
    public static GuiResult GuiToggle(Rectangle bounds, string? text, ref bool active)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (bool* activePointer = &active)
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiToggle(bounds, (sbyte*)pointer, activePointer);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }

    private const int RAYGUI_TOGGLEGROUP_MAX_ITEM_TEXT_SIZE = 256;

    /// <summary>
    /// Toggle Group control.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the active index changed.</returns>
    public static int GuiToggleGroup(Rectangle bounds, sbyte* text, int* active)
    {
        int result = (int)GuiResult.None;

        // One toggle group item text. Not a persistent field: C's own copy is a function-static
        // buffer, but it is fully cleared before any read on every call, so nothing survives
        // between calls; a stack buffer here is equally allocation-free and behaviorally identical.
        byte* itemText = stackalloc byte[RAYGUI_TOGGLEGROUP_MAX_ITEM_TEXT_SIZE];
        for (int i = 0; i < RAYGUI_TOGGLEGROUP_MAX_ITEM_TEXT_SIZE; i++) itemText[i] = 0;

        int temp = 0;
        int prevActive = active == null ? 0 : *active;
        if (active == null) active = &temp;

        bool toggle = false; // Required for individual toggles

        sbyte* textPtr = text;
        bool itemReady = false;
        float initBoundsX = bounds.X;
        float initBoundsY = bounds.Y;

        if (GuiGetStyle((int)GuiControl.Toggle, (int)GuiToggleProperty.WidthFull) != 0)
        {
            // Calculate item width considring all horizontal items
            // NOTE: bounds.height still considers individual items height
            int itemCount = 1;
            for (int c = 0; textPtr[c] != 0; c++)
            {
                if (textPtr[c] == (sbyte)';') itemCount++;
            }

            bounds.Width /= itemCount;
        }

        // Text parsing needed to consider potential row and col entries (vertical/horizontal layout)
        // when '\n' found move vertically next toggle, when ';' found move horizontally
        for (int c = 0, k = 0, itemIndex = 0, row = 0, col = 0, exit = 0; exit == 0; c++)
        {
            // Process text to get items one by one
            // NOTE: Setting columns and rows index properly
            if (textPtr[c] == (sbyte)'\n')
            {
                row++;
                col = 0;
                itemReady = true;
            }
            else if (textPtr[c] == (sbyte)';')
            {
                col++;
                itemReady = true;
            }
            else if (textPtr[c] == 0)
            {
                itemReady = true;
                exit = 1;
            }
            else
            {
                itemText[k] = (byte)textPtr[c];
                k++;
            }

            if (itemReady)
            {
                // When a next item is ready, draw its toggle
                if (itemIndex == *active)
                {
                    toggle = true;
                    GuiToggle(bounds, (sbyte*)itemText, &toggle);
                }
                else
                {
                    toggle = false;
                    GuiToggle(bounds, (sbyte*)itemText, &toggle);
                    if (toggle) *active = itemIndex;
                }

                // Calculate next item position
                bounds.X = initBoundsX + (col * (bounds.Width + GuiGetStyle((int)GuiControl.Toggle, (int)GuiToggleProperty.Padding)));
                bounds.Y = initBoundsY + (row * (bounds.Height + GuiGetStyle((int)GuiControl.Toggle, (int)GuiToggleProperty.Padding)));

                itemIndex++;
                itemReady = false;
                for (int i = 0; i <= k; i++) itemText[i] = 0;
                k = 0;
            }
        }

        if (prevActive != *active) result = (int)GuiResult.Changed;

        return result;
    }

    /// <summary>
    /// Toggle Group control.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the active index changed.</returns>
    public static GuiResult GuiToggleGroup(Rectangle bounds, string? text, ref int active)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (int* activePointer = &active)
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiToggleGroup(bounds, (sbyte*)pointer, activePointer);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }

    /// <summary>
    /// Toggle Slider control extended.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when clicked, or <see cref="GuiResult.Changed"/>
    /// when the active index changed.</returns>
    public static int GuiToggleSlider(Rectangle bounds, sbyte* text, int* active)
    {
        int result = (int)GuiResult.None;
        GuiState state = guiState;

        int temp = 0;
        int prevActive = active == null ? 0 : *active;
        if (active == null) active = &temp;

        // Get substrings items from text (items pointers)
        int itemCount = 0;
        sbyte** items = null;

        if (text != null) items = GuiTextSplit(text, (sbyte)';', out itemCount);

        Rectangle slider = new Rectangle
        {
            X = 0, // Calculated later depending on the active toggle
            Y = bounds.Y + GuiGetStyle((int)GuiControl.Slider, (int)GuiControlProperty.BorderWidth) + GuiGetStyle((int)GuiControl.Slider, (int)GuiSliderProperty.Padding),
            Width = (bounds.Width - (2 * GuiGetStyle((int)GuiControl.Slider, (int)GuiControlProperty.BorderWidth)) - ((itemCount + 1) * GuiGetStyle((int)GuiControl.Slider, (int)GuiSliderProperty.Padding))) / itemCount,
            Height = bounds.Height - (2 * GuiGetStyle((int)GuiControl.Slider, (int)GuiControlProperty.BorderWidth)) - (2 * GuiGetStyle((int)GuiControl.Slider, (int)GuiSliderProperty.Padding))
        };

        // Update control
        //--------------------------------------------------------------------
        if ((state != GuiState.Disabled) && !guiLocked)
        {
            Vector2 mousePoint = GuiInput.PointerPosition;

            if (RaylibBackend.CheckCollisionPointRec(mousePoint, bounds))
            {
                if (GuiInput.ButtonDown)
                {
                    state = GuiState.Pressed;
                }
                else if (GuiInput.ButtonReleased)
                {
                    state = GuiState.Pressed;
                    (*active)++;
                    result = (int)GuiResult.Pressed;
                }
                else
                {
                    state = GuiState.Focused;
                }
            }

            if ((*active != 0) && (state != GuiState.Focused)) state = GuiState.Pressed;
        }

        if (*active >= itemCount) *active = 0;
        slider.X = bounds.X + GuiGetStyle((int)GuiControl.Slider, (int)GuiControlProperty.BorderWidth) + ((*active + 1) * GuiGetStyle((int)GuiControl.Slider, (int)GuiSliderProperty.Padding)) + (*active * slider.Width);

        if (prevActive != *active) result = (int)GuiResult.Changed;
        //--------------------------------------------------------------------

        // Draw control
        //--------------------------------------------------------------------
        GuiDrawRectangle(
            bounds,
            GuiGetStyle((int)GuiControl.Slider, (int)GuiControlProperty.BorderWidth),
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Toggle, (int)GuiPropertyElement.Border + ((int)state * 3))),
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Toggle, (int)GuiControlProperty.BaseColorNormal)));

        // Draw internal slider
        if (state == GuiState.Normal)
        {
            GuiDrawRectangle(slider, 0, Color.Blank, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Slider, (int)GuiControlProperty.BaseColorPressed)));
        }
        else if (state == GuiState.Focused)
        {
            GuiDrawRectangle(slider, 0, Color.Blank, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Slider, (int)GuiControlProperty.BaseColorFocused)));
        }
        else if (state == GuiState.Pressed)
        {
            GuiDrawRectangle(slider, 0, Color.Blank, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Slider, (int)GuiControlProperty.BaseColorPressed)));
        }

        // Draw text in slider
        if (text != null)
        {
            Rectangle textBounds = default;
            textBounds.Width = GuiGetTextWidth(text);
            textBounds.Height = GuiGetStyle(0, (int)GuiDefaultProperty.TextSize);
            textBounds.X = slider.X + (slider.Width / 2) - (textBounds.Width / 2);
            textBounds.Y = bounds.Y + (bounds.Height / 2) - (GuiGetStyle(0, (int)GuiDefaultProperty.TextSize) / 2);

            GuiDrawText(
                items[*active],
                textBounds,
                GuiGetStyle((int)GuiControl.Toggle, (int)GuiControlProperty.TextAlignment),
                RaylibBackend.Fade(RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Toggle, (int)GuiPropertyElement.Text + ((int)state * 3))), guiAlpha));
        }
        //--------------------------------------------------------------------

        return result;
    }

    /// <summary>
    /// Toggle Slider control extended.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when clicked, or <see cref="GuiResult.Changed"/>
    /// when the active index changed.</returns>
    public static GuiResult GuiToggleSlider(Rectangle bounds, string? text, ref int active)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (int* activePointer = &active)
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiToggleSlider(bounds, (sbyte*)pointer, activePointer);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }

    /// <summary>
    /// Combo Box control.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the active index changed.</returns>
    public static int GuiComboBox(Rectangle bounds, sbyte* text, int* active)
    {
        int result = (int)GuiResult.None;
        GuiState state = guiState;

        int temp = 0;
        int prevActive = active == null ? 0 : *active;
        if (active == null) active = &temp;

        bounds.Width -= GuiGetStyle((int)GuiControl.ComboBox, (int)GuiComboBoxProperty.Width) + GuiGetStyle((int)GuiControl.ComboBox, (int)GuiComboBoxProperty.Spacing);

        Rectangle selector = new Rectangle
        {
            X = bounds.X + bounds.Width + GuiGetStyle((int)GuiControl.ComboBox, (int)GuiComboBoxProperty.Spacing),
            Y = bounds.Y,
            Width = GuiGetStyle((int)GuiControl.ComboBox, (int)GuiComboBoxProperty.Width),
            Height = bounds.Height
        };

        // Get substrings items from text (items pointers)
        int itemCount = 0;
        sbyte** items = null;

        if (text != null) items = GuiTextSplit(text, (sbyte)';', out itemCount);

        if (*active < 0)
        {
            *active = 0;
        }
        else if (*active > itemCount - 1)
        {
            *active = itemCount - 1;
        }

        // Update control
        //--------------------------------------------------------------------
        if ((state != GuiState.Disabled) && !guiLocked && (itemCount > 1) && !guiControlExclusiveMode)
        {
            Vector2 mousePoint = GuiInput.PointerPosition;

            if (RaylibBackend.CheckCollisionPointRec(mousePoint, bounds) || RaylibBackend.CheckCollisionPointRec(mousePoint, selector))
            {
                if (GuiInput.ButtonDown)
                {
                    state = GuiState.Pressed;
                }
                else
                {
                    state = GuiState.Focused;
                }

                if (GuiInput.ButtonPressed)
                {
                    (*active)++;
                    if (*active >= itemCount) *active = 0;
                }
            }
        }

        if (prevActive != *active) result = (int)GuiResult.Changed;
        //--------------------------------------------------------------------

        // Draw control
        //--------------------------------------------------------------------
        GuiDrawRectangle(
            bounds,
            GuiGetStyle((int)GuiControl.ComboBox, (int)GuiControlProperty.BorderWidth),
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ComboBox, (int)GuiPropertyElement.Border + ((int)state * 3))),
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ComboBox, (int)GuiPropertyElement.Base + ((int)state * 3))));

        GuiDrawText(
            items[*active],
            GetTextBounds((int)GuiControl.ComboBox, bounds),
            GuiGetStyle((int)GuiControl.ComboBox, (int)GuiControlProperty.TextAlignment),
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ComboBox, (int)GuiPropertyElement.Text + ((int)state * 3))));

        // Draw selector using a custom button
        // NOTE: BorderWidth and TextAlignment forced values
        int tempBorderWidth = GuiGetStyle((int)GuiControl.Button, (int)GuiControlProperty.BorderWidth);
        int tempTextAlign = GuiGetStyle((int)GuiControl.Button, (int)GuiControlProperty.TextAlignment);
        GuiSetStyle((int)GuiControl.Button, (int)GuiControlProperty.BorderWidth, 1);
        GuiSetStyle((int)GuiControl.Button, (int)GuiControlProperty.TextAlignment, (int)GuiTextAlignment.Center);

        Span<byte> selectorLabel = stackalloc byte[Utf8Format.MaxIntPairLength];
        Utf8Format.FormatIntPair(selectorLabel, *active + 1, itemCount);
        fixed (byte* selectorLabelPointer = selectorLabel)
        {
            GuiButton(selector, (sbyte*)selectorLabelPointer);
        }

        GuiSetStyle((int)GuiControl.Button, (int)GuiControlProperty.TextAlignment, tempTextAlign);
        GuiSetStyle((int)GuiControl.Button, (int)GuiControlProperty.BorderWidth, tempBorderWidth);
        //--------------------------------------------------------------------

        return result;
    }

    /// <summary>
    /// Combo Box control.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the active index changed.</returns>
    public static GuiResult GuiComboBox(Rectangle bounds, string? text, ref int active)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (int* activePointer = &active)
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiComboBox(bounds, (sbyte*)pointer, activePointer);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }

    /// <summary>
    /// Dropdown Box control.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the selection changed, or <c>1</c> for any
    /// other click raygui's own C reports the same way.</returns>
    public static int GuiDropdownBox(Rectangle bounds, sbyte* text, int* active, bool editMode)
    {
        int result = (int)GuiResult.None;
        GuiState state = guiState;

        int temp = 0;
        int prevActive = active == null ? 0 : *active;
        if (active == null) active = &temp;

        int itemSelected = *active;
        int itemFocused = -1;

        int direction = 0;
        if (GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiDropdownBoxProperty.DropdownRollUp) == 1) direction = 1;

        int itemCount = 0;
        sbyte** items = null;

        if (text != null) items = GuiTextSplit(text, (sbyte)';', out itemCount);

        Rectangle boundsOpen = bounds;
        boundsOpen.Height = (itemCount + 1) * (bounds.Height + GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiDropdownBoxProperty.DropdownItemsSpacing));
        if (direction == 1)
        {
            boundsOpen.Y -= (itemCount * (bounds.Height + GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiDropdownBoxProperty.DropdownItemsSpacing))) + GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiDropdownBoxProperty.DropdownItemsSpacing);
        }

        Rectangle itemBounds = bounds;

        // Update control
        //--------------------------------------------------------------------
        if ((state != GuiState.Disabled) && (editMode || !guiLocked) && (itemCount > 1) && !guiControlExclusiveMode)
        {
            Vector2 mousePoint = GuiInput.PointerPosition;

            if (editMode)
            {
                state = GuiState.Pressed;

                // Check if mouse has been pressed or released outside limits
                if (!RaylibBackend.CheckCollisionPointRec(mousePoint, boundsOpen))
                {
                    if (GuiInput.ButtonPressed || GuiInput.ButtonReleased) result = 1;
                }

                // Check if already selected item has been pressed again
                if (RaylibBackend.CheckCollisionPointRec(mousePoint, bounds) && GuiInput.ButtonPressed) result = 1;

                // Check focused and selected item
                for (int i = 0; i < itemCount; i++)
                {
                    if (direction == 0)
                    {
                        itemBounds.Y += bounds.Height + GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiDropdownBoxProperty.DropdownItemsSpacing);
                    }
                    else
                    {
                        itemBounds.Y -= bounds.Height + GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiDropdownBoxProperty.DropdownItemsSpacing);
                    }

                    if (RaylibBackend.CheckCollisionPointRec(mousePoint, itemBounds))
                    {
                        itemFocused = i;
                        if (GuiInput.ButtonReleased)
                        {
                            itemSelected = i;
                            result = 1;
                        }
                        break;
                    }
                }

                itemBounds = bounds;
            }
            else
            {
                if (RaylibBackend.CheckCollisionPointRec(mousePoint, bounds))
                {
                    if (GuiInput.ButtonPressed)
                    {
                        result = 1;
                        state = GuiState.Pressed;
                    }
                    else
                    {
                        state = GuiState.Focused;
                    }
                }
            }
        }
        //--------------------------------------------------------------------

        // Draw control
        //--------------------------------------------------------------------
        if (editMode) GuiPanel(boundsOpen, (sbyte*)null);

        GuiDrawRectangle(
            bounds,
            GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiControlProperty.BorderWidth),
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiPropertyElement.Border + ((int)state * 3))),
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiPropertyElement.Base + ((int)state * 3))));
        GuiDrawText(
            items[itemSelected],
            GetTextBounds((int)GuiControl.DropdownBox, bounds),
            GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiControlProperty.TextAlignment),
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiPropertyElement.Text + ((int)state * 3))));

        if (editMode)
        {
            // Draw visible items
            for (int i = 0; i < itemCount; i++)
            {
                if (direction == 0)
                {
                    itemBounds.Y += bounds.Height + GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiDropdownBoxProperty.DropdownItemsSpacing);
                }
                else
                {
                    itemBounds.Y -= bounds.Height + GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiDropdownBoxProperty.DropdownItemsSpacing);
                }

                if (i == itemSelected)
                {
                    GuiDrawRectangle(
                        itemBounds,
                        GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiControlProperty.BorderWidth),
                        RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiControlProperty.BorderColorPressed)),
                        RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiControlProperty.BaseColorPressed)));
                    GuiDrawText(
                        items[i],
                        GetTextBounds((int)GuiControl.DropdownBox, itemBounds),
                        GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiControlProperty.TextAlignment),
                        RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiControlProperty.TextColorPressed)));
                }
                else if (i == itemFocused)
                {
                    GuiDrawRectangle(
                        itemBounds,
                        GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiControlProperty.BorderWidth),
                        RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiControlProperty.BorderColorFocused)),
                        RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiControlProperty.BaseColorFocused)));
                    GuiDrawText(
                        items[i],
                        GetTextBounds((int)GuiControl.DropdownBox, itemBounds),
                        GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiControlProperty.TextAlignment),
                        RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiControlProperty.TextColorFocused)));
                }
                else
                {
                    GuiDrawText(
                        items[i],
                        GetTextBounds((int)GuiControl.DropdownBox, itemBounds),
                        GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiControlProperty.TextAlignment),
                        RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiControlProperty.TextColorNormal)));
                }
            }
        }

        if (GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiDropdownBoxProperty.DropdownArrowHidden) == 0)
        {
            GuiDrawText(
                direction == 1 ? GuiIconText((int)GuiIconName.IconArrowUpFill, null) : GuiIconText((int)GuiIconName.IconArrowDownFill, null),
                new Rectangle
                {
                    X = bounds.X + bounds.Width - GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiDropdownBoxProperty.ArrowPadding),
                    Y = bounds.Y + (bounds.Height / 2) - 6,
                    Width = 10,
                    Height = 10
                },
                (int)GuiTextAlignment.Center,
                RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.DropdownBox, (int)GuiPropertyElement.Text + ((int)state * 3))));
        }
        //--------------------------------------------------------------------

        *active = itemSelected;

        if (prevActive != *active) result = (int)GuiResult.Changed;

        return result;
    }

    /// <summary>
    /// Dropdown Box control.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the selection changed, or <c>1</c> for any
    /// other click raygui's own C reports the same way.</returns>
    public static GuiResult GuiDropdownBox(Rectangle bounds, string? text, ref int active, bool editMode)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (int* activePointer = &active)
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiDropdownBox(bounds, (sbyte*)pointer, activePointer, editMode);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }

    private const int RAYGUI_VALUEBOX_MAX_CHARS = 32;

    /// <summary>
    /// Value Box control, updates input text with numbers.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when a value was confirmed (Enter, or a click
    /// outside while editing).</returns>
    public static int GuiValueBox(Rectangle bounds, sbyte* text, int* value, int minValue, int maxValue, bool editMode)
    {
        int result = (int)GuiResult.None;
        GuiState state = guiState;

        sbyte* textValue = stackalloc sbyte[RAYGUI_VALUEBOX_MAX_CHARS + 1];
        Utf8Format.FormatInt(new Span<byte>(textValue, RAYGUI_VALUEBOX_MAX_CHARS + 1), *value);

        Rectangle textBounds = default;
        if (text != null)
        {
            textBounds.Width = GuiGetTextWidth(text) + 2;
            textBounds.Height = GuiGetStyle(0, (int)GuiDefaultProperty.TextSize);
            textBounds.X = bounds.X + bounds.Width + GuiGetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.TextPadding);
            textBounds.Y = bounds.Y + (bounds.Height / 2) - (GuiGetStyle(0, (int)GuiDefaultProperty.TextSize) / 2);
            if (GuiGetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.TextAlignment) == (int)GuiTextAlignment.Left)
            {
                textBounds.X = bounds.X - textBounds.Width - GuiGetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.TextPadding);
            }
        }

        // Update control
        //--------------------------------------------------------------------
        if ((state != GuiState.Disabled) && !guiLocked && !guiControlExclusiveMode)
        {
            Vector2 mousePoint = GuiInput.PointerPosition;
            bool valueHasChanged = false;

            if (editMode)
            {
                state = GuiState.Pressed;

                int keyCount = 0;
                while (textValue[keyCount] != 0) keyCount++;

                // Add or remove minus symbol
                if (GuiInput.KeyPressed(KeyMinus))
                {
                    if (textValue[0] == '-')
                    {
                        for (int i = 0; i < keyCount; i++) textValue[i] = textValue[i + 1];

                        keyCount--;
                        valueHasChanged = true;
                    }
                    else if (keyCount < RAYGUI_VALUEBOX_MAX_CHARS)
                    {
                        if (keyCount == 0)
                        {
                            textValue[0] = (sbyte)'0';
                            textValue[1] = 0;
                            keyCount++;
                        }

                        for (int i = keyCount; i > -1; i--) textValue[i + 1] = textValue[i];

                        textValue[0] = (sbyte)'-';
                        keyCount++;
                        valueHasChanged = true;
                    }
                }

                // Add new digit to text value
                if ((keyCount >= 0) && (keyCount < RAYGUI_VALUEBOX_MAX_CHARS) && (GuiGetTextWidth(textValue) < bounds.Width))
                {
                    int key = GuiInput.InputKey;

                    // Only allow keys in range [48..57]
                    if ((key >= 48) && (key <= 57))
                    {
                        textValue[keyCount] = (sbyte)key;
                        keyCount++;
                        valueHasChanged = true;
                    }
                }

                // Delete text
                if ((keyCount > 0) && GuiInput.KeyPressed(KeyBackspace))
                {
                    keyCount--;
                    textValue[keyCount] = 0;
                    valueHasChanged = true;
                }

                if (valueHasChanged) *value = RaylibBackend.TextToInteger(textValue);

                // NOTE: Values are not clamped until user input finishes
                if ((GuiInput.KeyPressed(KeyEnter) || GuiInput.KeyPressed(KeyKpEnter)) || (!RaylibBackend.CheckCollisionPointRec(mousePoint, bounds) && GuiInput.ButtonPressed))
                {
                    if (*value > maxValue)
                    {
                        *value = maxValue;
                    }
                    else if (*value < minValue)
                    {
                        *value = minValue;
                    }

                    result = (int)GuiResult.Pressed;
                }
            }
            else
            {
                if (*value > maxValue)
                {
                    *value = maxValue;
                }
                else if (*value < minValue)
                {
                    *value = minValue;
                }

                if (RaylibBackend.CheckCollisionPointRec(mousePoint, bounds))
                {
                    state = GuiState.Focused;

                    if (GuiInput.ButtonPressed) result = (int)GuiResult.Pressed;
                }
            }
        }
        //--------------------------------------------------------------------

        // Draw control
        //--------------------------------------------------------------------
        Color baseColor = Color.Blank;
        if (state == GuiState.Pressed)
        {
            baseColor = RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.BaseColorPressed));
        }
        else if (state == GuiState.Disabled)
        {
            baseColor = RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.BaseColorDisabled));
        }

        GuiDrawRectangle(
            bounds,
            GuiGetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.BorderWidth),
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ValueBox, (int)GuiPropertyElement.Border + ((int)state * 3))),
            baseColor);
        GuiDrawText(
            textValue,
            GetTextBounds((int)GuiControl.ValueBox, bounds),
            (int)GuiTextAlignment.Center,
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ValueBox, (int)GuiPropertyElement.Text + ((int)state * 3))));

        // Draw cursor rectangle
        if (editMode)
        {
            // NOTE: ValueBox internal text is always centered
            Rectangle cursor = new Rectangle
            {
                X = bounds.X + (GuiGetTextWidth(textValue) / 2) + (bounds.Width / 2) + 1,
                Y = bounds.Y + GuiGetStyle((int)GuiControl.TextBox, (int)GuiControlProperty.BorderWidth) + 2,
                Width = 2,
                Height = bounds.Height - (GuiGetStyle((int)GuiControl.TextBox, (int)GuiControlProperty.BorderWidth) * 2) - 4
            };
            if (cursor.Height > bounds.Height) cursor.Height = bounds.Height - (GuiGetStyle((int)GuiControl.TextBox, (int)GuiControlProperty.BorderWidth) * 2);

            GuiDrawRectangle(cursor, 0, Color.Blank, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.BorderColorPressed)));
        }

        // Draw text label if provided
        GuiDrawText(
            text,
            textBounds,
            GuiGetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.TextAlignment) == (int)GuiTextAlignment.Right ? (int)GuiTextAlignment.Left : (int)GuiTextAlignment.Right,
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Label, (int)GuiPropertyElement.Text + ((int)state * 3))));
        //--------------------------------------------------------------------

        return result;
    }

    /// <summary>
    /// Value Box control, updates input text with numbers.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when a value was confirmed (Enter, or a click
    /// outside while editing).</returns>
    public static GuiResult GuiValueBox(Rectangle bounds, string? text, ref int value, int minValue, int maxValue, bool editMode)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (int* valuePointer = &value)
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiValueBox(bounds, (sbyte*)pointer, valuePointer, minValue, maxValue, editMode);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }

    /// <summary>
    /// Floating point Value Box control, updates input <paramref name="textValue"/> with numbers.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when a value was confirmed (Enter, or a click
    /// outside while editing).</returns>
    public static int GuiValueBoxFloat(Rectangle bounds, sbyte* text, sbyte* textValue, float* value, bool editMode)
    {
        int result = (int)GuiResult.None;
        GuiState state = guiState;

        Rectangle textBounds = default;
        if (text != null)
        {
            textBounds.Width = GuiGetTextWidth(text) + 2;
            textBounds.Height = GuiGetStyle(0, (int)GuiDefaultProperty.TextSize);
            textBounds.X = bounds.X + bounds.Width + GuiGetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.TextPadding);
            textBounds.Y = bounds.Y + (bounds.Height / 2) - (GuiGetStyle(0, (int)GuiDefaultProperty.TextSize) / 2);
            if (GuiGetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.TextAlignment) == (int)GuiTextAlignment.Left)
            {
                textBounds.X = bounds.X - textBounds.Width - GuiGetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.TextPadding);
            }
        }

        // Update control
        //--------------------------------------------------------------------
        if ((state != GuiState.Disabled) && !guiLocked && !guiControlExclusiveMode)
        {
            Vector2 mousePoint = GuiInput.PointerPosition;
            bool valueHasChanged = false;

            if (editMode)
            {
                state = GuiState.Pressed;

                int keyCount = 0;
                while (textValue[keyCount] != 0) keyCount++;

                // Add or remove minus symbol
                if (GuiInput.KeyPressed(KeyMinus))
                {
                    if (textValue[0] == '-')
                    {
                        for (int i = 0; i < keyCount; i++) textValue[i] = textValue[i + 1];

                        keyCount--;
                        valueHasChanged = true;
                    }
                    else if (keyCount < (RAYGUI_VALUEBOX_MAX_CHARS - 1))
                    {
                        if (keyCount == 0)
                        {
                            textValue[0] = (sbyte)'0';
                            textValue[1] = 0;
                            keyCount++;
                        }

                        for (int i = keyCount; i > -1; i--) textValue[i + 1] = textValue[i];

                        textValue[0] = (sbyte)'-';
                        keyCount++;
                        valueHasChanged = true;
                    }
                }

                // Only allow keys in range [48..57]
                if (keyCount < RAYGUI_VALUEBOX_MAX_CHARS)
                {
                    if (GuiGetTextWidth(textValue) < bounds.Width)
                    {
                        int key = GuiInput.InputKey;
                        if (((key >= 48) && (key <= 57))
                            || (key == '.')
                            || ((keyCount == 0) && (key == '+'))
                            || ((keyCount == 0) && (key == '-')))
                        {
                            textValue[keyCount] = (sbyte)key;
                            keyCount++;

                            valueHasChanged = true;
                        }
                    }
                }

                // Pressed backspace
                if (GuiInput.KeyPressed(KeyBackspace))
                {
                    if (keyCount > 0)
                    {
                        keyCount--;
                        textValue[keyCount] = 0;
                        valueHasChanged = true;
                    }
                }

                if (valueHasChanged) *value = RaylibBackend.TextToFloat(textValue);

                if ((GuiInput.KeyPressed(KeyEnter) || GuiInput.KeyPressed(KeyKpEnter))
                    || (!RaylibBackend.CheckCollisionPointRec(mousePoint, bounds) && GuiInput.ButtonPressed))
                {
                    result = (int)GuiResult.Pressed;
                }
            }
            else
            {
                if (RaylibBackend.CheckCollisionPointRec(mousePoint, bounds))
                {
                    state = GuiState.Focused;

                    if (GuiInput.ButtonPressed) result = (int)GuiResult.Pressed;
                }
            }
        }
        //--------------------------------------------------------------------

        // Draw control
        //--------------------------------------------------------------------
        Color baseColor = Color.Blank;
        if (state == GuiState.Pressed)
        {
            baseColor = RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.BaseColorPressed));
        }
        else if (state == GuiState.Disabled)
        {
            baseColor = RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.BaseColorDisabled));
        }

        GuiDrawRectangle(
            bounds,
            GuiGetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.BorderWidth),
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ValueBox, (int)GuiPropertyElement.Border + ((int)state * 3))),
            baseColor);
        GuiDrawText(
            textValue,
            GetTextBounds((int)GuiControl.ValueBox, bounds),
            (int)GuiTextAlignment.Center,
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ValueBox, (int)GuiPropertyElement.Text + ((int)state * 3))));

        // Draw cursor
        if (editMode)
        {
            // NOTE: ValueBox internal text is always centered
            Rectangle cursor = new Rectangle
            {
                X = bounds.X + (GuiGetTextWidth(textValue) / 2) + (bounds.Width / 2) + 1,
                Y = bounds.Y + (2 * GuiGetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.BorderWidth)),
                Width = 4,
                Height = bounds.Height - (4 * GuiGetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.BorderWidth))
            };
            GuiDrawRectangle(cursor, 0, Color.Blank, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.BorderColorPressed)));
        }

        // Draw text label if provided
        GuiDrawText(
            text,
            textBounds,
            GuiGetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.TextAlignment) == (int)GuiTextAlignment.Right ? (int)GuiTextAlignment.Left : (int)GuiTextAlignment.Right,
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Label, (int)GuiPropertyElement.Text + ((int)state * 3))));
        //--------------------------------------------------------------------

        return result;
    }

    /// <summary>
    /// Floating point Value Box control, editing the UTF-8 bytes in place with no allocation.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when a value was confirmed (Enter, or a click
    /// outside while editing).</returns>
    /// <remarks>
    /// <paramref name="textValue"/> must be at least 32 bytes: raygui sizes this control's
    /// editable buffer internally (<c>RAYGUI_VALUEBOX_MAX_CHARS</c>) rather than taking a
    /// <c>textSize</c> parameter, unlike <see cref="GuiTextBox(Rectangle, Span{byte}, bool)"/>.
    /// </remarks>
    public static int GuiValueBoxFloat(Rectangle bounds, string? text, Span<byte> textValue, ref float value, bool editMode)
    {
        Span<byte> labelScratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text labelUtf8 = new Utf8Text(text, labelScratch);

        try
        {
            fixed (float* valuePointer = &value)
            fixed (byte* labelPointer = labelUtf8.Bytes)
            fixed (byte* textValuePointer = textValue)
            {
                return GuiValueBoxFloat(bounds, (sbyte*)labelPointer, (sbyte*)textValuePointer, valuePointer, editMode);
            }
        }
        finally
        {
            labelUtf8.Dispose();
        }
    }

    /// <summary>
    /// Floating point Value Box control, rebuilding <paramref name="textValue"/> only in frames
    /// where it changed.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when a value was confirmed (Enter, or a click
    /// outside while editing).</returns>
    /// <remarks>Allocates only when the user edited the text. Use the span overload to avoid it entirely.</remarks>
    public static GuiResult GuiValueBoxFloat(Rectangle bounds, string? text, ref string? textValue, int textValueSize, ref float value, bool editMode)
    {
        Span<byte> labelScratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text labelUtf8 = new Utf8Text(text, labelScratch);

        Span<byte> valueScratch = stackalloc byte[EditableTextBuffer.StackThreshold * 2];
        EditableTextBuffer buffer = new EditableTextBuffer(textValue, textValueSize, valueScratch);

        try
        {
            GuiResult result;

            fixed (float* valuePointer = &value)
            fixed (byte* labelPointer = labelUtf8.Bytes)
            fixed (byte* valueBytesPointer = buffer.Bytes)
            {
                result = (GuiResult)GuiValueBoxFloat(bounds, (sbyte*)labelPointer, (sbyte*)valueBytesPointer, valuePointer, editMode);
            }

            buffer.TryWriteBack(ref textValue);
            return result;
        }
        finally
        {
            buffer.Dispose();
            labelUtf8.Dispose();
        }
    }

    /// <summary>
    /// Spinner control.
    /// </summary>
    /// <returns>Whatever the internal <see cref="GuiValueBox(Rectangle, sbyte*, int*, int, int, bool)"/>
    /// call returns.</returns>
    public static int GuiSpinner(Rectangle bounds, sbyte* text, int* value, int minValue, int maxValue, bool editMode)
    {
        int result = 1;
        GuiState state = guiState;

        int tempValue = *value;

        Rectangle valueBoxBounds = new Rectangle
        {
            X = bounds.X + GuiGetStyle((int)GuiControl.ValueBox, (int)GuiValueBoxProperty.Width) + GuiGetStyle((int)GuiControl.ValueBox, (int)GuiValueBoxProperty.Spacing),
            Y = bounds.Y,
            Width = bounds.Width - (2 * (GuiGetStyle((int)GuiControl.ValueBox, (int)GuiValueBoxProperty.Width) + GuiGetStyle((int)GuiControl.ValueBox, (int)GuiValueBoxProperty.Spacing))),
            Height = bounds.Height
        };
        Rectangle leftButtonBound = new Rectangle
        {
            X = bounds.X,
            Y = bounds.Y,
            Width = GuiGetStyle((int)GuiControl.ValueBox, (int)GuiValueBoxProperty.Width),
            Height = bounds.Height
        };
        Rectangle rightButtonBound = new Rectangle
        {
            X = bounds.X + bounds.Width - GuiGetStyle((int)GuiControl.ValueBox, (int)GuiValueBoxProperty.Width),
            Y = bounds.Y,
            Width = GuiGetStyle((int)GuiControl.ValueBox, (int)GuiValueBoxProperty.Width),
            Height = bounds.Height
        };

        Rectangle textBounds = default;
        if (text != null)
        {
            textBounds.Width = GuiGetTextWidth(text) + 2;
            textBounds.Height = GuiGetStyle(0, (int)GuiDefaultProperty.TextSize);
            textBounds.X = bounds.X + bounds.Width + GuiGetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.TextPadding);
            textBounds.Y = bounds.Y + (bounds.Height / 2) - (GuiGetStyle(0, (int)GuiDefaultProperty.TextSize) / 2);
            if (GuiGetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.TextAlignment) == (int)GuiTextAlignment.Left)
            {
                textBounds.X = bounds.X - textBounds.Width - GuiGetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.TextPadding);
            }
        }

        // Update control
        //--------------------------------------------------------------------
        if ((state != GuiState.Disabled) && !guiLocked && !guiControlExclusiveMode)
        {
            Vector2 mousePoint = GuiInput.PointerPosition;

            // Check spinner state
            if (RaylibBackend.CheckCollisionPointRec(mousePoint, bounds))
            {
                if (GuiInput.ButtonDown)
                {
                    state = GuiState.Pressed;
                }
                else
                {
                    state = GuiState.Focused;
                }
            }
        }

        if (GuiButton(leftButtonBound, GuiIconText((int)GuiIconName.IconArrowLeftFill, null)) != 0) tempValue--;
        if (GuiButton(rightButtonBound, GuiIconText((int)GuiIconName.IconArrowRightFill, null)) != 0) tempValue++;

        if (!editMode)
        {
            if (tempValue < minValue) tempValue = minValue;
            if (tempValue > maxValue) tempValue = maxValue;
        }
        //--------------------------------------------------------------------

        // Draw control
        //--------------------------------------------------------------------
        result = GuiValueBox(valueBoxBounds, (sbyte*)null, &tempValue, minValue, maxValue, editMode);

        // Draw value selector custom buttons
        // NOTE: BorderWidth and TextAlignment forced values
        // These four GuiSetStyle calls have no observable effect: raygui itself never draws
        // another button between setting BUTTON's style and restoring it right back (raygui.h
        // 3118-3124). Kept anyway, matching the pinned header exactly.
        int tempBorderWidth = GuiGetStyle((int)GuiControl.Button, (int)GuiControlProperty.BorderWidth);
        int tempTextAlign = GuiGetStyle((int)GuiControl.Button, (int)GuiControlProperty.TextAlignment);
        GuiSetStyle((int)GuiControl.Button, (int)GuiControlProperty.BorderWidth, GuiGetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.BorderWidth));
        GuiSetStyle((int)GuiControl.Button, (int)GuiControlProperty.TextAlignment, (int)GuiTextAlignment.Center);

        GuiSetStyle((int)GuiControl.Button, (int)GuiControlProperty.TextAlignment, tempTextAlign);
        GuiSetStyle((int)GuiControl.Button, (int)GuiControlProperty.BorderWidth, tempBorderWidth);

        // Draw text label if provided
        GuiDrawText(
            text,
            textBounds,
            GuiGetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.TextAlignment) == (int)GuiTextAlignment.Right ? (int)GuiTextAlignment.Left : (int)GuiTextAlignment.Right,
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Label, (int)GuiPropertyElement.Text + ((int)state * 3))));
        //--------------------------------------------------------------------

        *value = tempValue;

        return result;
    }

    /// <summary>
    /// Spinner control.
    /// </summary>
    /// <returns>Whatever the internal Value Box call returns.</returns>
    public static GuiResult GuiSpinner(Rectangle bounds, string? text, ref int value, int minValue, int maxValue, bool editMode)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (int* valuePointer = &value)
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiSpinner(bounds, (sbyte*)pointer, valuePointer, minValue, maxValue, editMode);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }

    /// <summary>
    /// Slider control with pro parameters. Other GuiSlider*() controls use this one.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the value changed.</returns>
    public static int GuiSlider(Rectangle bounds, sbyte* textLeft, sbyte* textRight, float* value, float minValue, float maxValue)
    {
        int result = (int)GuiResult.None;
        GuiState state = guiState;

        float temp = (maxValue - minValue) / 2.0f;
        if (value == null) value = &temp;

        float prevValue = *value;

        int sliderWidth = GuiGetStyle((int)GuiControl.Slider, (int)GuiSliderProperty.Width);

        Rectangle slider = new Rectangle
        {
            X = bounds.X,
            Y = bounds.Y + GuiGetStyle((int)GuiControl.Slider, (int)GuiControlProperty.BorderWidth) + GuiGetStyle((int)GuiControl.Slider, (int)GuiSliderProperty.Padding),
            Width = 0,
            Height = bounds.Height - (2 * GuiGetStyle((int)GuiControl.Slider, (int)GuiControlProperty.BorderWidth)) - (2 * GuiGetStyle((int)GuiControl.Slider, (int)GuiSliderProperty.Padding))
        };

        // Update control
        //--------------------------------------------------------------------
        if ((state != GuiState.Disabled) && !guiLocked)
        {
            Vector2 mousePoint = GuiInput.PointerPosition;

            if (guiControlExclusiveMode) // Allows to keep dragging outside of bounds
            {
                if (GuiInput.ButtonDown)
                {
                    if (((int)bounds.X == (int)guiControlExclusiveRec.X) && ((int)bounds.Y == (int)guiControlExclusiveRec.Y)
                        && ((int)bounds.Width == (int)guiControlExclusiveRec.Width) && ((int)bounds.Height == (int)guiControlExclusiveRec.Height))
                    {
                        state = GuiState.Pressed;
                        // Get equivalent value and slider position from mousePosition.x
                        *value = ((maxValue - minValue) * ((mousePoint.X - bounds.X - (sliderWidth / 2)) / (bounds.Width - sliderWidth))) + minValue;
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
                if (GuiInput.ButtonDown)
                {
                    state = GuiState.Pressed;
                    guiControlExclusiveMode = true;
                    guiControlExclusiveRec = bounds; // Store bounds as an identifier when dragging starts

                    if (!RaylibBackend.CheckCollisionPointRec(mousePoint, slider))
                    {
                        // Get equivalent value and slider position from mousePosition.x
                        *value = ((maxValue - minValue) * ((mousePoint.X - bounds.X - (sliderWidth / 2)) / (bounds.Width - sliderWidth))) + minValue;
                    }
                }
                else
                {
                    state = GuiState.Focused;
                }
            }

            if (*value > maxValue)
            {
                *value = maxValue;
            }
            else if (*value < minValue)
            {
                *value = minValue;
            }
        }

        // Slider bar limits check
        float sliderValue = ((*value - minValue) / (maxValue - minValue)) * (bounds.Width - sliderWidth - (2 * GuiGetStyle((int)GuiControl.Slider, (int)GuiControlProperty.BorderWidth)));
        if (sliderWidth > 0) // Slider
        {
            slider.X += sliderValue;
            slider.Width = sliderWidth;
            if (slider.X <= (bounds.X + GuiGetStyle((int)GuiControl.Slider, (int)GuiControlProperty.BorderWidth)))
            {
                slider.X = bounds.X + GuiGetStyle((int)GuiControl.Slider, (int)GuiControlProperty.BorderWidth);
            }
            else if ((slider.X + slider.Width) >= (bounds.X + bounds.Width))
            {
                slider.X = bounds.X + bounds.Width - slider.Width - GuiGetStyle((int)GuiControl.Slider, (int)GuiControlProperty.BorderWidth);
            }
        }
        else if (sliderWidth == 0) // SliderBar
        {
            slider.X += GuiGetStyle((int)GuiControl.Slider, (int)GuiControlProperty.BorderWidth);
            slider.Width = sliderValue;
            if (slider.Width > bounds.Width) slider.Width = bounds.Width - (2 * GuiGetStyle((int)GuiControl.Slider, (int)GuiControlProperty.BorderWidth));
        }

        if (prevValue != *value) result = (int)GuiResult.Changed;
        //--------------------------------------------------------------------

        // Draw control
        //--------------------------------------------------------------------
        GuiDrawRectangle(
            bounds,
            GuiGetStyle((int)GuiControl.Slider, (int)GuiControlProperty.BorderWidth),
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Slider, (int)GuiPropertyElement.Border + ((int)state * 3))),
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Slider, state != GuiState.Disabled ? (int)GuiControlProperty.BaseColorNormal : (int)GuiControlProperty.BaseColorDisabled)));

        // Draw slider internal bar (depends on state)
        if (state == GuiState.Normal)
        {
            GuiDrawRectangle(slider, 0, Color.Blank, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Slider, (int)GuiControlProperty.BaseColorPressed)));
        }
        else if (state == GuiState.Focused)
        {
            GuiDrawRectangle(slider, 0, Color.Blank, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Slider, (int)GuiControlProperty.TextColorFocused)));
        }
        else if (state == GuiState.Pressed)
        {
            GuiDrawRectangle(slider, 0, Color.Blank, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Slider, (int)GuiControlProperty.TextColorPressed)));
        }
        else if (state == GuiState.Disabled)
        {
            GuiDrawRectangle(slider, 0, Color.Blank, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Slider, (int)GuiControlProperty.TextColorDisabled)));
        }

        // Draw left/right text if provided
        if (textLeft != null)
        {
            Rectangle leftTextBounds = default;
            leftTextBounds.Width = GuiGetTextWidth(textLeft);
            leftTextBounds.Height = GuiGetStyle(0, (int)GuiDefaultProperty.TextSize);
            leftTextBounds.X = bounds.X - leftTextBounds.Width - GuiGetStyle((int)GuiControl.Slider, (int)GuiControlProperty.TextPadding);
            leftTextBounds.Y = bounds.Y + (bounds.Height / 2) - (GuiGetStyle(0, (int)GuiDefaultProperty.TextSize) / 2);

            GuiDrawText(textLeft, leftTextBounds, (int)GuiTextAlignment.Right, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Label, (int)GuiPropertyElement.Text + ((int)state * 3))));
        }

        if (textRight != null)
        {
            Rectangle rightTextBounds = default;
            rightTextBounds.Width = GuiGetTextWidth(textRight);
            rightTextBounds.Height = GuiGetStyle(0, (int)GuiDefaultProperty.TextSize);
            rightTextBounds.X = bounds.X + bounds.Width + GuiGetStyle((int)GuiControl.Slider, (int)GuiControlProperty.TextPadding);
            rightTextBounds.Y = bounds.Y + (bounds.Height / 2) - (GuiGetStyle(0, (int)GuiDefaultProperty.TextSize) / 2);

            GuiDrawText(textRight, rightTextBounds, (int)GuiTextAlignment.Left, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Label, (int)GuiPropertyElement.Text + ((int)state * 3))));
        }
        //--------------------------------------------------------------------

        return result;
    }

    /// <summary>
    /// Slider control with pro parameters. Other GuiSlider*() controls use this one.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the value changed.</returns>
    public static GuiResult GuiSlider(Rectangle bounds, string? textLeft, string? textRight, ref float value, float minValue, float maxValue)
    {
        Span<byte> leftScratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text leftUtf8 = new Utf8Text(textLeft, leftScratch);

        Span<byte> rightScratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text rightUtf8 = new Utf8Text(textRight, rightScratch);

        try
        {
            fixed (float* valuePointer = &value)
            fixed (byte* leftPointer = leftUtf8.Bytes)
            fixed (byte* rightPointer = rightUtf8.Bytes)
            {
                return (GuiResult)GuiSlider(bounds, (sbyte*)leftPointer, (sbyte*)rightPointer, valuePointer, minValue, maxValue);
            }
        }
        finally
        {
            leftUtf8.Dispose();
            rightUtf8.Dispose();
        }
    }

    /// <summary>
    /// Slider Bar control extended, returns selected value.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the value changed.</returns>
    public static int GuiSliderBar(Rectangle bounds, sbyte* textLeft, sbyte* textRight, float* value, float minValue, float maxValue)
    {
        int preSliderWidth = GuiGetStyle((int)GuiControl.Slider, (int)GuiSliderProperty.Width);
        GuiSetStyle((int)GuiControl.Slider, (int)GuiSliderProperty.Width, 0);
        int result = GuiSlider(bounds, textLeft, textRight, value, minValue, maxValue);
        GuiSetStyle((int)GuiControl.Slider, (int)GuiSliderProperty.Width, preSliderWidth);

        return result;
    }

    /// <summary>
    /// Slider Bar control extended, returns selected value.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the value changed.</returns>
    public static GuiResult GuiSliderBar(Rectangle bounds, string? textLeft, string? textRight, ref float value, float minValue, float maxValue)
    {
        Span<byte> leftScratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text leftUtf8 = new Utf8Text(textLeft, leftScratch);

        Span<byte> rightScratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text rightUtf8 = new Utf8Text(textRight, rightScratch);

        try
        {
            fixed (float* valuePointer = &value)
            fixed (byte* leftPointer = leftUtf8.Bytes)
            fixed (byte* rightPointer = rightUtf8.Bytes)
            {
                return (GuiResult)GuiSliderBar(bounds, (sbyte*)leftPointer, (sbyte*)rightPointer, valuePointer, minValue, maxValue);
            }
        }
        finally
        {
            leftUtf8.Dispose();
            rightUtf8.Dispose();
        }
    }

    /// <summary>
    /// Progress Bar control extended, shows current progress value.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the value changed.</returns>
    public static int GuiProgressBar(Rectangle bounds, sbyte* textLeft, sbyte* textRight, float* value, float minValue, float maxValue)
    {
        int result = (int)GuiResult.None;
        GuiState state = guiState;

        float temp = (maxValue - minValue) / 2.0f;
        if (value == null) value = &temp;
        float prevValue = *value;

        Rectangle progress = new Rectangle
        {
            X = bounds.X + GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderWidth),
            Y = bounds.Y + GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderWidth) + GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiProgressBarProperty.Padding),
            Width = 0,
            Height = bounds.Height - GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderWidth) - (2 * GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiProgressBarProperty.Padding)) - 1
        };

        // Update control
        //--------------------------------------------------------------------
        if (*value > maxValue) *value = maxValue;

        // WARNING: Working with floats could lead to rounding issues
        if (state != GuiState.Disabled)
        {
            progress.Width = (*value / (maxValue - minValue)) * (bounds.Width - (2 * GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderWidth)));
        }

        if (prevValue != *value) result = (int)GuiResult.Changed;
        //--------------------------------------------------------------------

        // Draw control
        //--------------------------------------------------------------------
        if (state == GuiState.Disabled)
        {
            GuiDrawRectangle(
                bounds,
                GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderWidth),
                RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiPropertyElement.Border + ((int)state * 3))),
                Color.Blank);
        }
        else
        {
            if (*value > minValue)
            {
                // Draw progress bar with colored border, more visual
                GuiDrawRectangle(
                    new Rectangle { X = bounds.X, Y = bounds.Y, Width = (int)progress.Width + GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderWidth), Height = GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderWidth) },
                    0, Color.Blank, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderColorFocused)));
                GuiDrawRectangle(
                    new Rectangle { X = bounds.X, Y = bounds.Y + 1, Width = GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderWidth), Height = bounds.Height - 2 },
                    0, Color.Blank, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderColorFocused)));
                GuiDrawRectangle(
                    new Rectangle { X = bounds.X, Y = bounds.Y + bounds.Height - 1, Width = (int)progress.Width + GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderWidth), Height = GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderWidth) },
                    0, Color.Blank, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderColorFocused)));
            }
            else
            {
                GuiDrawRectangle(
                    new Rectangle { X = bounds.X, Y = bounds.Y, Width = GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderWidth), Height = bounds.Height + GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderWidth) - 1 },
                    0, Color.Blank, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderColorNormal)));
            }

            if (*value >= maxValue)
            {
                GuiDrawRectangle(
                    new Rectangle { X = bounds.X + progress.Width + GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderWidth), Y = bounds.Y, Width = GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderWidth), Height = bounds.Height + GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderWidth) - 1 },
                    0, Color.Blank, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderColorFocused)));
            }
            else
            {
                // Draw borders not yet reached by value
                GuiDrawRectangle(
                    new Rectangle { X = bounds.X + (int)progress.Width + GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderWidth), Y = bounds.Y, Width = bounds.Width - GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderWidth) - (int)progress.Width - 1, Height = GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderWidth) },
                    0, Color.Blank, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderColorNormal)));
                GuiDrawRectangle(
                    new Rectangle { X = bounds.X + (int)progress.Width + GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderWidth), Y = bounds.Y + bounds.Height - 1, Width = bounds.Width - GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderWidth) - (int)progress.Width - 1, Height = GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderWidth) },
                    0, Color.Blank, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderColorNormal)));
                GuiDrawRectangle(
                    new Rectangle { X = bounds.X + bounds.Width - GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderWidth), Y = bounds.Y, Width = GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderWidth), Height = bounds.Height + GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderWidth) - 1 },
                    0, Color.Blank, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderColorNormal)));
            }

            // Draw slider internal progress bar (depends on state)
            if (GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiProgressBarProperty.Side) == 0) // Left-->Right
            {
                GuiDrawRectangle(progress, 0, Color.Blank, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BaseColorPressed)));
            }
            else // Right-->Left
            {
                progress.X = bounds.X + bounds.Width - progress.Width - GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BorderWidth);
                GuiDrawRectangle(progress, 0, Color.Blank, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.BaseColorPressed)));
            }
        }

        // Draw left/right text if provided
        if (textLeft != null)
        {
            Rectangle leftTextBounds = default;
            leftTextBounds.Width = GuiGetTextWidth(textLeft);
            leftTextBounds.Height = GuiGetStyle(0, (int)GuiDefaultProperty.TextSize);
            leftTextBounds.X = bounds.X - leftTextBounds.Width - GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.TextPadding);
            leftTextBounds.Y = bounds.Y + (bounds.Height / 2) - (GuiGetStyle(0, (int)GuiDefaultProperty.TextSize) / 2);

            GuiDrawText(textLeft, leftTextBounds, (int)GuiTextAlignment.Right, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Label, (int)GuiPropertyElement.Text + ((int)state * 3))));
        }

        if (textRight != null)
        {
            Rectangle rightTextBounds = default;
            rightTextBounds.Width = GuiGetTextWidth(textRight);
            rightTextBounds.Height = GuiGetStyle(0, (int)GuiDefaultProperty.TextSize);
            rightTextBounds.X = bounds.X + bounds.Width + GuiGetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.TextPadding);
            rightTextBounds.Y = bounds.Y + (bounds.Height / 2) - (GuiGetStyle(0, (int)GuiDefaultProperty.TextSize) / 2);

            GuiDrawText(textRight, rightTextBounds, (int)GuiTextAlignment.Left, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Label, (int)GuiPropertyElement.Text + ((int)state * 3))));
        }
        //--------------------------------------------------------------------

        return result;
    }

    /// <summary>
    /// Progress Bar control extended, shows current progress value.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the value changed.</returns>
    public static GuiResult GuiProgressBar(Rectangle bounds, string? textLeft, string? textRight, ref float value, float minValue, float maxValue)
    {
        Span<byte> leftScratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text leftUtf8 = new Utf8Text(textLeft, leftScratch);

        Span<byte> rightScratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text rightUtf8 = new Utf8Text(textRight, rightScratch);

        try
        {
            fixed (float* valuePointer = &value)
            fixed (byte* leftPointer = leftUtf8.Bytes)
            fixed (byte* rightPointer = rightUtf8.Bytes)
            {
                return (GuiResult)GuiProgressBar(bounds, (sbyte*)leftPointer, (sbyte*)rightPointer, valuePointer, minValue, maxValue);
            }
        }
        finally
        {
            leftUtf8.Dispose();
            rightUtf8.Dispose();
        }
    }

    private const float RAYGUI_GRID_ALPHA = 0.15f;

    /// <summary>
    /// Grid control.
    /// </summary>
    /// <remarks><paramref name="text"/> is unused: raygui.h:4536 never reads it in the function
    /// body.</remarks>
    /// <returns><see cref="GuiResult.Pressed"/> when the mouse is over the grid.</returns>
    public static int GuiGrid(Rectangle bounds, sbyte* text, float spacing, int subdivs, Vector2* mouseCell)
    {
        int result = (int)GuiResult.None;
        GuiState state = guiState;

        Vector2 mousePoint = GuiInput.PointerPosition;
        Vector2 currentMouseCell = new Vector2 { X = -1, Y = -1 };

        float spaceWidth = spacing / subdivs;
        int linesV = (int)(bounds.Width / spaceWidth) + 1;
        int linesH = (int)(bounds.Height / spaceWidth) + 1;

        int color = GuiGetStyle(0, (int)GuiDefaultProperty.LineColor);

        // Update control
        //--------------------------------------------------------------------
        if ((state != GuiState.Disabled) && !guiLocked && !guiControlExclusiveMode)
        {
            if (RaylibBackend.CheckCollisionPointRec(mousePoint, bounds))
            {
                // NOTE: Cell values must be the upper left of the cell the mouse is in
                currentMouseCell.X = MathF.Floor((mousePoint.X - bounds.X) / spacing);
                currentMouseCell.Y = MathF.Floor((mousePoint.Y - bounds.Y) / spacing);

                result = (int)GuiResult.Pressed;
            }
        }
        //--------------------------------------------------------------------

        // Draw control
        //--------------------------------------------------------------------
        if (state == GuiState.Disabled) color = GuiGetStyle(0, (int)GuiControlProperty.BorderColorDisabled);

        if (subdivs > 0)
        {
            // Draw vertical grid lines
            for (int i = 0; i < linesV; i++)
            {
                Rectangle lineV = new Rectangle { X = bounds.X + (spacing * i / subdivs), Y = bounds.Y, Width = 1, Height = bounds.Height + 1 };
                GuiDrawRectangle(lineV, 0, Color.Blank, (i % subdivs) == 0 ? GuiFade(RaylibBackend.GetColor(color), RAYGUI_GRID_ALPHA * 4) : GuiFade(RaylibBackend.GetColor(color), RAYGUI_GRID_ALPHA));
            }

            // Draw horizontal grid lines
            for (int i = 0; i < linesH; i++)
            {
                Rectangle lineH = new Rectangle { X = bounds.X, Y = bounds.Y + (spacing * i / subdivs), Width = bounds.Width + 1, Height = 1 };
                GuiDrawRectangle(lineH, 0, Color.Blank, (i % subdivs) == 0 ? GuiFade(RaylibBackend.GetColor(color), RAYGUI_GRID_ALPHA * 4) : GuiFade(RaylibBackend.GetColor(color), RAYGUI_GRID_ALPHA));
            }
        }

        if (mouseCell != null) *mouseCell = currentMouseCell;

        return result;
    }

    /// <summary>
    /// Grid control.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when the mouse is over the grid.</returns>
    public static GuiResult GuiGrid(Rectangle bounds, string? text, float spacing, int subdivs, ref Vector2 mouseCell)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (Vector2* mouseCellPointer = &mouseCell)
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiGrid(bounds, (sbyte*)pointer, spacing, subdivs, mouseCellPointer);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }

    /// <summary>
    /// Status Bar control.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when the control was clicked.</returns>
    public static int GuiStatusBar(Rectangle bounds, sbyte* text)
    {
        int result = (int)GuiResult.None;
        GuiState state = guiState;

        // Update control
        //--------------------------------------------------------------------
        if ((state != GuiState.Disabled) && !guiLocked && !guiControlExclusiveMode)
        {
            Vector2 mousePoint = GuiInput.PointerPosition;

            // Check checkbox state
            if (RaylibBackend.CheckCollisionPointRec(mousePoint, bounds))
            {
                //if (GUI_BUTTON_DOWN) state = STATE_PRESSED;
                //else state = STATE_FOCUSED;

                if (GuiInput.ButtonReleased) result = (int)GuiResult.Pressed;
            }
        }
        //--------------------------------------------------------------------

        // Draw control
        //--------------------------------------------------------------------
        GuiDrawRectangle(
            bounds,
            GuiGetStyle((int)GuiControl.StatusBar, (int)GuiControlProperty.BorderWidth),
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.StatusBar, (int)GuiPropertyElement.Border + ((int)state * 3))),
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.StatusBar, (int)GuiPropertyElement.Base + ((int)state * 3))));
        GuiDrawText(
            text,
            GetTextBounds((int)GuiControl.StatusBar, bounds),
            GuiGetStyle((int)GuiControl.StatusBar, (int)GuiControlProperty.TextAlignment),
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.StatusBar, (int)GuiPropertyElement.Text + ((int)state * 3))));
        //--------------------------------------------------------------------

        return result;
    }

    /// <summary>
    /// Status Bar control.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when the control was clicked.</returns>
    public static GuiResult GuiStatusBar(Rectangle bounds, string? text)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiStatusBar(bounds, (sbyte*)pointer);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }

    /// <summary>
    /// Dummy rectangle control, intended for placeholding.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when the control was clicked.</returns>
    public static int GuiDummyRec(Rectangle bounds, sbyte* text)
    {
        int result = (int)GuiResult.None;
        GuiState state = guiState;

        // Update control
        //--------------------------------------------------------------------
        if ((state != GuiState.Disabled) && !guiLocked && !guiControlExclusiveMode)
        {
            Vector2 mousePoint = GuiInput.PointerPosition;

            // Check button state
            if (RaylibBackend.CheckCollisionPointRec(mousePoint, bounds))
            {
                if (GuiInput.ButtonDown)
                {
                    state = GuiState.Pressed;
                }
                else
                {
                    state = GuiState.Focused;
                }

                if (GuiInput.ButtonReleased) result = (int)GuiResult.Pressed;
            }
        }
        //--------------------------------------------------------------------

        // Draw control
        //--------------------------------------------------------------------
        GuiDrawRectangle(
            bounds,
            0,
            Color.Blank,
            RaylibBackend.GetColor(GuiGetStyle(0, state != GuiState.Disabled ? (int)GuiControlProperty.BaseColorNormal : (int)GuiControlProperty.BaseColorDisabled)));
        GuiDrawText(
            text,
            GetTextBounds(0, bounds),
            (int)GuiTextAlignment.Center,
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Button, state != GuiState.Disabled ? (int)GuiControlProperty.TextColorNormal : (int)GuiControlProperty.TextColorDisabled)));
        //------------------------------------------------------------------

        return result;
    }

    /// <summary>
    /// Dummy rectangle control, intended for placeholding.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when the control was clicked.</returns>
    public static GuiResult GuiDummyRec(Rectangle bounds, string? text)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiDummyRec(bounds, (sbyte*)pointer);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }
}
