using System;
using System.Buffers;
using System.Text;

namespace RayguiSharp.Internal;

/// <remarks>
/// Encodes every item into one NUL separated buffer and records each item's offset. Pointers are
/// built by the caller inside its own <c>fixed</c> block, so no pointer outlives the pinning.
/// </remarks>
internal ref struct Utf8TextArray
{
    internal const int StackThreshold = 1024;

    private readonly byte[]? rentedBytes;

    private readonly int[]? rentedOffsets;

    private readonly Span<byte> bytes;

    private readonly Span<int> offsets;

    internal Utf8TextArray(string[]? items, Span<byte> byteScratch, Span<int> offsetScratch)
    {
        if (items == null || items.Length == 0)
        {
            rentedBytes = null;
            rentedOffsets = null;
            bytes = default;
            offsets = default;
            Count = 0;
            return;
        }

        Count = items.Length;

        int required = 0;
        for (int i = 0; i < items.Length; i++)
        {
            required += Encoding.UTF8.GetByteCount(items[i] ?? string.Empty) + 1;
        }

        Span<byte> byteBuffer;
        if (required <= byteScratch.Length)
        {
            rentedBytes = null;
            byteBuffer = byteScratch;
        }
        else
        {
            rentedBytes = ArrayPool<byte>.Shared.Rent(required);
            byteBuffer = rentedBytes;
        }

        if (items.Length <= offsetScratch.Length)
        {
            rentedOffsets = null;
            offsets = offsetScratch.Slice(0, items.Length);
        }
        else
        {
            rentedOffsets = ArrayPool<int>.Shared.Rent(items.Length);
            offsets = rentedOffsets.AsSpan(0, items.Length);
        }

        int position = 0;
        for (int i = 0; i < items.Length; i++)
        {
            offsets[i] = position;
            int written = Encoding.UTF8.GetBytes(items[i] ?? string.Empty, byteBuffer.Slice(position));
            position += written;
            byteBuffer[position] = 0;
            position++;
        }

        bytes = byteBuffer.Slice(0, position);
    }

    internal int Count { get; }

    internal readonly ReadOnlySpan<byte> Bytes => bytes;

    internal readonly ReadOnlySpan<int> Offsets => offsets;

    /// <remarks>
    /// <paramref name="origin"/> must point at the pinned first byte of <see cref="Bytes"/>.
    /// </remarks>
    internal readonly unsafe void FillPointers(byte* origin, Span<IntPtr> pointers)
    {
        for (int i = 0; i < Count; i++)
        {
            pointers[i] = (IntPtr)(origin + offsets[i]);
        }
    }

    internal readonly void Dispose()
    {
        if (rentedBytes != null)
        {
            ArrayPool<byte>.Shared.Return(rentedBytes);
        }

        if (rentedOffsets != null)
        {
            ArrayPool<int>.Shared.Return(rentedOffsets);
        }
    }
}
