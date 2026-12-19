// Port of raygui.h 5.0: Gui Controls Functions Definition, advanced controls (text input box)

using System;
using RayguiSharp.Internal;
using Raylib_cs;

namespace RayguiSharp;

public static unsafe partial class Raygui
{
    private const int RAYGUI_TEXTINPUTBOX_BUTTON_HEIGHT = 24;

    private const int RAYGUI_TEXTINPUTBOX_BUTTON_PADDING = 12;

    private const int RAYGUI_TEXTINPUTBOX_HEIGHT = 26;

    // raygui.h:4437: a function-static, shared by every call ("no more than one
    // GuiTextInputBox() should be open at the same time", per raygui's own comment).
    private static bool textInputBoxEditMode = false;

    /// <summary>
    /// Text Input Box control.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when the window's close button or one of the
    /// message buttons was clicked; the button index (0 for close, 1-based otherwise) is written
    /// to <paramref name="btnActive"/>.</returns>
    public static int GuiTextInputBox(Rectangle bounds, sbyte* title, sbyte* message, sbyte* text, int textSize, sbyte* btnText, int* btnActive, bool* secretViewActive)
    {
        int result = (int)GuiResult.None;

        int buttonCount = 0;
        sbyte** btnTextList = GuiTextSplit(btnText, (sbyte)';', out buttonCount);
        Rectangle buttonBounds = default;
        buttonBounds.X = bounds.X + RAYGUI_TEXTINPUTBOX_BUTTON_PADDING;
        buttonBounds.Y = bounds.Y + bounds.Height - RAYGUI_TEXTINPUTBOX_BUTTON_HEIGHT - RAYGUI_TEXTINPUTBOX_BUTTON_PADDING;
        buttonBounds.Width = (bounds.Width - (RAYGUI_TEXTINPUTBOX_BUTTON_PADDING * (buttonCount + 1))) / buttonCount;
        buttonBounds.Height = RAYGUI_TEXTINPUTBOX_BUTTON_HEIGHT;

        int messageInputHeight = (int)bounds.Height - RAYGUI_WINDOWBOX_STATUSBAR_HEIGHT - GuiGetStyle((int)GuiControl.StatusBar, (int)GuiControlProperty.BorderWidth) - RAYGUI_TEXTINPUTBOX_BUTTON_HEIGHT - (2 * RAYGUI_TEXTINPUTBOX_BUTTON_PADDING);

        Rectangle textBounds = default;
        if (message != null)
        {
            int messageTextSize = GuiGetTextWidth(message) + 2;

            textBounds.X = bounds.X + (bounds.Width / 2) - (messageTextSize / 2);
            textBounds.Y = bounds.Y + RAYGUI_WINDOWBOX_STATUSBAR_HEIGHT + (messageInputHeight / 4) - (GuiGetStyle(0, (int)GuiDefaultProperty.TextSize) / 2f);
            textBounds.Width = messageTextSize;
            textBounds.Height = GuiGetStyle(0, (int)GuiDefaultProperty.TextSize);
        }

        Rectangle textBoxBounds = default;
        textBoxBounds.X = bounds.X + RAYGUI_TEXTINPUTBOX_BUTTON_PADDING;
        textBoxBounds.Y = bounds.Y + RAYGUI_WINDOWBOX_STATUSBAR_HEIGHT - (RAYGUI_TEXTINPUTBOX_HEIGHT / 2);
        if (message == null)
        {
            textBoxBounds.Y = bounds.Y + 24 + RAYGUI_TEXTINPUTBOX_BUTTON_PADDING;
        }
        else
        {
            textBoxBounds.Y += (messageInputHeight / 2) + (messageInputHeight / 4);
        }

        textBoxBounds.Width = bounds.Width - (RAYGUI_TEXTINPUTBOX_BUTTON_PADDING * 2);
        textBoxBounds.Height = RAYGUI_TEXTINPUTBOX_HEIGHT;

        // Draw control
        //--------------------------------------------------------------------
        if (GuiWindowBox(bounds, title) == (int)GuiResult.Pressed)
        {
            *btnActive = 0;
            result = (int)GuiResult.Pressed;
        }

        // Draw message if available
        if (message != null)
        {
            int prevTextAlignment = GuiGetStyle((int)GuiControl.Label, (int)GuiControlProperty.TextAlignment);
            GuiSetStyle((int)GuiControl.Label, (int)GuiControlProperty.TextAlignment, (int)GuiTextAlignment.Center);
            GuiLabel(textBounds, message);
            GuiSetStyle((int)GuiControl.Label, (int)GuiControlProperty.TextAlignment, prevTextAlignment);
        }

        int prevTextBoxAlignment = GuiGetStyle((int)GuiControl.TextBox, (int)GuiControlProperty.TextAlignment);
        GuiSetStyle((int)GuiControl.TextBox, (int)GuiControlProperty.TextAlignment, (int)GuiTextAlignment.Left);

        if (secretViewActive != null)
        {
            sbyte* stars = stackalloc sbyte[17];
            for (int i = 0; i < 16; i++) stars[i] = (sbyte)'*';
            stars[16] = 0;

            if (GuiTextBox(
                new Rectangle { X = textBoxBounds.X, Y = textBoxBounds.Y, Width = textBoxBounds.Width - 4 - RAYGUI_TEXTINPUTBOX_HEIGHT, Height = textBoxBounds.Height },
                (*secretViewActive || textInputBoxEditMode) ? text : stars,
                textSize,
                textInputBoxEditMode) == (int)GuiResult.Pressed)
            {
                textInputBoxEditMode = !textInputBoxEditMode;
            }

            GuiToggle(
                new Rectangle { X = textBoxBounds.X + textBoxBounds.Width - RAYGUI_TEXTINPUTBOX_HEIGHT, Y = textBoxBounds.Y, Width = RAYGUI_TEXTINPUTBOX_HEIGHT, Height = RAYGUI_TEXTINPUTBOX_HEIGHT },
                *secretViewActive ? GuiIconText((int)GuiIconName.IconEyeOn, null) : GuiIconText((int)GuiIconName.IconEyeOff, null),
                secretViewActive);
        }
        else
        {
            if (GuiTextBox(textBoxBounds, text, textSize, textInputBoxEditMode) == (int)GuiResult.Pressed)
            {
                textInputBoxEditMode = !textInputBoxEditMode;
            }
        }

        GuiSetStyle((int)GuiControl.TextBox, (int)GuiControlProperty.TextAlignment, prevTextBoxAlignment);

        int prevBtnTextAlignment = GuiGetStyle((int)GuiControl.Button, (int)GuiControlProperty.TextAlignment);
        GuiSetStyle((int)GuiControl.Button, (int)GuiControlProperty.TextAlignment, (int)GuiTextAlignment.Center);

        for (int i = 0; i < buttonCount; i++)
        {
            if (GuiButton(buttonBounds, btnTextList[i]) != 0)
            {
                *btnActive = i + 1;
                result = (int)GuiResult.Pressed;
            }

            // raygui.h:4521 increments by RAYGUI_MESSAGEBOX_BUTTON_PADDING, not this control's
            // own RAYGUI_TEXTINPUTBOX_BUTTON_PADDING; both default to 12, so this only matters
            // if either constant is ever redefined. Kept as-is, matching the pinned header exactly.
            buttonBounds.X += buttonBounds.Width + RAYGUI_MESSAGEBOX_BUTTON_PADDING;
        }

        if (result == (int)GuiResult.Pressed) textInputBoxEditMode = false;

        GuiSetStyle((int)GuiControl.Button, (int)GuiControlProperty.TextAlignment, prevBtnTextAlignment);
        //--------------------------------------------------------------------

        return result;
    }

    /// <summary>
    /// Text Input Box control, editing the UTF-8 bytes in place with no allocation.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when the window's close button or one of the
    /// message buttons was clicked; the button index (0 for close, 1-based otherwise) is written
    /// to <paramref name="btnActive"/>.</returns>
    public static int GuiTextInputBox(Rectangle bounds, string? title, string? message, Span<byte> text, string? btnText, ref int btnActive, ref bool secretViewActive)
    {
        Span<byte> titleScratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text titleUtf8 = new Utf8Text(title, titleScratch);

        Span<byte> messageScratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text messageUtf8 = new Utf8Text(message, messageScratch);

        Span<byte> btnTextScratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text btnTextUtf8 = new Utf8Text(btnText, btnTextScratch);

        try
        {
            fixed (int* btnActivePointer = &btnActive)
            fixed (bool* secretViewActivePointer = &secretViewActive)
            fixed (byte* titlePointer = titleUtf8.Bytes)
            fixed (byte* messagePointer = messageUtf8.Bytes)
            fixed (byte* btnTextPointer = btnTextUtf8.Bytes)
            fixed (byte* textPointer = text)
            {
                return GuiTextInputBox(bounds, (sbyte*)titlePointer, (sbyte*)messagePointer, (sbyte*)textPointer, text.Length, (sbyte*)btnTextPointer, btnActivePointer, secretViewActivePointer);
            }
        }
        finally
        {
            titleUtf8.Dispose();
            messageUtf8.Dispose();
            btnTextUtf8.Dispose();
        }
    }

    /// <summary>
    /// Text Input Box control, rebuilding <paramref name="text"/> only in frames where it
    /// changed.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when the window's close button or one of the
    /// message buttons was clicked; the button index (0 for close, 1-based otherwise) is written
    /// to <paramref name="btnActive"/>.</returns>
    /// <remarks>Allocates only when the user edited the text. Use the span overload to avoid it entirely.</remarks>
    public static GuiResult GuiTextInputBox(Rectangle bounds, string? title, string? message, ref string? text, int textSize, string? btnText, ref int btnActive, ref bool secretViewActive)
    {
        Span<byte> textScratch = stackalloc byte[EditableTextBuffer.StackThreshold * 2];
        EditableTextBuffer buffer = new EditableTextBuffer(text, textSize, textScratch);

        Span<byte> titleScratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text titleUtf8 = new Utf8Text(title, titleScratch);

        Span<byte> messageScratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text messageUtf8 = new Utf8Text(message, messageScratch);

        Span<byte> btnTextScratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text btnTextUtf8 = new Utf8Text(btnText, btnTextScratch);

        try
        {
            GuiResult result;

            fixed (int* btnActivePointer = &btnActive)
            fixed (bool* secretViewActivePointer = &secretViewActive)
            fixed (byte* titlePointer = titleUtf8.Bytes)
            fixed (byte* messagePointer = messageUtf8.Bytes)
            fixed (byte* btnTextPointer = btnTextUtf8.Bytes)
            fixed (byte* textPointer = buffer.Bytes)
            {
                result = (GuiResult)GuiTextInputBox(bounds, (sbyte*)titlePointer, (sbyte*)messagePointer, (sbyte*)textPointer, textSize, (sbyte*)btnTextPointer, btnActivePointer, secretViewActivePointer);
            }

            buffer.TryWriteBack(ref text);
            return result;
        }
        finally
        {
            buffer.Dispose();
            titleUtf8.Dispose();
            messageUtf8.Dispose();
            btnTextUtf8.Dispose();
        }
    }
}
