// Port of raygui.h 5.0: Icons functionality

using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using RayguiSharp.Internal;
using Raylib_cs;

namespace RayguiSharp;

public static unsafe partial class Raygui
{
    private const int GuiIconTextBufferSize = 1024;

    private const int GuiIconTextCacheCapacity = 256;

    // C: guiIconsPtr is a raw pointer that GuiLoadIconsFromMemory() replaces, and GuiGetIcons()
    // hands out. Managed arrays move, so the icon data lives in unmanaged memory instead, seeded
    // once from the generated guiIcons table.
    private static uint* guiIconsPtr;

    private static uint guiIconScale = 1;

    private static readonly Dictionary<(int IconId, string? Text), string> guiIconTextCache = new Dictionary<(int, string?), string>();

    private static uint* GuiIcons()
    {
        if (guiIconsPtr == null)
        {
            guiIconsPtr = (uint*)NativeMemory.AllocZeroed((nuint)guiIcons.Length, sizeof(uint));

            for (int i = 0; i < guiIcons.Length; i++)
            {
                guiIconsPtr[i] = guiIcons[i];
            }
        }

        return guiIconsPtr;
    }

    /// <summary>
    /// Gets the raygui icons data pointer.
    /// </summary>
    /// <returns>A pointer to <see cref="RAYGUI_ICON_MAX_ICONS"/> icons of <see cref="RAYGUI_ICON_DATA_ELEMENTS"/> elements each.</returns>
    public static uint* GuiGetIcons()
    {
        return GuiIcons();
    }

    /// <summary>
    /// Sets the default icon drawing size.
    /// </summary>
    public static void GuiSetIconScale(int scale)
    {
        if (scale >= 1) guiIconScale = (uint)scale;
    }

    /// <summary>
    /// Draws an icon using the given pixel size at the given position.
    /// </summary>
    public static void GuiDrawIcon(int iconId, int posX, int posY, int pixelSize, Color color)
    {
        uint* icons = GuiIcons();

        for (int i = 0, y = 0; i < RAYGUI_ICON_SIZE * RAYGUI_ICON_SIZE / 32; i++)
        {
            uint data = icons[(iconId * RAYGUI_ICON_DATA_ELEMENTS) + i];

            for (int k = 0; k < 32; k++)
            {
                if ((data & (1u << k)) != 0)
                {
                    GuiDrawRectangle(
                        new Rectangle
                        {
                            X = posX + ((k % RAYGUI_ICON_SIZE) * pixelSize),
                            Y = posY + (y * pixelSize),
                            Width = pixelSize,
                            Height = pixelSize
                        },
                        0,
                        new Color { R = 0, G = 0, B = 0, A = 0 },
                        color);
                }

                if ((k == 15) || (k == 31)) y++;
            }
        }
    }

    /// <summary>
    /// Draws an icon using the given pixel size at the given position.
    /// </summary>
    public static void GuiDrawIcon(GuiIconName iconId, int posX, int posY, int pixelSize, Color color)
    {
        GuiDrawIcon((int)iconId, posX, posY, pixelSize, color);
    }

    /// <summary>
    /// Gets text with an icon id prepended, as the <c>#NNN#</c> marker raygui understands.
    /// </summary>
    /// <returns>A pointer to an internal buffer, overwritten by the next call.</returns>
    public static sbyte* GuiIconText(int iconId, sbyte* text)
    {
        if (text != null)
        {
            sbyte* buffer = GuiIconTextBuffer();
            for (int i = 0; i < GuiIconTextBufferSize; i++) buffer[i] = 0;

            WriteIconMarker(buffer, iconId);

            for (int i = 5; i < GuiIconTextBufferSize; i++)
            {
                buffer[i] = text[i - 5];
                if (text[i - 5] == '\0') break;
            }

            return buffer;
        }

        sbyte* iconBuffer = GuiIconTextIconBuffer();
        for (int i = 0; i < 16; i++) iconBuffer[i] = 0;
        WriteIconMarker(iconBuffer, iconId);

        return iconBuffer;
    }

    /// <summary>
    /// Gets text with an icon id prepended, as the <c>#NNN#</c> marker raygui understands.
    /// </summary>
    /// <returns>A cached string, so repeated calls with the same inputs do not allocate.</returns>
    /// <remarks>
    /// The cache holds <see cref="GuiIconTextCacheCapacity"/> entries and is cleared entirely when
    /// it overflows, so the first call with a given pair allocates and later ones do not.
    /// </remarks>
    public static string GuiIconText(GuiIconName iconId, string? text)
    {
        (int, string?) key = ((int)iconId, text);

        if (guiIconTextCache.TryGetValue(key, out string? cached))
        {
            return cached;
        }

        string value = text == null
            ? string.Create(5, (int)iconId, static (destination, id) => WriteIconMarker(destination, id))
            : string.Concat(string.Create(5, (int)iconId, static (destination, id) => WriteIconMarker(destination, id)), text);

        if (guiIconTextCache.Count >= GuiIconTextCacheCapacity)
        {
            guiIconTextCache.Clear();
        }

        guiIconTextCache[key] = value;
        return value;
    }

    /// <summary>
    /// Loads a raygui icons file (.rgi) into the internal icons data.
    /// </summary>
    /// <returns>
    /// The icon name ids when <paramref name="loadIconsName"/> is true, otherwise <c>null</c>. The
    /// caller owns the returned memory and must release it with <see cref="GuiUnloadIconsName"/>.
    /// </returns>
    public static sbyte** GuiLoadIcons(sbyte* fileName, bool loadIconsName)
    {
        string? path = Marshal.PtrToStringUTF8((nint)fileName);

        if (path == null || !File.Exists(path))
        {
            return null;
        }

        // C: reads the file with fopen and RL_CALLOC, then hands the buffer to the memory loader.
        byte[] fileData = File.ReadAllBytes(path);

        fixed (byte* pointer = fileData)
        {
            return GuiLoadIconsFromMemory(pointer, fileData.Length, loadIconsName);
        }
    }

    /// <summary>
    /// Loads a raygui icons file (.rgi) into the internal icons data.
    /// </summary>
    /// <returns>
    /// The icon name ids when <paramref name="loadIconsName"/> is true, otherwise <c>null</c>.
    /// </returns>
    /// <remarks>
    /// Unlike the Base overload, ownership of the underlying unmanaged buffer never passes to
    /// the caller: the names are decoded into this array and the buffer is released with
    /// <see cref="GuiUnloadIconsName"/> before returning, so there's nothing left to free.
    /// </remarks>
    public static string?[]? GuiLoadIcons(string fileName, bool loadIconsName)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(fileName, scratch);

        sbyte** namesPointer;
        try
        {
            fixed (byte* pointer = utf8.Bytes)
            {
                namesPointer = GuiLoadIcons((sbyte*)pointer, loadIconsName);
            }
        }
        finally
        {
            utf8.Dispose();
        }

        return DecodeAndFreeIconNames(namesPointer);
    }

    /// <summary>
    /// Loads raygui icons data (.rgi) from memory into the internal icons data.
    /// </summary>
    /// <returns>
    /// The icon name ids when <paramref name="loadIconsName"/> is true, otherwise <c>null</c>.
    /// </returns>
    /// <remarks>
    /// Unlike the Base overload, ownership of the underlying unmanaged buffer never passes to
    /// the caller: the names are decoded into this array and the buffer is released with
    /// <see cref="GuiUnloadIconsName"/> before returning, so there's nothing left to free.
    /// </remarks>
    public static string?[]? GuiLoadIconsFromMemory(ReadOnlySpan<byte> fileData, bool loadIconsName)
    {
        sbyte** namesPointer;
        fixed (byte* pointer = fileData)
        {
            namesPointer = GuiLoadIconsFromMemory(pointer, fileData.Length, loadIconsName);
        }

        return DecodeAndFreeIconNames(namesPointer);
    }

    private static string?[]? DecodeAndFreeIconNames(sbyte** namesPointer)
    {
        if (namesPointer == null) return null;

        try
        {
            List<string?> names = new List<string?>();
            for (int i = 0; i < RAYGUI_ICON_MAX_ICONS && namesPointer[i] != null; i++)
            {
                names.Add(Marshal.PtrToStringUTF8((nint)namesPointer[i]));
            }

            return names.ToArray();
        }
        finally
        {
            GuiUnloadIconsName(namesPointer);
        }
    }

    /// <summary>
    /// Loads raygui icons data (.rgi) from memory into the internal icons data.
    /// </summary>
    /// <returns>
    /// The icon name ids when <paramref name="loadIconsName"/> is true, otherwise <c>null</c>. The
    /// caller owns the returned memory and must release it with <see cref="GuiUnloadIconsName"/>.
    /// </returns>
    public static sbyte** GuiLoadIconsFromMemory(byte* fileData, int dataSize, bool loadIconsName)
    {
        // Icon File Structure (.rgi): "rGI " signature, version, reserved, icon count, icon size,
        // then one 32 byte name id per icon, then the icon bit data.
        if ((fileData == null) || (dataSize < 12)) return null;

        byte* fileDataPtr = fileData;
        sbyte** guiIconsName = null;

        short iconCount = *(short*)(fileDataPtr + 8);
        short iconSize = *(short*)(fileDataPtr + 10);
        fileDataPtr += 12;

        if ((fileData[0] == (byte)'r') && (fileData[1] == (byte)'G') && (fileData[2] == (byte)'I') && (fileData[3] == (byte)' '))
        {
            if (loadIconsName)
            {
                // NOTE: Always allocating RAYGUI_ICON_MAX_ICONS names slots
                guiIconsName = (sbyte**)NativeMemory.AllocZeroed(RAYGUI_ICON_MAX_ICONS, (nuint)sizeof(nint));

                for (int i = 0; i < iconCount; i++)
                {
                    guiIconsName[i] = (sbyte*)NativeMemory.AllocZeroed(RAYGUI_ICON_MAX_NAME_LENGTH, sizeof(byte));
                    Buffer.MemoryCopy(fileDataPtr, guiIconsName[i], RAYGUI_ICON_MAX_NAME_LENGTH, RAYGUI_ICON_MAX_NAME_LENGTH);
                    fileDataPtr += RAYGUI_ICON_MAX_NAME_LENGTH;
                }
            }
            else
            {
                // Skip icon name data if not required
                fileDataPtr += iconCount * RAYGUI_ICON_MAX_NAME_LENGTH;
            }

            int iconDataSize = iconCount * (iconSize * iconSize / 32) * sizeof(uint);

            // C: leaks the previous buffer, which is the static array on the first call. Ours is
            // always our own allocation, so it can be released.
            if (guiIconsPtr != null) NativeMemory.Free(guiIconsPtr);

            guiIconsPtr = (uint*)NativeMemory.AllocZeroed((nuint)iconDataSize, sizeof(byte));
            Buffer.MemoryCopy(fileDataPtr, guiIconsPtr, iconDataSize, iconDataSize);
        }

        return guiIconsName;
    }

    /// <summary>
    /// Releases the icon name ids returned by <see cref="GuiLoadIcons(sbyte*, bool)"/> or
    /// <see cref="GuiLoadIconsFromMemory(byte*, int, bool)"/>.
    /// </summary>
    /// <remarks>
    /// Not part of raygui, which leaves freeing the names to the caller. It exists because the
    /// names are allocated with the .NET unmanaged allocator, so they must be released with it.
    /// The <see cref="GuiLoadIcons(string, bool)"/> Managed overload calls this internally, so
    /// it never needs to be called for names obtained that way.
    /// </remarks>
    public static void GuiUnloadIconsName(sbyte** iconsName)
    {
        if (iconsName == null) return;

        for (int i = 0; i < RAYGUI_ICON_MAX_ICONS; i++)
        {
            if (iconsName[i] != null) NativeMemory.Free(iconsName[i]);
        }

        NativeMemory.Free(iconsName);
    }

    internal static int GuiIconTextCacheCount => guiIconTextCache.Count;

    private static void WriteIconMarker(Span<char> destination, int iconId)
    {
        destination[0] = '#';
        destination[1] = (char)('0' + (iconId / 100 % 10));
        destination[2] = (char)('0' + (iconId / 10 % 10));
        destination[3] = (char)('0' + (iconId % 10));
        destination[4] = '#';
    }

    private static void WriteIconMarker(sbyte* destination, int iconId)
    {
        destination[0] = (sbyte)'#';
        destination[1] = (sbyte)('0' + (iconId / 100 % 10));
        destination[2] = (sbyte)('0' + (iconId / 10 % 10));
        destination[3] = (sbyte)('0' + (iconId % 10));
        destination[4] = (sbyte)'#';
    }

    private static sbyte* guiIconTextBuffer;

    private static sbyte* guiIconTextIconBuffer;

    private static sbyte* GuiIconTextBuffer()
    {
        if (guiIconTextBuffer == null) guiIconTextBuffer = (sbyte*)NativeMemory.AllocZeroed(GuiIconTextBufferSize);
        return guiIconTextBuffer;
    }

    private static sbyte* GuiIconTextIconBuffer()
    {
        if (guiIconTextIconBuffer == null) guiIconTextIconBuffer = (sbyte*)NativeMemory.AllocZeroed(16);
        return guiIconTextIconBuffer;
    }
}
