// Port of raygui.h 5.0: Module Internal Functions Definition, text and rectangle drawing

using System;
using System.Numerics;
using System.Runtime.InteropServices;
using RayguiSharp.Internal;
using Raylib_cs;

namespace RayguiSharp;

public static unsafe partial class Raygui
{
    private const int RAYGUI_ICON_TEXT_PADDING = 4;

    private const int RAYGUI_MAX_TEXT_LINES = 128;

    private const int MAX_LINE_BUFFER_SIZE = 256;

    private static readonly nint[] guiTextLines = new nint[RAYGUI_MAX_TEXT_LINES];

    /// <summary>
    /// Gets the text width considering the gui style and the icon size.
    /// </summary>
    /// <returns>For multi-line text, the width of the widest line.</returns>
    public static int GuiGetTextWidth(sbyte* text)
    {
        if (text == null) return 0;

        int maxWidth = 0;
        sbyte* linePtr = text;

        while ((linePtr[0] != '\0') && ((linePtr - text) < MAX_LINE_BUFFER_SIZE))
        {
            int lineWidth = GetLineWidth(linePtr);
            if (lineWidth > maxWidth) maxWidth = lineWidth;

            // Skip to the next '\n' (or end of string/buffer)
            while ((linePtr[0] != '\0') && (linePtr[0] != '\n') && ((linePtr - text) < MAX_LINE_BUFFER_SIZE))
            {
                linePtr++;
            }

            // Advance past the '\n' delimiter to the start of the next line
            if (linePtr[0] == '\n') linePtr++;
        }

        return maxWidth;
    }

    /// <summary>
    /// Gets the text width considering the gui style and the icon size.
    /// </summary>
    /// <returns>For multi-line text, the width of the widest line.</returns>
    public static int GuiGetTextWidth(string? text)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (byte* pointer = utf8.Bytes)
            {
                return GuiGetTextWidth((sbyte*)pointer);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }

    // Get text line width (stops at '\n' or '\0'). Considers the icon marker '#NNN#'.
    private static int GetLineWidth(sbyte* text)
    {
        Vector2 textSize = default;
        int textIconOffset = 0;

        if ((text != null) && (text[0] != '\0'))
        {
            // Icon marker: '#' + 1..3 digits + '#' (matches GetTextIcon())
            if (text[0] == '#')
            {
                int pos = 1;
                while ((pos < 4) && (text[pos] >= '0') && (text[pos] <= '9')) pos++;
                if (text[pos] == '#') textIconOffset = pos + 1;
            }

            text += textIconOffset;

            // Make sure guiFont is set, GuiGetStyle() initializes it lazynessly
            float fontSize = GuiGetStyle(0, (int)GuiDefaultProperty.TextSize);

            // Custom MeasureText() implementation -- single line only
            if (guiFont.Texture.Id > 0)
            {
                // Get size in bytes of the line, considering end of line and line break
                int size = 0;
                for (int i = 0; i < MAX_LINE_BUFFER_SIZE; i++)
                {
                    if ((text[i] != '\0') && (text[i] != '\n')) size++;
                    else break;
                }

                float scaleFactor = fontSize / guiFont.BaseSize;
                textSize.Y = guiFont.BaseSize * scaleFactor;
                float glyphWidth;

                for (int i = 0, codepointSize = 0; i < size; i += codepointSize)
                {
                    int codepoint = RaylibBackend.GetCodepointNext(&text[i], &codepointSize);
                    int codepointIndex = RaylibBackend.GetGlyphIndex(guiFont, codepoint);

                    if (guiFont.Glyphs[codepointIndex].AdvanceX == 0) glyphWidth = guiFont.Recs[codepointIndex].Width * scaleFactor;
                    else glyphWidth = guiFont.Glyphs[codepointIndex].AdvanceX * scaleFactor;

                    textSize.X += glyphWidth + GuiGetStyle(0, (int)GuiDefaultProperty.TextSpacing);
                }
            }

            if (textIconOffset > 0) textSize.X += RAYGUI_ICON_SIZE + RAYGUI_ICON_TEXT_PADDING;
        }

        return (int)textSize.X;
    }

    // Get text bounds considering control bounds
    private static Rectangle GetTextBounds(int control, Rectangle bounds)
    {
        Rectangle textBounds = bounds;

        textBounds.X = bounds.X + GuiGetStyle(control, (int)GuiControlProperty.BorderWidth);
        textBounds.Y = bounds.Y + GuiGetStyle(control, (int)GuiControlProperty.BorderWidth) + GuiGetStyle(control, (int)GuiControlProperty.TextPadding);
        textBounds.Width = bounds.Width - (2 * GuiGetStyle(control, (int)GuiControlProperty.BorderWidth)) - (2 * GuiGetStyle(control, (int)GuiControlProperty.TextPadding));
        textBounds.Height = bounds.Height - (2 * GuiGetStyle(control, (int)GuiControlProperty.BorderWidth)) - (2 * GuiGetStyle(control, (int)GuiControlProperty.TextPadding));

        // WARNING: TEXT_ALIGNMENT is already considered in GuiDrawText()
        if (GuiGetStyle(control, (int)GuiControlProperty.TextAlignment) == (int)GuiTextAlignment.Right)
        {
            textBounds.X -= GuiGetStyle(control, (int)GuiControlProperty.TextPadding);
        }
        else
        {
            textBounds.X += GuiGetStyle(control, (int)GuiControlProperty.TextPadding);
        }

        return textBounds;
    }

    // Get text icon if provided and move text cursor
    private static sbyte* GetTextIcon(sbyte* text, int* iconId)
    {
        *iconId = -1;

        if (text[0] == '#') // Maybe an icon, if it starts with # but an ending # must be found
        {
            sbyte* iconValue = stackalloc sbyte[4];
            iconValue[0] = 0;
            iconValue[1] = 0;
            iconValue[2] = 0;
            iconValue[3] = 0;

            int pos = 1;
            while ((pos < 4) && (text[pos] >= '0') && (text[pos] <= '9'))
            {
                iconValue[pos - 1] = text[pos];
                pos++;
            }

            if (text[pos] == '#')
            {
                int rawIconId = RaylibBackend.TextToInteger(iconValue);
                if (rawIconId < RAYGUI_ICON_MAX_ICONS)
                {
                    *iconId = rawIconId;

                    // WARNING: If only icon provided, it could point to EOL character: '\0'
                    if (*iconId >= 0) text += pos + 1;
                }
            }
        }

        return text;
    }

    // Get text divided into lines (by line-breaks '\n').
    // C: returns the shared line pointer array instead of a char**, so no pointer escapes.
    private static nint[] GetTextLines(sbyte* text, out int count)
    {
        for (int i = 0; i < RAYGUI_MAX_TEXT_LINES; i++) guiTextLines[i] = 0;

        int textLength = 0;
        while (text[textLength] != '\0') textLength++;

        guiTextLines[0] = (nint)text;
        count = 1;

        for (int i = 0; (i < textLength) && (count < RAYGUI_MAX_TEXT_LINES); i++)
        {
            if ((text[i] == '\n') && ((i + 1) < textLength))
            {
                guiTextLines[count] = (nint)(text + i + 1);
                count++;
            }
        }

        return guiTextLines;
    }

    // Get text width to next space for provided string
    private static float GetNextSpaceWidth(sbyte* text, int* nextSpaceIndex)
    {
        float width = 0;
        int codepointByteCount = 0;
        float scaleFactor = GuiGetStyle(0, (int)GuiDefaultProperty.TextSize) / (float)guiFont.BaseSize;

        for (int i = 0; text[i] != '\0'; i++)
        {
            if (text[i] != ' ')
            {
                int codepoint = RaylibBackend.GetCodepoint(&text[i], &codepointByteCount);
                int index = RaylibBackend.GetGlyphIndex(guiFont, codepoint);
                float glyphWidth = (guiFont.Glyphs[index].AdvanceX == 0) ? guiFont.Recs[index].Width * scaleFactor : guiFont.Glyphs[index].AdvanceX * scaleFactor;
                width += glyphWidth + GuiGetStyle(0, (int)GuiDefaultProperty.TextSpacing);
            }
            else
            {
                *nextSpaceIndex = i;
                break;
            }
        }

        return width;
    }

    // Gui draw rectangle using default raygui plain style with borders
    private static void GuiDrawRectangle(Rectangle rec, int borderWidth, Color borderColor, Color color)
    {
        if (color.A > 0)
        {
            // Draw rectangle filled with color
            RaylibBackend.DrawRectangle((int)rec.X, (int)rec.Y, (int)rec.Width, (int)rec.Height, GuiFade(color, guiAlpha));
        }

        if (borderWidth > 0)
        {
            // Draw rectangle border lines with color
            RaylibBackend.DrawRectangle((int)rec.X, (int)rec.Y, (int)rec.Width, borderWidth, GuiFade(borderColor, guiAlpha));
            RaylibBackend.DrawRectangle((int)rec.X, (int)rec.Y + borderWidth, borderWidth, (int)rec.Height - (2 * borderWidth), GuiFade(borderColor, guiAlpha));
            RaylibBackend.DrawRectangle((int)rec.X + (int)rec.Width - borderWidth, (int)rec.Y + borderWidth, borderWidth, (int)rec.Height - (2 * borderWidth), GuiFade(borderColor, guiAlpha));
            RaylibBackend.DrawRectangle((int)rec.X, (int)rec.Y + (int)rec.Height - borderWidth, (int)rec.Width, borderWidth, GuiFade(borderColor, guiAlpha));
        }
    }

    // Fade color by an alpha factor
    private static Color GuiFade(Color color, float alpha)
    {
        if (alpha < 0.0f) alpha = 0.0f;
        else if (alpha > 1.0f) alpha = 1.0f;

        return new Color { R = color.R, G = color.G, B = color.B, A = (byte)(color.A * alpha) };
    }

    // Gui draw text using default font. Internal, not private: a property list component calls
    // it directly for its own state-colored, arbitrarily-aligned labels, the same access its own
    // C original has for free by being compiled into the same translation unit as this file.
    internal static void GuiDrawText(sbyte* text, Rectangle textBounds, int alignment, Color tint)
    {
        if ((text == null) || (text[0] == '\0')) return;    // Security check

        // PROCEDURE:
        //   - Text is processed line per line
        //   - For every line, horizontal alignment is defined
        //   - For all text, vertical alignment is defined (multiline text only)
        //   - For every line, wordwrap mode is checked

        nint[] lines = GetTextLines(text, out int lineCount);

        int alignmentVertical = GuiGetStyle(0, (int)GuiDefaultProperty.TextAlignmentVertical);
        int wrapMode = GuiGetStyle(0, (int)GuiDefaultProperty.TextWrapMode);

        float totalHeight = (lineCount * GuiGetStyle(0, (int)GuiDefaultProperty.TextSize)) + ((lineCount - 1) * GuiGetStyle(0, (int)GuiDefaultProperty.TextLineSpacing));
        float posOffsetY = 0.0f;
        int textValignPixelOffset = (int)textBounds.Height % 2;

        for (int i = 0; i < lineCount; i++)
        {
            int iconId = 0;
            sbyte* line = GetTextIcon((sbyte*)lines[i], &iconId);   // Check text for icon and move cursor
            lines[i] = (nint)line;

            Vector2 textBoundsPosition = new Vector2(textBounds.X, textBounds.Y);
            float textBoundsWidthOffset = 0.0f;
            int textSizeX = GetLineWidth(line);

            // If text requires an icon, add size to measure
            if (iconId >= 0)
            {
                textSizeX += (int)(RAYGUI_ICON_SIZE * guiIconScale);

                // WARNING: If only icon provided, text could be pointing to EOF character: '\0'
                if ((line != null) && (line[0] != '\0')) textSizeX += RAYGUI_ICON_TEXT_PADDING;
            }

            switch (alignment)
            {
                case (int)GuiTextAlignment.Left: textBoundsPosition.X = textBounds.X; break;
                case (int)GuiTextAlignment.Center: textBoundsPosition.X = textBounds.X + (textBounds.Width / 2) - (textSizeX / 2); break;
                case (int)GuiTextAlignment.Right: textBoundsPosition.X = textBounds.X + textBounds.Width - textSizeX; break;
                default: break;
            }

            if ((textSizeX > textBounds.Width) && (line != null) && (line[0] != '\0')) textBoundsPosition.X = textBounds.X;

            switch (alignmentVertical)
            {
                case (int)GuiTextAlignmentVertical.Top: textBoundsPosition.Y = textBounds.Y + posOffsetY; break;
                case (int)GuiTextAlignmentVertical.Middle: textBoundsPosition.Y = textBounds.Y + posOffsetY + (textBounds.Height / 2) - (totalHeight / 2) + textValignPixelOffset; break;
                case (int)GuiTextAlignmentVertical.Bottom: textBoundsPosition.Y = textBounds.Y + posOffsetY + textBounds.Height - totalHeight + textValignPixelOffset; break;
                default: break;
            }

            // NOTE: Make sure getting pixel-perfect coordinates,
            // In case of decimals, it could result in text positioning artifacts
            textBoundsPosition.X = (int)textBoundsPosition.X;
            textBoundsPosition.Y = (int)textBoundsPosition.Y;

            if (iconId >= 0)
            {
                // NOTE: Considering icon height, probably different than text size
                GuiDrawIcon(iconId, (int)textBoundsPosition.X, (int)(textBounds.Y + (textBounds.Height / 2) - (RAYGUI_ICON_SIZE * guiIconScale / 2) + textValignPixelOffset), (int)guiIconScale, tint);
                textBoundsPosition.X += (RAYGUI_ICON_SIZE * guiIconScale) + RAYGUI_ICON_TEXT_PADDING;
                textBoundsWidthOffset = (RAYGUI_ICON_SIZE * guiIconScale) + RAYGUI_ICON_TEXT_PADDING;
            }

            // Get size in bytes of text, considering end of line and line break
            int lineSize = 0;
            for (int c = 0; (line[c] != '\0') && (line[c] != '\n') && (line[c] != '\r'); c++) lineSize++;
            float scaleFactor = GuiGetStyle(0, (int)GuiDefaultProperty.TextSize) / (float)guiFont.BaseSize;

            int lastSpaceIndex = 0;
            bool tempWrapCharMode = false;

            int textOffsetY = 0;
            float textOffsetX = 0.0f;
            float glyphWidth;

            int ellipsisWidth = GuiGetEllipsisWidth();
            bool textOverflow = false;

            for (int c = 0, codepointSize = 0; c < lineSize; c += codepointSize)
            {
                int codepoint = RaylibBackend.GetCodepointNext(&line[c], &codepointSize);
                int index = RaylibBackend.GetGlyphIndex(guiFont, codepoint);

                // NOTE: Normally, exiting the decoding sequence as soon as a bad byte is found (and return 0x3f)
                // but all of the bad bytes need to be drawn using the '?' symbol, moving one byte
                if (codepoint == 0x3f) codepointSize = 1;

                if (guiFont.Glyphs[index].AdvanceX == 0) glyphWidth = guiFont.Recs[index].Width * scaleFactor;
                else glyphWidth = guiFont.Glyphs[index].AdvanceX * scaleFactor;

                if (wrapMode == (int)GuiTextWrapMode.Char)
                {
                    // Jump to next line if current character reach end of the box limits
                    if ((textOffsetX + glyphWidth) > textBounds.Width - textBoundsWidthOffset)
                    {
                        textOffsetX = 0.0f;
                        textOffsetY += GuiGetStyle(0, (int)GuiDefaultProperty.TextSize) + GuiGetStyle(0, (int)GuiDefaultProperty.TextLineSpacing);

                        if (tempWrapCharMode) // Wrap at char level when too long words
                        {
                            wrapMode = (int)GuiTextWrapMode.Word;
                            tempWrapCharMode = false;
                        }
                    }
                }
                else if (wrapMode == (int)GuiTextWrapMode.Word)
                {
                    if (codepoint == 32) lastSpaceIndex = c;

                    int nextSpaceIndex = 0;
                    float nextSpaceWidth = GetNextSpaceWidth(line + c, &nextSpaceIndex);

                    int nextSpaceIndex2 = 0;
                    float nextWordSize = GetNextSpaceWidth(line + lastSpaceIndex + 1, &nextSpaceIndex2);

                    if (nextWordSize > textBounds.Width - textBoundsWidthOffset)
                    {
                        // Considering the case the next word is longer than bounds
                        tempWrapCharMode = true;
                        wrapMode = (int)GuiTextWrapMode.Char;
                    }
                    else if ((textOffsetX + nextSpaceWidth) > textBounds.Width - textBoundsWidthOffset)
                    {
                        textOffsetX = 0.0f;
                        textOffsetY += GuiGetStyle(0, (int)GuiDefaultProperty.TextSize) + GuiGetStyle(0, (int)GuiDefaultProperty.TextLineSpacing);
                    }
                }

                if (codepoint == '\n') break;

                // WARNING: There are multiple types of spaces in Unicode
                if ((codepoint != ' ') && (codepoint != '\t'))
                {
                    if (wrapMode == (int)GuiTextWrapMode.None)
                    {
                        // Draw only required text glyphs fitting the textBounds.width
                        if (textSizeX > textBounds.Width)
                        {
                            if (textOffsetX <= textBounds.Width - glyphWidth - textBoundsWidthOffset - ellipsisWidth)
                            {
                                RaylibBackend.DrawTextCodepoint(guiFont, codepoint, new Vector2(textBoundsPosition.X + textOffsetX, textBoundsPosition.Y + textOffsetY), GuiGetStyle(0, (int)GuiDefaultProperty.TextSize), GuiFade(tint, guiAlpha));
                            }
                            else if (!textOverflow)
                            {
                                textOverflow = true;

                                for (int j = 0; j < ellipsisWidth; j += ellipsisWidth / 3)
                                {
                                    RaylibBackend.DrawTextCodepoint(guiFont, '.', new Vector2(textBoundsPosition.X + textOffsetX + j, textBoundsPosition.Y + textOffsetY), GuiGetStyle(0, (int)GuiDefaultProperty.TextSize), GuiFade(tint, guiAlpha));
                                }
                            }
                        }
                        else
                        {
                            RaylibBackend.DrawTextCodepoint(guiFont, codepoint, new Vector2(textBoundsPosition.X + textOffsetX, textBoundsPosition.Y + textOffsetY), GuiGetStyle(0, (int)GuiDefaultProperty.TextSize), GuiFade(tint, guiAlpha));
                        }
                    }
                    else if ((wrapMode == (int)GuiTextWrapMode.Char) || (wrapMode == (int)GuiTextWrapMode.Word))
                    {
                        // Draw only glyphs inside the bounds
                        if (textBoundsPosition.Y + textOffsetY <= textBounds.Y + textBounds.Height - GuiGetStyle(0, (int)GuiDefaultProperty.TextSize))
                        {
                            RaylibBackend.DrawTextCodepoint(guiFont, codepoint, new Vector2(textBoundsPosition.X + textOffsetX, textBoundsPosition.Y + textOffsetY), GuiGetStyle(0, (int)GuiDefaultProperty.TextSize), GuiFade(tint, guiAlpha));
                        }
                    }
                }

                if (guiFont.Glyphs[index].AdvanceX == 0) textOffsetX += (guiFont.Recs[index].Width * scaleFactor) + GuiGetStyle(0, (int)GuiDefaultProperty.TextSpacing);
                else textOffsetX += (guiFont.Glyphs[index].AdvanceX * scaleFactor) + GuiGetStyle(0, (int)GuiDefaultProperty.TextSpacing);
            }

            if (wrapMode == (int)GuiTextWrapMode.None) posOffsetY += GuiGetStyle(0, (int)GuiDefaultProperty.TextSize) + GuiGetStyle(0, (int)GuiDefaultProperty.TextLineSpacing);
            else if ((wrapMode == (int)GuiTextWrapMode.Char) || (wrapMode == (int)GuiTextWrapMode.Word)) posOffsetY += textOffsetY + GuiGetStyle(0, (int)GuiDefaultProperty.TextSize);
        }
    }

    private static int GuiGetEllipsisWidth()
    {
        ReadOnlySpan<byte> ellipsis = "..."u8;

        fixed (byte* pointer = ellipsis)
        {
            return GuiGetTextWidth((sbyte*)pointer);
        }
    }

    // Split controls text into multiple strings.
    // C: no memory is dynamically allocated, all used memory is static, so the buffers below are
    // allocated once and reused exactly like raygui's static arrays.
    private static sbyte** GuiTextSplit(sbyte* text, sbyte delimiter, out int count)
    {
        if (guiTextSplitPointers == null)
        {
            guiTextSplitPointers = (sbyte**)NativeMemory.AllocZeroed(RAYGUI_TEXTSPLIT_MAX_ITEMS, (nuint)sizeof(nint));
            guiTextSplitBuffer = (sbyte*)NativeMemory.AllocZeroed(RAYGUI_TEXTSPLIT_MAX_TEXT_SIZE);
        }

        for (int i = 0; i < RAYGUI_TEXTSPLIT_MAX_TEXT_SIZE; i++) guiTextSplitBuffer[i] = 0;

        guiTextSplitPointers[0] = guiTextSplitBuffer;
        int itemCounter = 1;

        // Count how many substrings text contains and point to every one of them
        for (int i = 0; i < RAYGUI_TEXTSPLIT_MAX_TEXT_SIZE; i++)
        {
            guiTextSplitBuffer[i] = text[i];

            if (guiTextSplitBuffer[i] == '\0')
            {
                break;
            }
            else if ((guiTextSplitBuffer[i] == delimiter) || (guiTextSplitBuffer[i] == '\n'))
            {
                guiTextSplitPointers[itemCounter] = guiTextSplitBuffer + i + 1;
                guiTextSplitBuffer[i] = 0; // Set terminator for current item

                itemCounter++;
                if (itemCounter >= RAYGUI_TEXTSPLIT_MAX_ITEMS) break;
            }
        }

        count = itemCounter;
        return guiTextSplitPointers;
    }

    private const int RAYGUI_TEXTSPLIT_MAX_ITEMS = 128;

    private const int RAYGUI_TEXTSPLIT_MAX_TEXT_SIZE = 1024;

    private static sbyte** guiTextSplitPointers;

    private static sbyte* guiTextSplitBuffer;
}
