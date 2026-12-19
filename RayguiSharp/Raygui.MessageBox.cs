// Port of raygui.h 5.0: Gui Controls Functions Definition, advanced controls (message box)

using System;
using RayguiSharp.Internal;
using Raylib_cs;

namespace RayguiSharp;

public static unsafe partial class Raygui
{
    private const int RAYGUI_MESSAGEBOX_BUTTON_HEIGHT = 24;

    private const int RAYGUI_MESSAGEBOX_BUTTON_PADDING = 12;

    /// <summary>
    /// Message Box control, displays a message.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when the window's close button or one of the
    /// message buttons was clicked; the button index (0 for close, 1-based otherwise) is written
    /// to <paramref name="btnActive"/>.</returns>
    public static int GuiMessageBox(Rectangle bounds, sbyte* title, sbyte* message, sbyte* btnText, int* btnActive)
    {
        int result = (int)GuiResult.None;

        int buttonCount = 0;
        sbyte** btnTextList = GuiTextSplit(btnText, (sbyte)';', out buttonCount);
        Rectangle buttonBounds = default;
        buttonBounds.X = bounds.X + RAYGUI_MESSAGEBOX_BUTTON_PADDING;
        buttonBounds.Y = bounds.Y + bounds.Height - RAYGUI_MESSAGEBOX_BUTTON_HEIGHT - RAYGUI_MESSAGEBOX_BUTTON_PADDING;
        buttonBounds.Width = (bounds.Width - (RAYGUI_MESSAGEBOX_BUTTON_PADDING * (buttonCount + 1))) / buttonCount;
        buttonBounds.Height = RAYGUI_MESSAGEBOX_BUTTON_HEIGHT;

        Rectangle textBounds = default;
        textBounds.X = bounds.X + RAYGUI_MESSAGEBOX_BUTTON_PADDING;
        textBounds.Y = bounds.Y + RAYGUI_WINDOWBOX_STATUSBAR_HEIGHT + RAYGUI_MESSAGEBOX_BUTTON_PADDING;
        textBounds.Width = bounds.Width - (RAYGUI_MESSAGEBOX_BUTTON_PADDING * 2);
        textBounds.Height = bounds.Height - RAYGUI_WINDOWBOX_STATUSBAR_HEIGHT - (3 * RAYGUI_MESSAGEBOX_BUTTON_PADDING) - RAYGUI_MESSAGEBOX_BUTTON_HEIGHT;

        // Draw control
        //--------------------------------------------------------------------
        if (GuiWindowBox(bounds, title) == (int)GuiResult.Pressed)
        {
            *btnActive = 0;
            result = (int)GuiResult.Pressed;
        }

        int prevTextAlignment = GuiGetStyle((int)GuiControl.Label, (int)GuiControlProperty.TextAlignment);
        GuiSetStyle((int)GuiControl.Label, (int)GuiControlProperty.TextAlignment, (int)GuiTextAlignment.Center);
        GuiLabel(textBounds, message);
        GuiSetStyle((int)GuiControl.Label, (int)GuiControlProperty.TextAlignment, prevTextAlignment);

        prevTextAlignment = GuiGetStyle((int)GuiControl.Button, (int)GuiControlProperty.TextAlignment);
        GuiSetStyle((int)GuiControl.Button, (int)GuiControlProperty.TextAlignment, (int)GuiTextAlignment.Center);

        for (int i = 0; i < buttonCount; i++)
        {
            if (GuiButton(buttonBounds, btnTextList[i]) != 0)
            {
                *btnActive = i + 1;
                result = (int)GuiResult.Pressed;
            }

            buttonBounds.X += buttonBounds.Width + RAYGUI_MESSAGEBOX_BUTTON_PADDING;
        }

        GuiSetStyle((int)GuiControl.Button, (int)GuiControlProperty.TextAlignment, prevTextAlignment);
        //--------------------------------------------------------------------

        return result;
    }

    /// <summary>
    /// Message Box control, displays a message.
    /// </summary>
    /// <returns><see cref="GuiResult.Pressed"/> when the window's close button or one of the
    /// message buttons was clicked; the button index (0 for close, 1-based otherwise) is written
    /// to <paramref name="btnActive"/>.</returns>
    public static GuiResult GuiMessageBox(Rectangle bounds, string? title, string? message, string? btnText, ref int btnActive)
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
            fixed (byte* titlePointer = titleUtf8.Bytes)
            fixed (byte* messagePointer = messageUtf8.Bytes)
            fixed (byte* btnTextPointer = btnTextUtf8.Bytes)
            {
                return (GuiResult)GuiMessageBox(bounds, (sbyte*)titlePointer, (sbyte*)messagePointer, (sbyte*)btnTextPointer, btnActivePointer);
            }
        }
        finally
        {
            titleUtf8.Dispose();
            messageUtf8.Dispose();
            btnTextUtf8.Dispose();
        }
    }
}
