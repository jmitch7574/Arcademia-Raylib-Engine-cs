// Port of raygui.h 5.0: Gui Setup Functions Definition, style and font

using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using RayguiSharp.Internal;
using Raylib_cs;

namespace RayguiSharp;

public static unsafe partial class Raygui
{
    private static Font guiFont;

    // Gui font filename, can be loaded from .rgs (Version: >=600). Written by GuiLoadStyle and
    // GuiLoadStyleFromMemory; nothing in the pinned header ever reads it back.
    private static readonly byte[] guiFontName = new byte[32];

    private static readonly uint[] guiStyle = new uint[RAYGUI_MAX_CONTROLS * (RAYGUI_MAX_PROPS_BASE + RAYGUI_MAX_PROPS_EXTENDED)];

    private static bool guiStyleLoaded;

    /// <summary>
    /// Sets one style property value.
    /// </summary>
    public static void GuiSetStyle(int control, int property, int value)
    {
        if (!guiStyleLoaded) GuiLoadStyleDefault();
        guiStyle[(control * (RAYGUI_MAX_PROPS_BASE + RAYGUI_MAX_PROPS_EXTENDED)) + property] = (uint)value;

        // Default properties are propagated to all controls
        if ((control == 0) && (property < RAYGUI_MAX_PROPS_BASE))
        {
            for (int i = 1; i < RAYGUI_MAX_CONTROLS; i++)
            {
                guiStyle[(i * (RAYGUI_MAX_PROPS_BASE + RAYGUI_MAX_PROPS_EXTENDED)) + property] = (uint)value;
            }
        }
    }

    /// <summary>
    /// Sets one style property value, typed by the property enum of the control.
    /// </summary>
    public static void GuiSetStyle<TProperty>(GuiControl control, TProperty property, int value)
        where TProperty : unmanaged, Enum
    {
        Debug.Assert(Unsafe.SizeOf<TProperty>() == sizeof(int), "raygui style property enums are int sized.");
        GuiSetStyle((int)control, Unsafe.As<TProperty, int>(ref property), value);
    }

    /// <summary>
    /// Gets one style property value.
    /// </summary>
    /// <returns>The property value, which may encode a colour or an enum member.</returns>
    public static int GuiGetStyle(int control, int property)
    {
        if (!guiStyleLoaded) GuiLoadStyleDefault();
        return (int)guiStyle[(control * (RAYGUI_MAX_PROPS_BASE + RAYGUI_MAX_PROPS_EXTENDED)) + property];
    }

    /// <summary>
    /// Gets one style property value, typed by the property enum of the control.
    /// </summary>
    /// <returns>The property value, which may encode a colour or an enum member.</returns>
    public static int GuiGetStyle<TProperty>(GuiControl control, TProperty property)
        where TProperty : unmanaged, Enum
    {
        Debug.Assert(Unsafe.SizeOf<TProperty>() == sizeof(int), "raygui style property enums are int sized.");
        return GuiGetStyle((int)control, Unsafe.As<TProperty, int>(ref property));
    }

    /// <summary>
    /// Sets the custom gui font.
    /// </summary>
    /// <remarks>Loading and unloading the font is the caller's responsibility.</remarks>
    public static void GuiSetFont(Font font)
    {
        if (font.Texture.Id > 0)
        {
            // NOTE: If a font is tried to be set but default style has not been lazily loaded first,
            // it will be overwritten, so default style loading needs to be forced first
            if (!guiStyleLoaded) GuiLoadStyleDefault();

            guiFont = font;
        }
    }

    /// <summary>
    /// Gets the custom gui font.
    /// </summary>
    /// <returns>The font currently used by every control.</returns>
    public static Font GuiGetFont()
    {
        return guiFont;
    }

    /// <summary>
    /// Loads the default style over the global style.
    /// </summary>
    /// <remarks>An initialized window is required: the default font lives on the GPU.</remarks>
    public static void GuiLoadStyleDefault()
    {
        // Setting this flag first to avoid cyclic function calls
        // when calling GuiSetStyle() and GuiGetStyle()
        guiStyleLoaded = true;

        // Initialize default LIGHT style property values
        // WARNING: Default value are applied to all controls on set but
        // they can be overwritten later on for every custom control
        GuiSetStyle(0, (int)GuiControlProperty.BorderColorNormal, unchecked((int)0x838383ff));
        GuiSetStyle(0, (int)GuiControlProperty.BaseColorNormal, unchecked((int)0xc9c9c9ff));
        GuiSetStyle(0, (int)GuiControlProperty.TextColorNormal, unchecked((int)0x686868ff));
        GuiSetStyle(0, (int)GuiControlProperty.BorderColorFocused, unchecked((int)0x5bb2d9ff));
        GuiSetStyle(0, (int)GuiControlProperty.BaseColorFocused, unchecked((int)0xc9effeff));
        GuiSetStyle(0, (int)GuiControlProperty.TextColorFocused, unchecked((int)0x6c9bbcff));
        GuiSetStyle(0, (int)GuiControlProperty.BorderColorPressed, unchecked((int)0x0492c7ff));
        GuiSetStyle(0, (int)GuiControlProperty.BaseColorPressed, unchecked((int)0x97e8ffff));
        GuiSetStyle(0, (int)GuiControlProperty.TextColorPressed, unchecked((int)0x368bafff));
        GuiSetStyle(0, (int)GuiControlProperty.BorderColorDisabled, unchecked((int)0xb5c1c2ff));
        GuiSetStyle(0, (int)GuiControlProperty.BaseColorDisabled, unchecked((int)0xe6e9e9ff));
        GuiSetStyle(0, (int)GuiControlProperty.TextColorDisabled, unchecked((int)0xaeb7b8ff));
        GuiSetStyle(0, (int)GuiControlProperty.BorderWidth, 1);
        GuiSetStyle(0, (int)GuiControlProperty.TextPadding, 0);
        GuiSetStyle(0, (int)GuiControlProperty.TextAlignment, (int)GuiTextAlignment.Center);

        // Initialize default extended property values
        // NOTE: By default, extended property values are initialized to 0
        GuiSetStyle(0, (int)GuiDefaultProperty.TextSize, 10);
        GuiSetStyle(0, (int)GuiDefaultProperty.TextSpacing, 1);
        GuiSetStyle(0, (int)GuiDefaultProperty.LineColor, unchecked((int)0x90abb5ff));
        GuiSetStyle(0, (int)GuiDefaultProperty.BackgroundColor, unchecked((int)0xf5f5f5ff));
        GuiSetStyle(0, (int)GuiDefaultProperty.TextLineSpacing, 12);
        GuiSetStyle(0, (int)GuiDefaultProperty.TextAlignmentVertical, (int)GuiTextAlignmentVertical.Middle);

        // Initialize control-specific property values
        // NOTE: Those properties are in default list but require specific values by control type
        GuiSetStyle((int)GuiControl.Label, (int)GuiControlProperty.TextAlignment, (int)GuiTextAlignment.Left);
        GuiSetStyle((int)GuiControl.Button, (int)GuiControlProperty.BorderWidth, 2);
        GuiSetStyle((int)GuiControl.Slider, (int)GuiControlProperty.TextPadding, 4);
        GuiSetStyle((int)GuiControl.ProgressBar, (int)GuiControlProperty.TextPadding, 4);
        GuiSetStyle((int)GuiControl.CheckBox, (int)GuiControlProperty.TextPadding, 4);
        GuiSetStyle((int)GuiControl.CheckBox, (int)GuiControlProperty.TextAlignment, (int)GuiTextAlignment.Right);
        GuiSetStyle((int)GuiControl.DropdownBox, (int)GuiControlProperty.TextPadding, 0);
        GuiSetStyle((int)GuiControl.DropdownBox, (int)GuiControlProperty.TextAlignment, (int)GuiTextAlignment.Center);
        GuiSetStyle((int)GuiControl.TextBox, (int)GuiControlProperty.TextPadding, 4);
        GuiSetStyle((int)GuiControl.TextBox, (int)GuiControlProperty.TextAlignment, (int)GuiTextAlignment.Left);
        GuiSetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.TextPadding, 0);
        GuiSetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.TextAlignment, (int)GuiTextAlignment.Left);
        GuiSetStyle((int)GuiControl.StatusBar, (int)GuiControlProperty.TextPadding, 8);
        GuiSetStyle((int)GuiControl.StatusBar, (int)GuiControlProperty.TextAlignment, (int)GuiTextAlignment.Left);
        GuiSetStyle((int)GuiControl.TabBar, (int)GuiTabBarProperty.ItemsWidth, 160);

        // Initialize extended property values
        // NOTE: By default, extended property values are initialized to 0
        GuiSetStyle((int)GuiControl.Toggle, (int)GuiToggleProperty.Padding, 2);
        GuiSetStyle((int)GuiControl.Slider, (int)GuiSliderProperty.Width, 16);
        GuiSetStyle((int)GuiControl.Slider, (int)GuiSliderProperty.Padding, 1);
        GuiSetStyle((int)GuiControl.ProgressBar, (int)GuiProgressBarProperty.Padding, 1);
        GuiSetStyle((int)GuiControl.CheckBox, (int)GuiCheckBoxProperty.CheckPadding, 1);
        GuiSetStyle((int)GuiControl.ComboBox, (int)GuiComboBoxProperty.Width, 32);
        GuiSetStyle((int)GuiControl.ComboBox, (int)GuiComboBoxProperty.Spacing, 2);
        GuiSetStyle((int)GuiControl.DropdownBox, (int)GuiDropdownBoxProperty.ArrowPadding, 16);
        GuiSetStyle((int)GuiControl.DropdownBox, (int)GuiDropdownBoxProperty.DropdownItemsSpacing, 2);
        GuiSetStyle((int)GuiControl.ValueBox, (int)GuiValueBoxProperty.Width, 24);
        GuiSetStyle((int)GuiControl.ValueBox, (int)GuiValueBoxProperty.Spacing, 2);
        GuiSetStyle((int)GuiControl.ScrollBar, (int)GuiControlProperty.BorderWidth, 0);
        GuiSetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ArrowsVisible, 0);
        GuiSetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ArrowsSize, 6);
        GuiSetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ScrollSliderPadding, 0);
        GuiSetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ScrollSliderSize, 16);
        GuiSetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ScrollPadding, 0);
        GuiSetStyle((int)GuiControl.ScrollBar, (int)GuiScrollBarProperty.ScrollSpeed, 12);
        GuiSetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ListItemsHeight, 28);
        GuiSetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ListItemsSpacing, 2);
        GuiSetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ListItemsBorderWidth, 1);
        GuiSetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ScrollbarWidth, 12);
        GuiSetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ScrollbarSide, SCROLLBAR_RIGHT_SIDE);
        GuiSetStyle((int)GuiControl.ColorPicker, (int)GuiColorPickerProperty.ColorSelectorSize, 8);
        GuiSetStyle((int)GuiControl.ColorPicker, (int)GuiColorPickerProperty.HuebarWidth, 16);
        GuiSetStyle((int)GuiControl.ColorPicker, (int)GuiColorPickerProperty.HuebarPadding, 8);
        GuiSetStyle((int)GuiControl.ColorPicker, (int)GuiColorPickerProperty.HuebarSelectorHeight, 8);
        GuiSetStyle((int)GuiControl.ColorPicker, (int)GuiColorPickerProperty.HuebarSelectorOverflow, 2);

        if (guiFont.Texture.Id != RaylibBackend.GetFontDefault().Texture.Id)
        {
            // C: raygui unloads the texture then frees recs and glyphs with RAYGUI_FREE. Freeing
            // memory raylib allocated would cross the CRT boundary here, so the whole sequence is
            // one native UnloadFont call instead.
            RaylibBackend.UnloadFont(guiFont);

            // Setup default raylib font
            guiFont = RaylibBackend.GetFontDefault();

            // NOTE: Default raylib font character 95 is a white square
            Rectangle whiteChar = guiFont.Recs[95];

            // NOTE: Setting up a 1px padding on char rectangle to avoid pixel bleeding on MSAA filtering
            RaylibBackend.SetShapesTexture(guiFont.Texture, new Rectangle
            {
                X = whiteChar.X + 1,
                Y = whiteChar.Y + 1,
                Width = whiteChar.Width - 2,
                Height = whiteChar.Height - 2
            });
        }
    }

    /// <summary>
    /// Loads a style file (.rgs) over the global style.
    /// </summary>
    /// <remarks>
    /// By default a binary file is expected; that file could contain a custom font, in which
    /// case the custom font image atlas is GRAY+ALPHA and its pixel data can be DEFLATE
    /// compressed. Style and icon loading are not zero-allocation: this is a one-time cost, not
    /// a per-frame one.
    /// </remarks>
    public static void GuiLoadStyle(sbyte* fileName)
    {
        bool tryBinary = false;
        if (!guiStyleLoaded) GuiLoadStyleDefault();

        string path = Encoding.UTF8.GetString((byte*)fileName, Length(fileName));

        // Try reading the file as text file first
        if (File.Exists(path))
        {
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);

            if ((lines.Length > 0) && (lines[0].Length > 0) && (lines[0][0] == '#'))
            {
                int controlId = 0;
                int propertyId = 0;
                uint propertyValue = 0;
                int version = 0;

                foreach (string buffer in lines)
                {
                    if (buffer.Length == 0) continue;

                    switch (buffer[0])
                    {
                        case 'v':
                            {
                                // sscanf(buffer, "v %d", &version);
                                string[] tokens = buffer.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                                if ((tokens.Length > 1) && int.TryParse(tokens[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedVersion))
                                {
                                    version = parsedVersion;
                                }
                            }

                            // raygui.h:4642-4653 has no break after case 'v': falls into case 'p' on
                            // purpose (a real upstream bug), so a "v" line also calls GuiSetStyle with
                            // whatever controlId/propertyId/propertyValue currently hold. Kept as-is,
                            // matching the pinned header exactly.
                            goto case 'p';
                        case 'p':
                            {
                                // Style property: p <control_id> <property_id> <property_value> <property_name>
                                // sscanf(buffer, "p %d %d 0x%x", &controlId, &propertyId, &propertyValue);
                                // A failed sscanf match (buffer[0] != 'p', reached via the "v" fallthrough
                                // above) leaves controlId/propertyId/propertyValue untouched, exactly like
                                // C's sscanf leaves unmatched output arguments alone.
                                if (buffer[0] == 'p')
                                {
                                    string[] tokens = buffer.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                                    if ((tokens.Length > 3)
                                        && int.TryParse(tokens[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedControlId)
                                        && int.TryParse(tokens[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedPropertyId)
                                        && tokens[3].StartsWith("0x", StringComparison.Ordinal)
                                        && uint.TryParse(tokens[3].AsSpan(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint parsedPropertyValue))
                                    {
                                        controlId = parsedControlId;
                                        propertyId = parsedPropertyId;
                                        propertyValue = parsedPropertyValue;
                                    }
                                }

                                GuiSetStyle(controlId, propertyId, (int)propertyValue);
                            }

                            break;
                        case 'f':
                            // Style font: f <gen_font_size> <font_file> <charmap_file>
                            LoadStyleTextFont(fileName, buffer, version);
                            break;
                        default:
                            break;
                    }
                }
            }
            else
            {
                tryBinary = true;
            }
        }

        if (tryBinary)
        {
            byte[] fileData = File.ReadAllBytes(path);

            if (fileData.Length > 0)
            {
                fixed (byte* pointer = fileData)
                {
                    GuiLoadStyleFromMemory(pointer, fileData.Length);
                }
            }
        }
    }

    /// <summary>
    /// Loads a style file (.rgs) over the global style.
    /// </summary>
    public static void GuiLoadStyle(string fileName)
    {
        Span<byte> scratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text utf8 = new Utf8Text(fileName, scratch);

        try
        {
            fixed (byte* pointer = utf8.Bytes)
            {
                GuiLoadStyle((sbyte*)pointer);
            }
        }
        finally
        {
            utf8.Dispose();
        }
    }

    // raygui.h:4654-4702's "f" line, factored out for readability: not itself a raygui function,
    // so it carries no XML docs.
    private static void LoadStyleTextFont(sbyte* fileName, string buffer, int version)
    {
        // sscanf(buffer, "f %d %31s %31[^\r\n]s", ...); the two tokens after the size swap order
        // depending on version (raygui.h:4662-4663).
        string[] parts = buffer.Split((char[]?)null, 4, StringSplitOptions.RemoveEmptyEntries);

        int fontSize = (parts.Length > 1) && int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedFontSize) ? parsedFontSize : 0;
        string secondToken = parts.Length > 2 ? Truncate(parts[2], 31) : string.Empty;
        string thirdToken = parts.Length > 3 ? Truncate(parts[3], 31) : string.Empty;

        string fontFileName = version >= 600 ? secondToken : thirdToken;
        string charmapFileName = version >= 600 ? thirdToken : secondToken;

        // GLOBAL: Copy font file name into guiFontName
        Array.Clear(guiFontName);
        Encoding.UTF8.GetBytes(Truncate(fontFileName, 31), guiFontName);

        Font font = default;
        int* codepoints = null;
        int codepointCount = 0;

        if ((charmapFileName.Length > 0) && (charmapFileName[0] != '0'))
        {
            // Load text data from file
            // NOTE: Expected an UTF-8 array of codepoints, no separation
            sbyte* charmapPath = FormatDirectoryPath(fileName, charmapFileName);
            sbyte* textData = RaylibBackend.LoadFileText(charmapPath);
            codepoints = RaylibBackend.LoadCodepoints(textData, &codepointCount);
            RaylibBackend.UnloadFileText(textData);
        }

        if (fontFileName.Length > 0)
        {
            // In case a font is already loaded and it is not default internal font, unload it
            if (font.Texture.Id != RaylibBackend.GetFontDefault().Texture.Id) RaylibBackend.UnloadTexture(font.Texture);

            sbyte* fontPath = FormatDirectoryPath(fileName, fontFileName);
            font = codepointCount > 0
                ? RaylibBackend.LoadFontEx(fontPath, fontSize, codepoints, codepointCount)
                : RaylibBackend.LoadFontEx(fontPath, fontSize, null, 0); // Default to 95 standard codepoints
        }

        // If font texture not properly loaded, revert to default font and size/spacing
        if (font.Texture.Id == 0)
        {
            font = RaylibBackend.GetFontDefault();
            GuiSetStyle(0, (int)GuiDefaultProperty.TextSize, 10);
            GuiSetStyle(0, (int)GuiDefaultProperty.TextSpacing, 1);
        }

        RaylibBackend.UnloadCodepoints(codepoints);

        if ((font.Texture.Id > 0) && (font.GlyphCount > 0)) GuiSetFont(font);
    }

    private static string Truncate(string value, int maxLength)
    {
        return value.Length > maxLength ? value.Substring(0, maxLength) : value;
    }

    // TextFormat("%s/%s", GetDirectoryPath(fileName), relativeFileName), raygui.h:4676, 4686 and
    // 4687. Returns a pointer into a thread-local, call-reused buffer, like raylib's own
    // TextFormat; the caller uses it immediately and never retains it.
    private static sbyte* FormatDirectoryPath(sbyte* fileName, string relativeFileName)
    {
        if (formatDirectoryPathBuffer == null) formatDirectoryPathBuffer = (byte*)NativeMemory.AllocZeroed(Utf8Format.MaxTextBufferLength);

        sbyte* directory = RaylibBackend.GetDirectoryPath(fileName);
        int directoryLength = Length(directory);

        Span<byte> relativeBytes = stackalloc byte[Utf8Format.MaxTextBufferLength];
        int relativeLength = Encoding.UTF8.GetBytes(relativeFileName, relativeBytes);

        Utf8Format.FormatPathPair(new Span<byte>(formatDirectoryPathBuffer, Utf8Format.MaxTextBufferLength), new ReadOnlySpan<byte>(directory, directoryLength), relativeBytes.Slice(0, relativeLength));

        return (sbyte*)formatDirectoryPathBuffer;
    }

    private static byte* formatDirectoryPathBuffer;

    /// <summary>
    /// Loads a style from memory (binary only).
    /// </summary>
    /// <remarks>
    /// <paramref name="dataSize"/> is unused: raygui.h:4744 never reads it in the function body
    /// (the format is self-describing via its own property count and font data size fields).
    /// Style and icon loading are not zero-allocation: this is a one-time cost, not a per-frame
    /// one.
    /// </remarks>
    public static void GuiLoadStyleFromMemory(byte* fileData, int dataSize)
    {
        // Style File Structure (.rgs)
        // ------------------------------------------------------
        // Offset  | Size    | Type       | Description
        // ------------------------------------------------------
        // 0       | 4       | char       | Signature: "rGS "
        // 4       | 2       | short      | Version: 200, 400, 600
        // 6       | 2       | short      | reserved
        // 8       | 4       | int        | Num properties (only changed ones from default style)

        byte* fileDataPtr = fileData;

        bool signatureMatches = (fileDataPtr[0] == (byte)'r') && (fileDataPtr[1] == (byte)'G') && (fileDataPtr[2] == (byte)'S') && (fileDataPtr[3] == (byte)' ');
        short version = *(short*)(fileDataPtr + 4);
        int propertyCount = *(int*)(fileDataPtr + 8);
        fileDataPtr += 12;

        if (signatureMatches)
        {
            for (int i = 0; i < propertyCount; i++)
            {
                short controlId = *(short*)fileDataPtr;
                short propertyId = *(short*)(fileDataPtr + 2);
                uint propertyValue = *(uint*)(fileDataPtr + 4);
                fileDataPtr += 8;

                if (controlId == 0)
                {
                    // If a DEFAULT property is loaded, it is propagated to all controls
                    // NOTE: All DEFAULT properties should be defined first in the file
                    GuiSetStyle(0, propertyId, (int)propertyValue);

                    if (propertyId < RAYGUI_MAX_PROPS_BASE)
                    {
                        for (int j = 1; j < RAYGUI_MAX_CONTROLS; j++) GuiSetStyle(j, propertyId, (int)propertyValue);
                    }
                }
                else
                {
                    GuiSetStyle(controlId, propertyId, (int)propertyValue);
                }
            }

            // Load custom font if available
            // NOTE: Font texture loading requires raylib
            int fontDataSize = *(int*)fileDataPtr;
            fileDataPtr += 4;

            if (fontDataSize > 0)
            {
                Font font = default;
                // fontType (0-Normal, 1-SDF) is read but never used, exactly like raygui.h:4870-4883.

                // WARNING: Version 600 adds 32 bytes for the font filename (with extension)
                if (version >= 600)
                {
                    // GLOBAL: Copy font file name into guiFontName
                    new ReadOnlySpan<byte>(fileDataPtr, 32).CopyTo(guiFontName);
                    fileDataPtr += 32;
                }
                else
                {
                    Array.Clear(guiFontName);
                }

                font.BaseSize = *(int*)fileDataPtr;
                font.GlyphCount = *(int*)(fileDataPtr + 4);
                fileDataPtr += 12; // baseSize, glyphCount, fontType (unused)

                // Load font white rectangle
                Rectangle fontWhiteRec = *(Rectangle*)fileDataPtr;
                fileDataPtr += 16;

                // Load font image parameters
                int fontImageUncompSize = *(int*)fileDataPtr;
                int fontImageCompSize = *(int*)(fileDataPtr + 4);
                fileDataPtr += 8;

                Image imFont = default;
                imFont.Mipmaps = 1;
                imFont.Width = *(int*)fileDataPtr;
                imFont.Height = *(int*)(fileDataPtr + 4);
                imFont.Format = *(PixelFormat*)(fileDataPtr + 8);
                fileDataPtr += 12;

                if ((fontImageCompSize > 0) && (fontImageCompSize != fontImageUncompSize))
                {
                    // Compressed font atlas image data (DEFLATE): DecompressData needs a buffer
                    // from raylib's own allocator (MemAlloc/MemFree, not NativeMemory), since it
                    // is raylib's DecompressData reading it, not managed code.
                    byte* compData = (byte*)RaylibBackend.MemAlloc((uint)fontImageCompSize);
                    new ReadOnlySpan<byte>(fileDataPtr, fontImageCompSize).CopyTo(new Span<byte>(compData, fontImageCompSize));
                    fileDataPtr += fontImageCompSize;

                    int dataUncompSize = 0;
                    imFont.Data = RaylibBackend.DecompressData(compData, fontImageCompSize, &dataUncompSize);

                    // Security check, dataUncompSize must match the provided fontImageUncompSize
                    Debug.Assert(dataUncompSize == fontImageUncompSize, "Uncompressed font atlas image data could be corrupted");

                    RaylibBackend.MemFree(compData);
                }
                else
                {
                    // Font atlas image data is not compressed
                    imFont.Data = RaylibBackend.MemAlloc((uint)fontImageUncompSize);
                    new ReadOnlySpan<byte>(fileDataPtr, fontImageUncompSize).CopyTo(new Span<byte>(imFont.Data, fontImageUncompSize));
                    fileDataPtr += fontImageUncompSize;
                }

                // Load font recs data (glyphs position and size in the image atlas)
                int recsDataSize = font.GlyphCount * sizeof(Rectangle);
                int recsDataCompressedSize = 0;

                // WARNING: Version 400 adds the compression size parameter
                if (version >= 400)
                {
                    // RGS files version 400 support compressed recs data
                    recsDataCompressedSize = *(int*)fileDataPtr;
                    fileDataPtr += sizeof(int);
                }

                font.Recs = (Rectangle*)RaylibBackend.MemAlloc((uint)recsDataSize);

                if ((recsDataCompressedSize > 0) && (recsDataCompressedSize != recsDataSize))
                {
                    // Recs data is compressed, uncompress it
                    byte* recsDataCompressed = (byte*)RaylibBackend.MemAlloc((uint)recsDataCompressedSize);
                    new ReadOnlySpan<byte>(fileDataPtr, recsDataCompressedSize).CopyTo(new Span<byte>(recsDataCompressed, recsDataCompressedSize));
                    fileDataPtr += recsDataCompressedSize;

                    int recsDataUncompSize = 0;
                    byte* recsDataUncompressed = RaylibBackend.DecompressData(recsDataCompressed, recsDataCompressedSize, &recsDataUncompSize);

                    // Security check, data uncompressed size must match the expected original data size
                    Debug.Assert(recsDataUncompSize == recsDataSize, "Uncompressed font recs data could be corrupted");

                    new ReadOnlySpan<byte>(recsDataUncompressed, recsDataSize).CopyTo(new Span<byte>(font.Recs, recsDataSize));

                    RaylibBackend.MemFree(recsDataCompressed);
                    RaylibBackend.MemFree(recsDataUncompressed);
                }
                else
                {
                    // Recs data is uncompressed
                    for (int i = 0; i < font.GlyphCount; i++)
                    {
                        font.Recs[i] = *(Rectangle*)fileDataPtr;
                        fileDataPtr += sizeof(Rectangle);
                    }
                }

                // Load font glyphs info data
                int glyphsDataSize = font.GlyphCount * 16; // 16 bytes data per glyph
                int glyphsDataCompressedSize = 0;

                // WARNING: Version 400 adds the compression size parameter
                if (version >= 400)
                {
                    // RGS files version 400 support compressed glyphs data
                    glyphsDataCompressedSize = *(int*)fileDataPtr;
                    fileDataPtr += sizeof(int);
                }

                // Allocate required glyphs space to fill with data
                font.Glyphs = (GlyphInfo*)RaylibBackend.MemAlloc((uint)(font.GlyphCount * sizeof(GlyphInfo)));
                NativeMemory.Clear(font.Glyphs, (nuint)(font.GlyphCount * sizeof(GlyphInfo)));

                if ((glyphsDataCompressedSize > 0) && (glyphsDataCompressedSize != glyphsDataSize))
                {
                    // Glyphs data is compressed, uncompress it
                    byte* glyphsDataCompressed = (byte*)RaylibBackend.MemAlloc((uint)glyphsDataCompressedSize);
                    new ReadOnlySpan<byte>(fileDataPtr, glyphsDataCompressedSize).CopyTo(new Span<byte>(glyphsDataCompressed, glyphsDataCompressedSize));
                    fileDataPtr += glyphsDataCompressedSize;

                    int glyphsDataUncompSize = 0;
                    byte* glyphsDataUncomp = RaylibBackend.DecompressData(glyphsDataCompressed, glyphsDataCompressedSize, &glyphsDataUncompSize);

                    // Security check, data uncompressed size must match the expected original data size
                    Debug.Assert(glyphsDataUncompSize == glyphsDataSize, "Uncompressed font glyphs data could be corrupted");

                    byte* glyphsDataUncompPtr = glyphsDataUncomp;

                    for (int i = 0; i < font.GlyphCount; i++)
                    {
                        font.Glyphs[i].Value = *(int*)glyphsDataUncompPtr;
                        font.Glyphs[i].OffsetX = *(int*)(glyphsDataUncompPtr + 4);
                        font.Glyphs[i].OffsetY = *(int*)(glyphsDataUncompPtr + 8);
                        font.Glyphs[i].AdvanceX = *(int*)(glyphsDataUncompPtr + 12);
                        glyphsDataUncompPtr += 16;
                    }

                    RaylibBackend.MemFree(glyphsDataCompressed);
                    RaylibBackend.MemFree(glyphsDataUncomp);
                }
                else
                {
                    // Glyphs data is uncompressed
                    for (int i = 0; i < font.GlyphCount; i++)
                    {
                        font.Glyphs[i].Value = *(int*)fileDataPtr;
                        font.Glyphs[i].OffsetX = *(int*)(fileDataPtr + 4);
                        font.Glyphs[i].OffsetY = *(int*)(fileDataPtr + 8);
                        font.Glyphs[i].AdvanceX = *(int*)(fileDataPtr + 12);
                        fileDataPtr += 16;
                    }
                }

                // raygui.h:5023-5028 bakes raygui's icons into the font atlas, but only when
                // RAYGUI_FONT_ICONS_BAKING is defined; the pinned header never defines it and
                // nothing in this project does either, so that branch is dead code and is not
                // ported.

                // Load texture from image
                if (font.Texture.Id != RaylibBackend.GetFontDefault().Texture.Id) RaylibBackend.UnloadTexture(font.Texture);
                font.Texture = RaylibBackend.LoadTextureFromImage(imFont);

                // Fallback to default raylib texture if font texture loading fails
                if (font.Texture.Id != 0)
                {
                    // Set font texture source rectangle to be used as white texture to draw shapes
                    // NOTE: It makes possible to draw shapes and text (full UI) in a single draw call
                    if ((fontWhiteRec.X > 0) && (fontWhiteRec.Y > 0) && (fontWhiteRec.Width > 0) && (fontWhiteRec.Height > 0))
                    {
                        RaylibBackend.SetShapesTexture(font.Texture, fontWhiteRec);
                    }
                }
                else
                {
                    font = RaylibBackend.GetFontDefault();
                }

                GuiSetFont(font);

                RaylibBackend.MemFree(imFont.Data);
            }
        }
    }

    /// <summary>
    /// Loads a style from memory (binary only).
    /// </summary>
    public static void GuiLoadStyleFromMemory(ReadOnlySpan<byte> fileData)
    {
        fixed (byte* pointer = fileData)
        {
            GuiLoadStyleFromMemory(pointer, fileData.Length);
        }
    }
}
