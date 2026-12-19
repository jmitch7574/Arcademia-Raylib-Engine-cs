using System;
using System.Globalization;

namespace RayguiSharp.Internal;

/// <remarks>
/// Replaces raygui's TextFormat() calls. Those calls resolve to raylib's TextFormat in rtext.c:
/// vsnprintf into a 1024 byte buffer, and on overflow the last four bytes become "...\0". Both
/// behaviours are reproduced exactly.
/// </remarks>
internal static class Utf8Format
{
    internal const int MaxTextBufferLength = 1024;

    private const int MaxContentLength = MaxTextBufferLength - 1;

    /// <remarks>
    /// raygui.h:2442, GuiComboBox. The longest possible result is 23 bytes, so it never truncates.
    /// </remarks>
    internal const int MaxIntPairLength = 24;

    internal static int FormatIntPair(Span<byte> destination, int first, int second)
    {
        // Not Utf8.TryWrite with an interpolated string: that boxes both ints on this runtime
        // (measured 48 bytes/call) instead of using IUtf8SpanFormattable.TryFormat directly.
        first.TryFormat(destination, out int firstWritten, provider: CultureInfo.InvariantCulture);
        destination[firstWritten] = (byte)'/';
        second.TryFormat(destination.Slice(firstWritten + 1), out int secondWritten, provider: CultureInfo.InvariantCulture);
        int written = firstWritten + 1 + secondWritten;
        destination[written] = 0;
        return written;
    }

    /// <remarks>
    /// raygui.h:3149, GuiValueBox's own <c>snprintf(textValue, ..., "%i", *value)</c>. Not a
    /// TextFormat() call, but the same zero-allocation concern applies.
    /// </remarks>
    internal static int FormatInt(Span<byte> destination, int value)
    {
        value.TryFormat(destination, out int written, provider: CultureInfo.InvariantCulture);
        destination[written] = 0;
        return written;
    }

    /// <remarks>
    /// Replaces <c>gui_curve_editor.h</c>'s own <c>TextFormat("%.2f", ...)</c> calls. float
    /// implements IUtf8SpanFormattable directly (as int already does above), and .NET's "F2" is
    /// correctly-rounded from the exact binary value exactly like glibc's printf, so the two
    /// agree for every value this component can produce.
    /// </remarks>
    internal static int FormatFloat2(Span<byte> destination, float value)
    {
        value.TryFormat(destination, out int written, "F2", CultureInfo.InvariantCulture);
        destination[written] = 0;
        return written;
    }

    /// <remarks>
    /// Replaces <c>dm_property_list.h</c>'s own <c>snprintf(textValue, ..., "%.*f", precision,
    /// value)</c> (a runtime precision, unlike <see cref="FormatFloat2"/>'s fixed "%.2f") and its
    /// <c>TextFormat("%.0f", ...)</c> calls. Builds the "F&lt;precision&gt;" format spec in a
    /// small stack buffer rather than an interpolated string, for the same reason
    /// <see cref="FormatIntPair"/> avoids one.
    /// </remarks>
    internal static int FormatFloatPrecision(Span<byte> destination, double value, int precision)
    {
        Span<char> formatSpec = stackalloc char[8];
        formatSpec[0] = 'F';
        precision.TryFormat(formatSpec.Slice(1), out int digitsWritten, provider: CultureInfo.InvariantCulture);
        value.TryFormat(destination, out int written, formatSpec.Slice(0, 1 + digitsWritten), CultureInfo.InvariantCulture);
        destination[written] = 0;
        return written;
    }

    /// <remarks>
    /// Replaces <c>dm_property_list.h</c>'s own <c>TextFormat("#%02X%02X%02X%02X", ...)</c> call.
    /// </remarks>
    internal static int FormatHexColor(Span<byte> destination, byte r, byte g, byte b, byte a)
    {
        destination[0] = (byte)'#';
        WriteHexByte(destination.Slice(1), r);
        WriteHexByte(destination.Slice(3), g);
        WriteHexByte(destination.Slice(5), b);
        WriteHexByte(destination.Slice(7), a);
        destination[9] = 0;
        return 9;
    }

    private static void WriteHexByte(Span<byte> destination, byte value)
    {
        const string digits = "0123456789ABCDEF";
        destination[0] = (byte)digits[value >> 4];
        destination[1] = (byte)digits[value & 0xF];
    }

    /// <remarks>
    /// raygui.h:4676, 4686 and 4687, GuiLoadStyle.
    /// </remarks>
    internal static int FormatPathPair(Span<byte> destination, ReadOnlySpan<byte> first, ReadOnlySpan<byte> second)
    {
        int required = first.Length + 1 + second.Length;

        if (required < MaxTextBufferLength)
        {
            first.CopyTo(destination);
            destination[first.Length] = (byte)'/';
            second.CopyTo(destination.Slice(first.Length + 1));
            destination[required] = 0;
            return required;
        }

        int copied = Math.Min(first.Length, MaxContentLength);
        first.Slice(0, copied).CopyTo(destination);

        if (copied < MaxContentLength)
        {
            destination[copied] = (byte)'/';
            copied++;
            int fromSecond = Math.Min(second.Length, MaxContentLength - copied);
            second.Slice(0, fromSecond).CopyTo(destination.Slice(copied));
        }

        // raylib marks the overflow by overwriting the last four bytes with "...\0".
        destination[MaxContentLength - 3] = (byte)'.';
        destination[MaxContentLength - 2] = (byte)'.';
        destination[MaxContentLength - 1] = (byte)'.';
        destination[MaxContentLength] = 0;
        return MaxContentLength;
    }
}
