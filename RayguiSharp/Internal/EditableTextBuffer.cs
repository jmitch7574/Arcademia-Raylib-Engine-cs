using System;
using System.Buffers;
using System.Text;
using System.Text.Unicode;

namespace RayguiSharp.Internal;

/// <remarks>
/// The shared helper behind every Managed editable text overload. It holds the working buffer
/// raygui writes into plus a copy taken before the call, so the string is rebuilt only in frames
/// where the user actually edited it.
/// <para>
/// <c>textSize</c> is a byte count including the NUL terminator, exactly as in raygui.
/// </para>
/// </remarks>
internal ref struct EditableTextBuffer
{
    internal const int StackThreshold = 1024;

    private readonly byte[]? rented;

    private readonly Span<byte> working;

    private readonly Span<byte> original;

    /// <remarks>
    /// <paramref name="scratch"/> should hold <c>2 * textSize</c> bytes to stay off the pool.
    /// </remarks>
    internal EditableTextBuffer(string? text, int textSize, Span<byte> scratch)
    {
        int required = textSize * 2;
        Span<byte> buffer;

        if (required <= scratch.Length)
        {
            rented = null;
            buffer = scratch;
        }
        else
        {
            rented = ArrayPool<byte>.Shared.Rent(required);
            buffer = rented;
        }

        working = buffer.Slice(0, textSize);
        original = buffer.Slice(textSize, textSize);
        working.Clear();

        if (text != null)
        {
            // Leaves room for the terminator and stops on a whole codepoint, so a value that does
            // not fit is shown truncated instead of writing a split sequence.
            Utf8.FromUtf16(text, working.Slice(0, textSize - 1), out _, out int written, true, true);
            working[written] = 0;
        }

        working.CopyTo(original);
    }

    /// <remarks>
    /// The buffer raygui edits in place. Pin it and pass the pointer to the Base layer.
    /// </remarks>
    internal readonly Span<byte> Bytes => working;

    internal readonly bool Changed => !working.SequenceEqual(original);

    /// <summary>
    /// Rebuilds <paramref name="text"/> only when the bytes changed.
    /// </summary>
    /// <returns><c>true</c> when a new string was produced.</returns>
    internal readonly bool TryWriteBack(ref string? text)
    {
        if (!Changed)
        {
            return false;
        }

        int length = working.IndexOf((byte)0);

        if (length < 0)
        {
            length = working.Length;
        }

        text = Encoding.UTF8.GetString(working.Slice(0, length));
        return true;
    }

    internal readonly void Dispose()
    {
        if (rented != null)
        {
            ArrayPool<byte>.Shared.Return(rented);
        }
    }
}
