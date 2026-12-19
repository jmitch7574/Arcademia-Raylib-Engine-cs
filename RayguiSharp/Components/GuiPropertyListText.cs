// Small text helpers shared by GuiDMPropertyList's per-type drawing code.

using System;
using System.Globalization;
using System.Text;
using RayguiSharp.Internal;
using Raylib_cs;
using static RayguiSharp.Raygui;

namespace RayguiSharp.Components;

internal static unsafe class GuiPropertyListText
{
    internal static int Utf8Length(sbyte* text)
    {
        if (text == null)
        {
            return 0;
        }

        int length = 0;

        while (text[length] != 0)
        {
            length++;
        }

        return length;
    }

    /// <remarks>
    /// C: <c>strtod(textValue, NULL)</c>. <c>strtod</c> returns 0 on total failure (no numeric
    /// prefix at all); <c>double.TryParse</c> does the same for the empty or sign/dot-only
    /// strings this buffer can otherwise hold (a bare "-" or ".") since editing only ever leaves
    /// digits, one dot, and a leading minus in the buffer.
    /// </remarks>
    internal static double ParseDoubleOrZero(sbyte* text)
    {
        int length = Utf8Length(text);
        Span<char> chars = stackalloc char[length];
        int charCount = Encoding.UTF8.GetChars(new ReadOnlySpan<byte>(text, length), chars);

        return double.TryParse(chars.Slice(0, charCount), NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
            ? value
            : 0.0;
    }

    internal static string ToManagedString(sbyte* text)
    {
        return text == null ? string.Empty : new string(text);
    }

    // C: PROPERTY_COLLAPSED_ICON "+" / PROPERTY_EXPANDED_ICON "-".
    internal static void DrawCollapseIcon(Rectangle titleBounds, bool collapsed, Color textColor)
    {
        fixed (byte* icon = collapsed ? "+"u8 : "-"u8)
        {
            GuiDrawText((sbyte*)icon, titleBounds, (int)GuiTextAlignment.Left, textColor);
        }
    }

    // C: TextFormat("[%.0f, %.0f]", ...) and its 3/4 component siblings.
    internal static void DrawBracketedFloats(Rectangle bounds, ReadOnlySpan<float> components, Color textColor)
    {
        Span<byte> label = stackalloc byte[64];
        int written = 0;
        label[written++] = (byte)'[';

        for (int i = 0; i < components.Length; i++)
        {
            if (i > 0)
            {
                label[written++] = (byte)',';
                label[written++] = (byte)' ';
            }

            written += Utf8Format.FormatFloatPrecision(label.Slice(written), components[i], 0);
        }

        label[written++] = (byte)']';
        label[written] = 0;

        fixed (byte* labelPointer = label)
        {
            GuiDrawText((sbyte*)labelPointer, bounds, (int)GuiTextAlignment.Left, textColor);
        }
    }
}
