using System;
using System.Buffers;
using System.Text;

namespace RayguiSharp.Internal;

/// <remarks>
/// Pin with <c>fixed</c> and pass the pointer straight to the Base layer. A null string yields an
/// empty span, and pinning an empty span yields a null pointer, which is what raygui expects for
/// absent text.
/// </remarks>
internal ref struct Utf8Text
{
    internal const int StackThreshold = 1024;

    private readonly byte[]? rented;

    private readonly Span<byte> bytes;

    internal Utf8Text(string? text, Span<byte> scratch)
    {
        if (text == null)
        {
            rented = null;
            bytes = default;
            return;
        }

        int required = Encoding.UTF8.GetByteCount(text) + 1;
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

        int written = Encoding.UTF8.GetBytes(text, buffer);
        buffer[written] = 0;
        bytes = buffer.Slice(0, written + 1);
    }

    /// <remarks>
    /// NUL terminated, or empty when the source string was null.
    /// </remarks>
    internal readonly ReadOnlySpan<byte> Bytes => bytes;

    internal readonly void Dispose()
    {
        if (rented != null)
        {
            ArrayPool<byte>.Shared.Return(rented);
        }
    }
}
