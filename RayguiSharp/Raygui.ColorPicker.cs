// Port of raygui.h 5.0: Gui Controls Functions Definition, color controls

using System;
using System.Numerics;
using RayguiSharp.Internal;
using Raylib_cs;

namespace RayguiSharp;

public static unsafe partial class Raygui
{
    private const int RAYGUI_COLORBARALPHA_CHECKED_SIZE = 10;

    /// <summary>
    /// Color Panel control.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the color was changed by the user.</returns>
    public static int GuiColorPanel(Rectangle bounds, sbyte* text, Color* color)
    {
        int result = (int)GuiResult.None;

        Vector3 vcolor = new Vector3((float)color->R / 255.0f, (float)color->G / 255.0f, (float)color->B / 255.0f);
        Vector3 hsv = ConvertRGBtoHSV(vcolor);
        Vector3 prevHsv = hsv; // NOTE: Workaround to see if GuiColorPanelHSV() modifies the hsv

        result = GuiColorPanelHSV(bounds, text, &hsv);

        // Check if the hsv was changed, only then change the color
        // This is required, because the Color->HSV->Color conversion has precision errors
        // Thus the assignment from HSV to Color should only be made, if the HSV has a new user-entered value
        // Otherwise GuiColorPanel would often modify it's color without user input
        if ((hsv.X != prevHsv.X) || (hsv.Y != prevHsv.Y) || (hsv.Z != prevHsv.Z))
        {
            Vector3 rgb = ConvertHSVtoRGB(hsv);
            *color = new Color { R = (byte)(255.0f * rgb.X), G = (byte)(255.0f * rgb.Y), B = (byte)(255.0f * rgb.Z), A = color->A };
        }

        return result;
    }

    /// <summary>
    /// Color Panel control.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the color was changed by the user.</returns>
    public static GuiResult GuiColorPanel(Rectangle bounds, string? text, ref Color color)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (Color* colorPointer = &color)
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiColorPanel(bounds, (sbyte*)pointer, colorPointer);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }

    /// <summary>
    /// Color Bar Alpha control.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the alpha value was changed by the user.</returns>
    public static int GuiColorBarAlpha(Rectangle bounds, sbyte* text, float* alpha)
    {
        int result = (int)GuiResult.None;
        GuiState state = guiState;

        float prevAlpha = *alpha;
        Rectangle selector = new Rectangle
        {
            X = bounds.X + (*alpha * bounds.Width) - (GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiColorPickerProperty.HuebarSelectorHeight) / 2),
            Y = bounds.Y - GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiColorPickerProperty.HuebarSelectorOverflow),
            Width = GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiColorPickerProperty.HuebarSelectorHeight),
            Height = bounds.Height + (GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiColorPickerProperty.HuebarSelectorOverflow) * 2)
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

                        *alpha = (mousePoint.X - bounds.X) / bounds.Width;
                        if (*alpha <= 0.0f) *alpha = 0.0f;
                        if (*alpha >= 1.0f) *alpha = 1.0f;
                    }
                }
                else
                {
                    guiControlExclusiveMode = false;
                    guiControlExclusiveRec = new Rectangle { X = 0, Y = 0, Width = 0, Height = 0 };
                }
            }
            else if (RaylibBackend.CheckCollisionPointRec(mousePoint, bounds) || RaylibBackend.CheckCollisionPointRec(mousePoint, selector))
            {
                if (GuiInput.ButtonDown)
                {
                    state = GuiState.Pressed;
                    guiControlExclusiveMode = true;
                    guiControlExclusiveRec = bounds; // Store bounds as an identifier when dragging starts

                    *alpha = (mousePoint.X - bounds.X) / bounds.Width;
                    if (*alpha <= 0.0f) *alpha = 0.0f;
                    if (*alpha >= 1.0f) *alpha = 1.0f;
                }
                else
                {
                    state = GuiState.Focused;
                }
            }
        }

        if (prevAlpha != *alpha) result = (int)GuiResult.Changed;
        //--------------------------------------------------------------------

        // Draw control
        //--------------------------------------------------------------------
        // Draw alpha bar: checked background
        if (state != GuiState.Disabled)
        {
            int checksX = (int)bounds.Width / RAYGUI_COLORBARALPHA_CHECKED_SIZE;
            int checksY = (int)bounds.Height / RAYGUI_COLORBARALPHA_CHECKED_SIZE;

            for (int x = 0; x < checksX; x++)
            {
                for (int y = 0; y < checksY; y++)
                {
                    Rectangle check = new Rectangle
                    {
                        X = bounds.X + (x * RAYGUI_COLORBARALPHA_CHECKED_SIZE),
                        Y = bounds.Y + (y * RAYGUI_COLORBARALPHA_CHECKED_SIZE),
                        Width = RAYGUI_COLORBARALPHA_CHECKED_SIZE,
                        Height = RAYGUI_COLORBARALPHA_CHECKED_SIZE
                    };

                    GuiDrawRectangle(
                        check,
                        0,
                        Color.Blank,
                        ((x + y) % 2) != 0
                            ? RaylibBackend.Fade(RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiControlProperty.BorderColorDisabled)), 0.4f)
                            : RaylibBackend.Fade(RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiControlProperty.BaseColorDisabled)), 0.4f));
                }
            }

            RaylibBackend.DrawRectangleGradientEx(
                bounds,
                new Color { R = 255, G = 255, B = 255, A = 0 },
                new Color { R = 255, G = 255, B = 255, A = 0 },
                RaylibBackend.Fade(new Color { R = 0, G = 0, B = 0, A = 255 }, guiAlpha),
                RaylibBackend.Fade(new Color { R = 0, G = 0, B = 0, A = 255 }, guiAlpha));
        }
        else
        {
            RaylibBackend.DrawRectangleGradientEx(
                bounds,
                RaylibBackend.Fade(RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiControlProperty.BaseColorDisabled)), 0.1f),
                RaylibBackend.Fade(RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiControlProperty.BaseColorDisabled)), 0.1f),
                RaylibBackend.Fade(RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiControlProperty.BorderColorDisabled)), guiAlpha),
                RaylibBackend.Fade(RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiControlProperty.BorderColorDisabled)), guiAlpha));
        }

        GuiDrawRectangle(
            bounds,
            GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiControlProperty.BorderWidth),
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiPropertyElement.Border + ((int)state * 3))),
            Color.Blank);

        // Draw alpha bar: selector
        GuiDrawRectangle(
            selector,
            0,
            Color.Blank,
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiPropertyElement.Border + ((int)state * 3))));
        //--------------------------------------------------------------------

        return result;
    }

    /// <summary>
    /// Color Bar Alpha control.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the alpha value was changed by the user.</returns>
    public static GuiResult GuiColorBarAlpha(Rectangle bounds, string? text, ref float alpha)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (float* alphaPointer = &alpha)
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiColorBarAlpha(bounds, (sbyte*)pointer, alphaPointer);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }

    /// <summary>
    /// Color Bar Hue control.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the hue value was changed by the user.</returns>
    public static int GuiColorBarHue(Rectangle bounds, sbyte* text, float* hue)
    {
        int result = (int)GuiResult.None;
        GuiState state = guiState;

        float prevHue = *hue;
        Rectangle selector = new Rectangle
        {
            X = bounds.X - GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiColorPickerProperty.HuebarSelectorOverflow),
            Y = bounds.Y + (*hue / 360.0f * bounds.Height) - (GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiColorPickerProperty.HuebarSelectorHeight) / 2),
            Width = bounds.Width + (GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiColorPickerProperty.HuebarSelectorOverflow) * 2),
            Height = GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiColorPickerProperty.HuebarSelectorHeight)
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

                        *hue = (mousePoint.Y - bounds.Y) * 360 / bounds.Height;
                        if (*hue <= 0.0f) *hue = 0.0f;
                        if (*hue >= 359.0f) *hue = 359.0f;
                    }
                }
                else
                {
                    guiControlExclusiveMode = false;
                    guiControlExclusiveRec = new Rectangle { X = 0, Y = 0, Width = 0, Height = 0 };
                }
            }
            else if (RaylibBackend.CheckCollisionPointRec(mousePoint, bounds) || RaylibBackend.CheckCollisionPointRec(mousePoint, selector))
            {
                if (GuiInput.ButtonDown)
                {
                    state = GuiState.Pressed;
                    guiControlExclusiveMode = true;
                    guiControlExclusiveRec = bounds; // Store bounds as an identifier when dragging starts

                    *hue = (mousePoint.Y - bounds.Y) * 360 / bounds.Height;
                    if (*hue <= 0.0f) *hue = 0.0f;
                    if (*hue >= 359.0f) *hue = 359.0f;
                }
                else
                {
                    state = GuiState.Focused;
                }

                /*if (GUI_KEY_DOWN(KEY_UP))
                {
                    hue -= 2.0f;
                    if (hue <= 0.0f) hue = 0.0f;
                }
                else if (GUI_KEY_DOWN(KEY_DOWN))
                {
                    hue += 2.0f;
                    if (hue >= 360.0f) hue = 360.0f;
                }*/
            }
        }

        if (prevHue != *hue) result = (int)GuiResult.Changed;
        //--------------------------------------------------------------------

        // Draw control
        //--------------------------------------------------------------------
        if (state != GuiState.Disabled)
        {
            // Draw hue bar:color bars
            // NOTE: Using DrawRectangleGradientEx(bounds, color1, color2, color2, color1);
            RaylibBackend.DrawRectangleGradientEx(
                new Rectangle { X = bounds.X, Y = bounds.Y, Width = bounds.Width, Height = bounds.Height / 6.0f },
                RaylibBackend.Fade(new Color { R = 255, G = 0, B = 0, A = 255 }, guiAlpha),
                RaylibBackend.Fade(new Color { R = 255, G = 255, B = 0, A = 255 }, guiAlpha),
                RaylibBackend.Fade(new Color { R = 255, G = 255, B = 0, A = 255 }, guiAlpha),
                RaylibBackend.Fade(new Color { R = 255, G = 0, B = 0, A = 255 }, guiAlpha));
            RaylibBackend.DrawRectangleGradientEx(
                new Rectangle { X = bounds.X, Y = bounds.Y + (1 * (bounds.Height / 6.0f)), Width = bounds.Width, Height = bounds.Height / 6.0f },
                RaylibBackend.Fade(new Color { R = 255, G = 255, B = 0, A = 255 }, guiAlpha),
                RaylibBackend.Fade(new Color { R = 0, G = 255, B = 0, A = 255 }, guiAlpha),
                RaylibBackend.Fade(new Color { R = 0, G = 255, B = 0, A = 255 }, guiAlpha),
                RaylibBackend.Fade(new Color { R = 255, G = 255, B = 0, A = 255 }, guiAlpha));
            RaylibBackend.DrawRectangleGradientEx(
                new Rectangle { X = bounds.X, Y = bounds.Y + (2 * (bounds.Height / 6.0f)), Width = bounds.Width, Height = bounds.Height / 6.0f },
                RaylibBackend.Fade(new Color { R = 0, G = 255, B = 0, A = 255 }, guiAlpha),
                RaylibBackend.Fade(new Color { R = 0, G = 255, B = 255, A = 255 }, guiAlpha),
                RaylibBackend.Fade(new Color { R = 0, G = 255, B = 255, A = 255 }, guiAlpha),
                RaylibBackend.Fade(new Color { R = 0, G = 255, B = 0, A = 255 }, guiAlpha));
            RaylibBackend.DrawRectangleGradientEx(
                new Rectangle { X = bounds.X, Y = bounds.Y + (3 * (bounds.Height / 6.0f)), Width = bounds.Width, Height = bounds.Height / 6.0f },
                RaylibBackend.Fade(new Color { R = 0, G = 255, B = 255, A = 255 }, guiAlpha),
                RaylibBackend.Fade(new Color { R = 0, G = 0, B = 255, A = 255 }, guiAlpha),
                RaylibBackend.Fade(new Color { R = 0, G = 0, B = 255, A = 255 }, guiAlpha),
                RaylibBackend.Fade(new Color { R = 0, G = 255, B = 255, A = 255 }, guiAlpha));
            RaylibBackend.DrawRectangleGradientEx(
                new Rectangle { X = bounds.X, Y = bounds.Y + (4 * (bounds.Height / 6.0f)), Width = bounds.Width, Height = bounds.Height / 6.0f },
                RaylibBackend.Fade(new Color { R = 0, G = 0, B = 255, A = 255 }, guiAlpha),
                RaylibBackend.Fade(new Color { R = 255, G = 0, B = 255, A = 255 }, guiAlpha),
                RaylibBackend.Fade(new Color { R = 255, G = 0, B = 255, A = 255 }, guiAlpha),
                RaylibBackend.Fade(new Color { R = 0, G = 0, B = 255, A = 255 }, guiAlpha));
            RaylibBackend.DrawRectangleGradientEx(
                new Rectangle { X = bounds.X, Y = bounds.Y + (5 * (bounds.Height / 6.0f)), Width = bounds.Width, Height = bounds.Height / 6.0f },
                RaylibBackend.Fade(new Color { R = 255, G = 0, B = 255, A = 255 }, guiAlpha),
                RaylibBackend.Fade(new Color { R = 255, G = 0, B = 0, A = 255 }, guiAlpha),
                RaylibBackend.Fade(new Color { R = 255, G = 0, B = 0, A = 255 }, guiAlpha),
                RaylibBackend.Fade(new Color { R = 255, G = 0, B = 255, A = 255 }, guiAlpha));
        }
        else
        {
            RaylibBackend.DrawRectangleGradientEx(
                bounds,
                RaylibBackend.Fade(RaylibBackend.Fade(RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiControlProperty.BaseColorDisabled)), 0.1f), guiAlpha),
                RaylibBackend.Fade(RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiControlProperty.BorderColorDisabled)), guiAlpha),
                RaylibBackend.Fade(RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiControlProperty.BorderColorDisabled)), guiAlpha),
                RaylibBackend.Fade(RaylibBackend.Fade(RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiControlProperty.BaseColorDisabled)), 0.1f), guiAlpha));
        }

        GuiDrawRectangle(
            bounds,
            GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiControlProperty.BorderWidth),
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiPropertyElement.Border + ((int)state * 3))),
            Color.Blank);

        // Draw hue bar: selector
        GuiDrawRectangle(
            selector,
            0,
            Color.Blank,
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiPropertyElement.Border + ((int)state * 3))));
        //--------------------------------------------------------------------

        return result;
    }

    /// <summary>
    /// Color Bar Hue control.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the hue value was changed by the user.</returns>
    public static GuiResult GuiColorBarHue(Rectangle bounds, string? text, ref float hue)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (float* huePointer = &hue)
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiColorBarHue(bounds, (sbyte*)pointer, huePointer);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }

    /// <summary>
    /// Color Picker control.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the color was changed by the user.</returns>
    /// <remarks>
    /// Converts RGB to HSV internally, which can cause the Hue control to jump.
    /// <see cref="GuiColorPickerHSV(Rectangle, sbyte*, Vector3*)"/> avoids the conversion.
    /// </remarks>
    public static int GuiColorPicker(Rectangle bounds, sbyte* text, Color* color)
    {
        int result = (int)GuiResult.None;

        Color temp = new Color { R = 200, G = 0, B = 0, A = 255 };
        if (color == null) color = &temp;

        result = GuiColorPanel(bounds, null, color);

        Rectangle boundsHue = new Rectangle
        {
            X = bounds.X + bounds.Width + GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiColorPickerProperty.HuebarPadding),
            Y = bounds.Y,
            Width = GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiColorPickerProperty.HuebarWidth),
            Height = bounds.Height
        };

        // NOTE: this conversion can cause low hue-resolution, if the r, g and b value are very similar, which causes the hue bar to shift around when only the GuiColorPanel is used
        Vector3 hsv = ConvertRGBtoHSV(new Vector3(color->R / 255.0f, color->G / 255.0f, color->B / 255.0f));

        result = GuiColorBarHue(boundsHue, null, &hsv.X);

        Vector3 rgb = ConvertHSVtoRGB(hsv);

        *color = new Color
        {
            R = (byte)MathF.Round(rgb.X * 255.0f, MidpointRounding.AwayFromZero),
            G = (byte)MathF.Round(rgb.Y * 255.0f, MidpointRounding.AwayFromZero),
            B = (byte)MathF.Round(rgb.Z * 255.0f, MidpointRounding.AwayFromZero),
            A = color->A
        };

        return result;
    }

    /// <summary>
    /// Color Picker control.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the color was changed by the user.</returns>
    /// <remarks>
    /// Converts RGB to HSV internally, which can cause the Hue control to jump.
    /// <see cref="GuiColorPickerHSV(Rectangle, sbyte*, Vector3*)"/> avoids the conversion.
    /// </remarks>
    public static GuiResult GuiColorPicker(Rectangle bounds, string? text, ref Color color)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (Color* colorPointer = &color)
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiColorPicker(bounds, (sbyte*)pointer, colorPointer);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }

    /// <summary>
    /// Color Picker control that avoids conversion to RGB and back to HSV on each call, thus
    /// avoiding jittering. Divided into <see cref="GuiColorPanelHSV(Rectangle, sbyte*, Vector3*)"/>
    /// and <see cref="GuiColorBarHue(Rectangle, sbyte*, float*)"/>.
    /// </summary>
    /// <remarks><paramref name="text"/> is unused: raygui.h:4234 never reads it in the function
    /// body (both inner calls pass their own <c>NULL</c>).</remarks>
    /// <returns><see cref="GuiResult.Changed"/> when the color was changed by the user.</returns>
    public static int GuiColorPickerHSV(Rectangle bounds, sbyte* text, Vector3* colorHsv)
    {
        int result = (int)GuiResult.None;

        Vector3 tempHsv = default;

        if (colorHsv == null)
        {
            Vector3 tempColor = new Vector3(200.0f / 255.0f, 0.0f, 0.0f);
            tempHsv = ConvertRGBtoHSV(tempColor);
            colorHsv = &tempHsv;
        }

        result = GuiColorPanelHSV(bounds, (sbyte*)null, colorHsv);

        Rectangle boundsHue = new Rectangle
        {
            X = bounds.X + bounds.Width + GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiColorPickerProperty.HuebarPadding),
            Y = bounds.Y,
            Width = GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiColorPickerProperty.HuebarWidth),
            Height = bounds.Height
        };

        result = GuiColorBarHue(boundsHue, (sbyte*)null, &colorHsv->X);

        return result;
    }

    /// <summary>
    /// Color Picker control that avoids conversion to RGB and back to HSV on each call, thus
    /// avoiding jittering.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the color was changed by the user.</returns>
    public static GuiResult GuiColorPickerHSV(Rectangle bounds, string? text, ref Vector3 colorHsv)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (Vector3* colorHsvPointer = &colorHsv)
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiColorPickerHSV(bounds, (sbyte*)pointer, colorHsvPointer);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }

    /// <summary>
    /// Color Panel control, using Hue-Saturation-Value color data.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the color was changed by the user.</returns>
    public static int GuiColorPanelHSV(Rectangle bounds, sbyte* text, Vector3* colorHsv)
    {
        int result = (int)GuiResult.None;
        GuiState state = guiState;

        Vector3 prevColorHsv = *colorHsv;
        Vector2 pickerSelector = default;
        Color colWhite = new Color { R = 255, G = 255, B = 255, A = 255 };
        Color colBlack = new Color { R = 0, G = 0, B = 0, A = 255 };

        pickerSelector.X = bounds.X + (colorHsv->Y * bounds.Width);            // HSV: Saturation
        pickerSelector.Y = bounds.Y + ((1.0f - colorHsv->Z) * bounds.Height);  // HSV: Value

        Vector3 maxHue = new Vector3(colorHsv->X, 1.0f, 1.0f);
        Vector3 rgbHue = ConvertHSVtoRGB(maxHue);
        Color maxHueCol = new Color { R = (byte)(255.0f * rgbHue.X), G = (byte)(255.0f * rgbHue.Y), B = (byte)(255.0f * rgbHue.Z), A = 255 };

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
                        pickerSelector = mousePoint;

                        if (pickerSelector.X < bounds.X) pickerSelector.X = bounds.X;
                        if (pickerSelector.X > bounds.X + bounds.Width) pickerSelector.X = bounds.X + bounds.Width;
                        if (pickerSelector.Y < bounds.Y) pickerSelector.Y = bounds.Y;
                        if (pickerSelector.Y > bounds.Y + bounds.Height) pickerSelector.Y = bounds.Y + bounds.Height;

                        // Calculate color from picker
                        Vector2 colorPick = new Vector2(pickerSelector.X - bounds.X, pickerSelector.Y - bounds.Y);

                        colorPick.X /= bounds.Width; // Get normalized value on x
                        colorPick.Y /= bounds.Height; // Get normalized value on y

                        colorHsv->Y = colorPick.X;
                        colorHsv->Z = 1.0f - colorPick.Y;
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
                    guiControlExclusiveRec = bounds;
                    pickerSelector = mousePoint;

                    // Calculate color from picker
                    Vector2 colorPick = new Vector2(pickerSelector.X - bounds.X, pickerSelector.Y - bounds.Y);

                    colorPick.X /= bounds.Width;     // Get normalized value on x
                    colorPick.Y /= bounds.Height;    // Get normalized value on y

                    colorHsv->Y = colorPick.X;
                    colorHsv->Z = 1.0f - colorPick.Y;
                }
                else
                {
                    state = GuiState.Focused;
                }
            }
        }

        if ((prevColorHsv.X != colorHsv->X) ||
            (prevColorHsv.Y != colorHsv->Y) ||
            (prevColorHsv.Z != colorHsv->Z))
        {
            result = (int)GuiResult.Changed;
        }
        //--------------------------------------------------------------------

        // Draw control
        //--------------------------------------------------------------------
        if (state != GuiState.Disabled)
        {
            RaylibBackend.DrawRectangleGradientEx(bounds, RaylibBackend.Fade(colWhite, guiAlpha), RaylibBackend.Fade(colWhite, guiAlpha), RaylibBackend.Fade(maxHueCol, guiAlpha), RaylibBackend.Fade(maxHueCol, guiAlpha));
            RaylibBackend.DrawRectangleGradientEx(bounds, RaylibBackend.Fade(colBlack, 0), RaylibBackend.Fade(colBlack, guiAlpha), RaylibBackend.Fade(colBlack, guiAlpha), RaylibBackend.Fade(colBlack, 0));

            // Draw color picker: selector
            Rectangle selector = new Rectangle
            {
                X = pickerSelector.X - (GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiColorPickerProperty.ColorSelectorSize) / 2),
                Y = pickerSelector.Y - (GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiColorPickerProperty.ColorSelectorSize) / 2),
                Width = GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiColorPickerProperty.ColorSelectorSize),
                Height = GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiColorPickerProperty.ColorSelectorSize)
            };

            GuiDrawRectangle(selector, 0, Color.Blank, colWhite);
        }
        else
        {
            RaylibBackend.DrawRectangleGradientEx(
                bounds,
                RaylibBackend.Fade(RaylibBackend.Fade(RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiControlProperty.BaseColorDisabled)), 0.1f), guiAlpha),
                RaylibBackend.Fade(RaylibBackend.Fade(colBlack, 0.6f), guiAlpha),
                RaylibBackend.Fade(RaylibBackend.Fade(colBlack, 0.6f), guiAlpha),
                RaylibBackend.Fade(RaylibBackend.Fade(RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiControlProperty.BorderColorDisabled)), 0.6f), guiAlpha));
        }

        GuiDrawRectangle(
            bounds,
            GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiControlProperty.BorderWidth),
            RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ColorPicker, (int)GuiPropertyElement.Border + ((int)state * 3))),
            Color.Blank);
        //--------------------------------------------------------------------

        return result;
    }

    /// <summary>
    /// Color Panel control, using Hue-Saturation-Value color data.
    /// </summary>
    /// <returns><see cref="GuiResult.Changed"/> when the color was changed by the user.</returns>
    public static GuiResult GuiColorPanelHSV(Rectangle bounds, string? text, ref Vector3 colorHsv)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(text, scratch);

        try
        {
            fixed (Vector3* colorHsvPointer = &colorHsv)
            fixed (byte* pointer = utf8.Bytes)
            {
                return (GuiResult)GuiColorPanelHSV(bounds, (sbyte*)pointer, colorHsvPointer);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }
}
