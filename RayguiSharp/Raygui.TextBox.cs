// Port of raygui.h 5.0: Gui Controls Functions Definition, text box

using System;
using System.Numerics;
using RayguiSharp.Internal;
using Raylib_cs;

namespace RayguiSharp;

public static unsafe partial class Raygui
{
    private const int RAYGUI_TEXTBOX_AUTO_CURSOR_COOLDOWN = 20;

    private const int RAYGUI_TEXTBOX_AUTO_CURSOR_DELAY = 1;

    // The raylib key codes raygui reads, taken from the binding so they follow any renumbering.
    private const int KeyV = (int)KeyboardKey.V;

    private const int KeyEnter = (int)KeyboardKey.Enter;

    private const int KeyBackspace = (int)KeyboardKey.Backspace;

    private const int KeyDelete = (int)KeyboardKey.Delete;

    private const int KeyRight = (int)KeyboardKey.Right;

    private const int KeyLeft = (int)KeyboardKey.Left;

    private const int KeyDown = (int)KeyboardKey.Down;

    private const int KeyUp = (int)KeyboardKey.Up;

    private const int KeyHome = (int)KeyboardKey.Home;

    private const int KeyEnd = (int)KeyboardKey.End;

    private const int KeyLeftControl = (int)KeyboardKey.LeftControl;

    private const int KeyRightControl = (int)KeyboardKey.RightControl;

    private const int KeyMinus = (int)KeyboardKey.Minus;

    private const int KeyKpEnter = (int)KeyboardKey.KpEnter;

    private static int textBoxCursorIndex;

    private static int autoCursorCounter;

    /// <summary>
    /// Text Box control, updates the text in place while in edit mode.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when edit mode should be toggled by the caller.</returns>
    public static int GuiTextBox(Rectangle bounds, sbyte* text, int textSize, bool editMode)
    {
        int result = (int)GuiResult.None;
        GuiState state = guiState;

        bool multiline = false;
        int wrapMode = GuiGetStyle(0, (int)GuiDefaultProperty.TextWrapMode);

        Rectangle textBounds = GetTextBounds((int)GuiControl.TextBox, bounds);
        int textLength = Length(text);
        int thisCursorIndex = textBoxCursorIndex;
        if (thisCursorIndex > textLength) thisCursorIndex = textLength;
        int textWidth = GuiGetTextWidth(text) - GuiGetTextWidth(text + thisCursorIndex);
        int textIndexOffset = 0;

        Rectangle cursor = new Rectangle
        {
            X = textBounds.X + textWidth + GuiGetStyle(0, (int)GuiDefaultProperty.TextSpacing),
            Y = textBounds.Y + (textBounds.Height / 2) - GuiGetStyle(0, (int)GuiDefaultProperty.TextSize),
            Width = 2,
            Height = GuiGetStyle(0, (int)GuiDefaultProperty.TextSize) * 2
        };

        if (cursor.Height >= bounds.Height) cursor.Height = bounds.Height - (GuiGetStyle((int)GuiControl.TextBox, (int)GuiControlProperty.BorderWidth) * 2);
        if (cursor.Y < bounds.Y + GuiGetStyle((int)GuiControl.TextBox, (int)GuiControlProperty.BorderWidth)) cursor.Y = bounds.Y + GuiGetStyle((int)GuiControl.TextBox, (int)GuiControlProperty.BorderWidth);

        Rectangle mouseCursor = cursor;
        mouseCursor.X = -1;
        mouseCursor.Width = 1;

        // Update control
        //--------------------------------------------------------------------
        // WARNING: Text editing is only supported under certain conditions:
        if ((state != GuiState.Disabled)
            && (GuiGetStyle((int)GuiControl.TextBox, (int)GuiTextBoxProperty.TextReadonly) == 0)
            && !guiLocked
            && !guiControlExclusiveMode
            && (wrapMode == (int)GuiTextWrapMode.None))
        {
            Vector2 mousePosition = GuiInput.PointerPosition;

            if (editMode)
            {
                // NOTE: Keystrokes are handled repeatedly when button is held down for some time
                if (GuiInput.KeyDown(KeyLeft) || GuiInput.KeyDown(KeyRight)
                    || GuiInput.KeyDown(KeyUp) || GuiInput.KeyDown(KeyDown)
                    || GuiInput.KeyDown(KeyBackspace) || GuiInput.KeyDown(KeyDelete))
                {
                    autoCursorCounter++;
                }
                else
                {
                    autoCursorCounter = 0;
                }

                bool autoCursorShouldTrigger = (autoCursorCounter > RAYGUI_TEXTBOX_AUTO_CURSOR_COOLDOWN) && ((autoCursorCounter % RAYGUI_TEXTBOX_AUTO_CURSOR_DELAY) == 0);

                state = GuiState.Pressed;

                if (textBoxCursorIndex > textLength) textBoxCursorIndex = textLength;

                // If text does not fit in the textbox and current cursor position is out of bounds,
                // adding an index offset to text for drawing only what requires depending on cursor
                while (textWidth >= textBounds.Width)
                {
                    int skipped = 0;
                    RaylibBackend.GetCodepointNext(text + textIndexOffset, &skipped);

                    textIndexOffset += skipped;
                    textWidth = GuiGetTextWidth(text + textIndexOffset) - GuiGetTextWidth(text + textBoxCursorIndex);
                }

                int codepoint = GuiInput.InputKey;
                if (multiline && GuiInput.KeyPressed(KeyEnter)) codepoint = '\n';

                int codepointSize = 0;
                sbyte* charEncoded = RaylibBackend.CodepointToUTF8(codepoint, &codepointSize);

                if (GuiInput.KeyPressed(KeyV) && (GuiInput.KeyDown(KeyLeftControl) || GuiInput.KeyDown(KeyRightControl)))
                {
                    sbyte* pasteText = RaylibBackend.GetClipboardText();

                    if (pasteText != null)
                    {
                        int pasteLength = 0;
                        int pasteCodepointSize;

                        while (true)
                        {
                            pasteCodepointSize = 0;
                            int pasteCodepoint = RaylibBackend.GetCodepointNext(pasteText + pasteLength, &pasteCodepointSize);
                            if (textLength + pasteLength + pasteCodepointSize >= textSize) break;
                            if (!(multiline && (pasteCodepoint == '\n')) && !(pasteCodepoint >= 32)) break;
                            pasteLength += pasteCodepointSize;
                        }

                        if (pasteLength > 0)
                        {
                            for (int i = textLength + pasteLength; i > textBoxCursorIndex; i--) text[i] = text[i - pasteLength];
                            for (int i = 0; i < pasteLength; i++) text[textBoxCursorIndex + i] = pasteText[i];

                            textBoxCursorIndex += pasteLength;
                            textLength += pasteLength;
                            text[textLength] = 0;
                        }
                    }
                }
                else if (((multiline && (codepoint == '\n')) || (codepoint >= 32)) && ((textLength + codepointSize) < textSize))
                {
                    // Adding codepoint to text, at current cursor position
                    for (int i = textLength + codepointSize; i > textBoxCursorIndex; i--) text[i] = text[i - codepointSize];
                    for (int i = 0; i < codepointSize; i++) text[textBoxCursorIndex + i] = charEncoded[i];

                    textBoxCursorIndex += codepointSize;
                    textLength += codepointSize;
                    text[textLength] = 0;
                }

                if ((textLength > 0) && GuiInput.KeyPressed(KeyHome)) textBoxCursorIndex = 0;

                if ((textLength > textBoxCursorIndex) && GuiInput.KeyPressed(KeyEnd)) textBoxCursorIndex = textLength;

                if ((textLength > textBoxCursorIndex) && GuiInput.KeyPressed(KeyDelete) && (GuiInput.KeyDown(KeyLeftControl) || GuiInput.KeyDown(KeyRightControl)))
                {
                    int offset = textBoxCursorIndex;
                    int accCodepointSize = 0;
                    int nextCodepointSize = 0;
                    int nextCodepoint = RaylibBackend.GetCodepointNext(text + offset, &nextCodepointSize);
                    bool puctuation = IsPunct(nextCodepoint & 0xff);

                    while (offset < textLength)
                    {
                        if ((puctuation && !IsPunct(nextCodepoint & 0xff))
                            || (!puctuation && (IsSpace(nextCodepoint & 0xff) || IsPunct(nextCodepoint & 0xff))))
                        {
                            break;
                        }

                        offset += nextCodepointSize;
                        accCodepointSize += nextCodepointSize;
                        nextCodepoint = RaylibBackend.GetCodepointNext(text + offset, &nextCodepointSize);
                    }

                    while (offset < textLength)
                    {
                        if (!IsSpace(nextCodepoint & 0xff)) break;

                        offset += nextCodepointSize;
                        accCodepointSize += nextCodepointSize;
                        nextCodepoint = RaylibBackend.GetCodepointNext(text + offset, &nextCodepointSize);
                    }

                    for (int i = offset; i <= textLength; i++) text[i - accCodepointSize] = text[i];

                    textLength -= accCodepointSize;
                }
                else if ((textLength > textBoxCursorIndex) && (GuiInput.KeyPressed(KeyDelete) || (GuiInput.KeyDown(KeyDelete) && autoCursorShouldTrigger)))
                {
                    int nextCodepointSize = 0;
                    RaylibBackend.GetCodepointNext(text + textBoxCursorIndex, &nextCodepointSize);

                    for (int i = textBoxCursorIndex + nextCodepointSize; i <= textLength; i++) text[i - nextCodepointSize] = text[i];

                    textLength -= nextCodepointSize;
                }

                if ((textBoxCursorIndex > 0) && GuiInput.KeyPressed(KeyBackspace) && (GuiInput.KeyDown(KeyLeftControl) || GuiInput.KeyDown(KeyRightControl)))
                {
                    int offset = textBoxCursorIndex;
                    int accCodepointSize = 0;
                    int prevCodepointSize = 0;
                    int prevCodepoint = 0;

                    while (offset > 0)
                    {
                        prevCodepoint = RaylibBackend.GetCodepointPrevious(text + offset, &prevCodepointSize);
                        if (!IsSpace(prevCodepoint & 0xff)) break;

                        offset -= prevCodepointSize;
                        accCodepointSize += prevCodepointSize;
                    }

                    bool puctuation = IsPunct(prevCodepoint & 0xff);

                    while (offset > 0)
                    {
                        prevCodepoint = RaylibBackend.GetCodepointPrevious(text + offset, &prevCodepointSize);
                        if ((puctuation && !IsPunct(prevCodepoint & 0xff))
                            || (!puctuation && (IsSpace(prevCodepoint & 0xff) || IsPunct(prevCodepoint & 0xff))))
                        {
                            break;
                        }

                        offset -= prevCodepointSize;
                        accCodepointSize += prevCodepointSize;
                    }

                    for (int i = textBoxCursorIndex; i <= textLength; i++) text[i - accCodepointSize] = text[i];

                    textLength -= accCodepointSize;
                    textBoxCursorIndex -= accCodepointSize;
                }
                else if ((textBoxCursorIndex > 0) && (GuiInput.KeyPressed(KeyBackspace) || (GuiInput.KeyDown(KeyBackspace) && autoCursorShouldTrigger)))
                {
                    int prevCodepointSize = 0;
                    RaylibBackend.GetCodepointPrevious(text + textBoxCursorIndex, &prevCodepointSize);

                    for (int i = textBoxCursorIndex; i <= textLength; i++) text[i - prevCodepointSize] = text[i];

                    textLength -= prevCodepointSize;
                    textBoxCursorIndex -= prevCodepointSize;
                }

                // Move cursor position with keys
                if ((textBoxCursorIndex > 0) && GuiInput.KeyPressed(KeyLeft) && (GuiInput.KeyDown(KeyLeftControl) || GuiInput.KeyDown(KeyRightControl)))
                {
                    int offset = textBoxCursorIndex;
                    int prevCodepointSize = 0;
                    int prevCodepoint = 0;

                    while (offset > 0)
                    {
                        prevCodepoint = RaylibBackend.GetCodepointPrevious(text + offset, &prevCodepointSize);
                        if (!IsSpace(prevCodepoint & 0xff)) break;

                        offset -= prevCodepointSize;
                    }

                    bool puctuation = IsPunct(prevCodepoint & 0xff);

                    while (offset > 0)
                    {
                        prevCodepoint = RaylibBackend.GetCodepointPrevious(text + offset, &prevCodepointSize);
                        if ((puctuation && !IsPunct(prevCodepoint & 0xff)) || (!puctuation && (IsSpace(prevCodepoint & 0xff) || IsPunct(prevCodepoint & 0xff)))) break;

                        offset -= prevCodepointSize;
                    }

                    textBoxCursorIndex = offset;
                }
                else if ((textBoxCursorIndex > 0) && (GuiInput.KeyPressed(KeyLeft) || (GuiInput.KeyDown(KeyLeft) && autoCursorShouldTrigger)))
                {
                    int prevCodepointSize = 0;
                    RaylibBackend.GetCodepointPrevious(text + textBoxCursorIndex, &prevCodepointSize);

                    textBoxCursorIndex -= prevCodepointSize;
                }
                else if ((textLength > textBoxCursorIndex) && GuiInput.KeyPressed(KeyRight) && (GuiInput.KeyDown(KeyLeftControl) || GuiInput.KeyDown(KeyRightControl)))
                {
                    int offset = textBoxCursorIndex;
                    int nextCodepointSize = 0;
                    int nextCodepoint = RaylibBackend.GetCodepointNext(text + offset, &nextCodepointSize);
                    bool puctuation = IsPunct(nextCodepoint & 0xff);

                    while (offset < textLength)
                    {
                        if ((puctuation && !IsPunct(nextCodepoint & 0xff)) || (!puctuation && (IsSpace(nextCodepoint & 0xff) || IsPunct(nextCodepoint & 0xff)))) break;

                        offset += nextCodepointSize;
                        nextCodepoint = RaylibBackend.GetCodepointNext(text + offset, &nextCodepointSize);
                    }

                    while (offset < textLength)
                    {
                        if (!IsSpace(nextCodepoint & 0xff)) break;

                        offset += nextCodepointSize;
                        nextCodepoint = RaylibBackend.GetCodepointNext(text + offset, &nextCodepointSize);
                    }

                    textBoxCursorIndex = offset;
                }
                else if ((textLength > textBoxCursorIndex) && (GuiInput.KeyPressed(KeyRight) || (GuiInput.KeyDown(KeyRight) && autoCursorShouldTrigger)))
                {
                    int nextCodepointSize = 0;
                    RaylibBackend.GetCodepointNext(text + textBoxCursorIndex, &nextCodepointSize);

                    textBoxCursorIndex += nextCodepointSize;
                }

                // Move cursor position with mouse
                if (RaylibBackend.CheckCollisionPointRec(mousePosition, textBounds))
                {
                    float scaleFactor = GuiGetStyle(0, (int)GuiDefaultProperty.TextSize) / (float)guiFont.BaseSize;
                    float glyphWidth = 0.0f;
                    float widthToMouseX = 0;
                    int mouseCursorIndex = 0;

                    for (int i = textIndexOffset; i < textLength; i += codepointSize)
                    {
                        codepoint = RaylibBackend.GetCodepointNext(&text[i], &codepointSize);
                        int codepointIndex = RaylibBackend.GetGlyphIndex(guiFont, codepoint);

                        if (guiFont.Glyphs[codepointIndex].AdvanceX == 0) glyphWidth = guiFont.Recs[codepointIndex].Width * scaleFactor;
                        else glyphWidth = guiFont.Glyphs[codepointIndex].AdvanceX * scaleFactor;

                        if (mousePosition.X <= textBounds.X + widthToMouseX + (glyphWidth / 2))
                        {
                            mouseCursor.X = textBounds.X + widthToMouseX;
                            mouseCursorIndex = i;
                            break;
                        }

                        widthToMouseX += glyphWidth + GuiGetStyle(0, (int)GuiDefaultProperty.TextSpacing);
                    }

                    int textEndWidth = GuiGetTextWidth(text + textIndexOffset);

                    if (GuiInput.PointerPosition.X >= textBounds.X + textEndWidth - (glyphWidth / 2))
                    {
                        mouseCursor.X = textBounds.X + textEndWidth;
                        mouseCursorIndex = textLength;
                    }

                    if ((mouseCursor.X >= 0) && GuiInput.ButtonPressed)
                    {
                        cursor.X = mouseCursor.X;
                        textBoxCursorIndex = mouseCursorIndex;
                    }
                }
                else
                {
                    mouseCursor.X = -1;
                }

                cursor.X = bounds.X + GuiGetStyle((int)GuiControl.TextBox, (int)GuiControlProperty.TextPadding)
                    + GuiGetTextWidth(text + textIndexOffset) - GuiGetTextWidth(text + textBoxCursorIndex)
                    + GuiGetStyle(0, (int)GuiDefaultProperty.TextSpacing);

                // Finish text editing on ENTER or mouse click outside bounds
                if ((!multiline && GuiInput.KeyPressed(KeyEnter))
                    || (!RaylibBackend.CheckCollisionPointRec(mousePosition, bounds) && GuiInput.ButtonPressed))
                {
                    textBoxCursorIndex = 0;     // GLOBAL: Reset the shared cursor index
                    autoCursorCounter = 0;      // GLOBAL: Reset counter for repeated keystrokes

                    result = (int)GuiResult.Pressed;
                }
            }
            else if (RaylibBackend.CheckCollisionPointRec(mousePosition, bounds))
            {
                state = GuiState.Focused;

                if (GuiInput.ButtonPressed)
                {
                    textBoxCursorIndex = textLength;   // GLOBAL: Place cursor index to the end of current text
                    autoCursorCounter = 0;             // GLOBAL: Reset counter for repeated keystrokes

                    result = (int)GuiResult.Pressed;
                }
            }
        }
        //--------------------------------------------------------------------

        // Draw control
        //--------------------------------------------------------------------
        if (state == GuiState.Pressed)
        {
            GuiDrawRectangle(bounds, GuiGetStyle((int)GuiControl.TextBox, (int)GuiControlProperty.BorderWidth), RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.TextBox, (int)GuiPropertyElement.Border + ((int)state * 3))), RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.TextBox, (int)GuiControlProperty.BaseColorPressed)));
        }
        else if (state == GuiState.Disabled)
        {
            GuiDrawRectangle(bounds, GuiGetStyle((int)GuiControl.TextBox, (int)GuiControlProperty.BorderWidth), RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.TextBox, (int)GuiPropertyElement.Border + ((int)state * 3))), RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.TextBox, (int)GuiControlProperty.BaseColorDisabled)));
        }
        else
        {
            GuiDrawRectangle(bounds, GuiGetStyle((int)GuiControl.TextBox, (int)GuiControlProperty.BorderWidth), RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.TextBox, (int)GuiPropertyElement.Border + ((int)state * 3))), Color.Blank);
        }

        // Draw text considering index offset if required
        GuiDrawText(text + textIndexOffset, textBounds, GuiGetStyle((int)GuiControl.TextBox, (int)GuiControlProperty.TextAlignment), RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.TextBox, (int)GuiPropertyElement.Text + ((int)state * 3))));

        // Draw cursor
        if (editMode && (GuiGetStyle((int)GuiControl.TextBox, (int)GuiTextBoxProperty.TextReadonly) == 0))
        {
            GuiDrawRectangle(cursor, 0, Color.Blank, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.TextBox, (int)GuiControlProperty.BorderColorPressed)));

            if (mouseCursor.X >= 0) GuiDrawRectangle(mouseCursor, 0, Color.Blank, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.TextBox, (int)GuiControlProperty.BorderColorPressed)));
        }
        else if (state == GuiState.Focused)
        {
            GuiTooltip(bounds);
        }
        //--------------------------------------------------------------------

        return result;
    }

    /// <summary>
    /// Text Box control, editing the UTF-8 bytes in place with no allocation.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when edit mode should be toggled by the caller.</returns>
    public static int GuiTextBox(Rectangle bounds, Span<byte> text, bool editMode)
    {
        fixed (byte* pointer = text)
        {
            return GuiTextBox(bounds, (sbyte*)pointer, text.Length, editMode);
        }
    }

    /// <summary>
    /// Text Box control, rebuilding <paramref name="text"/> only in frames where it changed.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when edit mode should be toggled by the caller.</returns>
    /// <remarks>Allocates only when the user edited the text. Use the span overload to avoid it entirely.</remarks>
    public static GuiResult GuiTextBox(Rectangle bounds, ref string? text, int textSize, bool editMode)
    {
        Span<byte> scratch = stackalloc byte[EditableTextBuffer.StackThreshold * 2];
        EditableTextBuffer buffer = new EditableTextBuffer(text, textSize, scratch);

        try
        {
            GuiResult result;

            fixed (byte* pointer = buffer.Bytes)
            {
                result = (GuiResult)GuiTextBox(bounds, (sbyte*)pointer, textSize, editMode);
            }

            buffer.TryWriteBack(ref text);
            return result;
        }
        finally
        {
            buffer.Dispose();
        }
    }

    private static int Length(sbyte* text)
    {
        if (text == null) return 0;

        int length = 0;
        while (text[length] != 0) length++;

        return length;
    }

    // C locale ctype, which is what raygui's isspace()/ispunct() see: bytes above 0x7f are never
    // space or punctuation, unlike the Unicode aware helpers of .NET.
    private static bool IsSpace(int value)
    {
        return (value == ' ') || ((value >= 0x09) && (value <= 0x0d));
    }

    private static bool IsPunct(int value)
    {
        return ((value >= 0x21) && (value <= 0x2f))
            || ((value >= 0x3a) && (value <= 0x40))
            || ((value >= 0x5b) && (value <= 0x60))
            || ((value >= 0x7b) && (value <= 0x7e));
    }
}
