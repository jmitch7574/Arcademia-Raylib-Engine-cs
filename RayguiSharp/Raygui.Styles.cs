// Not part of raygui.h: convenience shortcuts over the styles embedded from the pinned
// raygui/styles/ tree.

using System;
using System.IO;
using System.Reflection;

namespace RayguiSharp;

public static unsafe partial class Raygui
{
    /// <summary>
    /// Loads the embedded "Advance" style.
    /// </summary>
    /// <remarks>Requires an initialized window: the style's font is uploaded as a texture.</remarks>
    public static void GuiLoadStyleAdvance() => LoadEmbeddedStyle("advance");

    /// <summary>
    /// Loads the embedded "Amber" style.
    /// </summary>
    /// <remarks>Requires an initialized window: the style's font is uploaded as a texture.</remarks>
    public static void GuiLoadStyleAmber() => LoadEmbeddedStyle("amber");

    /// <summary>
    /// Loads the embedded "Ashes" style.
    /// </summary>
    /// <remarks>Requires an initialized window: the style's font is uploaded as a texture.</remarks>
    public static void GuiLoadStyleAshes() => LoadEmbeddedStyle("ashes");

    /// <summary>
    /// Loads the embedded "Bluish" style.
    /// </summary>
    /// <remarks>Requires an initialized window: the style's font is uploaded as a texture.</remarks>
    public static void GuiLoadStyleBluish() => LoadEmbeddedStyle("bluish");

    /// <summary>
    /// Loads the embedded "Brick" style.
    /// </summary>
    /// <remarks>Requires an initialized window: the style's font is uploaded as a texture.</remarks>
    public static void GuiLoadStyleBrick() => LoadEmbeddedStyle("brick");

    /// <summary>
    /// Loads the embedded "Candy" style.
    /// </summary>
    /// <remarks>Requires an initialized window: the style's font is uploaded as a texture.</remarks>
    public static void GuiLoadStyleCandy() => LoadEmbeddedStyle("candy");

    /// <summary>
    /// Loads the embedded "Cherry" style.
    /// </summary>
    /// <remarks>Requires an initialized window: the style's font is uploaded as a texture.</remarks>
    public static void GuiLoadStyleCherry() => LoadEmbeddedStyle("cherry");

    /// <summary>
    /// Loads the embedded "Cyber" style.
    /// </summary>
    /// <remarks>Requires an initialized window: the style's font is uploaded as a texture.</remarks>
    public static void GuiLoadStyleCyber() => LoadEmbeddedStyle("cyber");

    /// <summary>
    /// Loads the embedded "Dark" style.
    /// </summary>
    /// <remarks>Requires an initialized window: the style's font is uploaded as a texture.</remarks>
    public static void GuiLoadStyleDark() => LoadEmbeddedStyle("dark");

    /// <summary>
    /// Loads the embedded "Enefete" style.
    /// </summary>
    /// <remarks>Requires an initialized window: the style's font is uploaded as a texture.</remarks>
    public static void GuiLoadStyleEnefete() => LoadEmbeddedStyle("enefete");

    /// <summary>
    /// Loads the embedded "Genesis" style.
    /// </summary>
    /// <remarks>Requires an initialized window: the style's font is uploaded as a texture.</remarks>
    public static void GuiLoadStyleGenesis() => LoadEmbeddedStyle("genesis");

    /// <summary>
    /// Loads the embedded "Jungle" style.
    /// </summary>
    /// <remarks>Requires an initialized window: the style's font is uploaded as a texture.</remarks>
    public static void GuiLoadStyleJungle() => LoadEmbeddedStyle("jungle");

    /// <summary>
    /// Loads the embedded "Lavanda" style.
    /// </summary>
    /// <remarks>Requires an initialized window: the style's font is uploaded as a texture.</remarks>
    public static void GuiLoadStyleLavanda() => LoadEmbeddedStyle("lavanda");

    /// <summary>
    /// Loads the embedded "Pocket" style.
    /// </summary>
    /// <remarks>Requires an initialized window: the style's font is uploaded as a texture.</remarks>
    public static void GuiLoadStylePocket() => LoadEmbeddedStyle("pocket");

    /// <summary>
    /// Loads the embedded "RLTech" style.
    /// </summary>
    /// <remarks>Requires an initialized window: the style's font is uploaded as a texture.</remarks>
    public static void GuiLoadStyleRLTech() => LoadEmbeddedStyle("rltech");

    /// <summary>
    /// Loads the embedded "Sunny" style.
    /// </summary>
    /// <remarks>Requires an initialized window: the style's font is uploaded as a texture.</remarks>
    public static void GuiLoadStyleSunny() => LoadEmbeddedStyle("sunny");

    /// <summary>
    /// Loads the embedded "Terminal" style.
    /// </summary>
    /// <remarks>Requires an initialized window: the style's font is uploaded as a texture.</remarks>
    public static void GuiLoadStyleTerminal() => LoadEmbeddedStyle("terminal");

    /// <summary>
    /// Loads the embedded "Turbo" style.
    /// </summary>
    /// <remarks>Requires an initialized window: the style's font is uploaded as a texture.</remarks>
    public static void GuiLoadStyleTurbo() => LoadEmbeddedStyle("turbo");

    /// <summary>
    /// Loads the embedded "Wisteria" style.
    /// </summary>
    /// <remarks>Requires an initialized window: the style's font is uploaded as a texture.</remarks>
    public static void GuiLoadStyleWisteria() => LoadEmbeddedStyle("wisteria");

    private static void LoadEmbeddedStyle(string name)
    {
        string resourceName = $"RayguiSharp.Styles.{name}.rgs";
        using Stream? stream = typeof(Raygui).Assembly.GetManifestResourceStream(resourceName);

        if (stream == null)
        {
            throw new InvalidOperationException($"Embedded style resource '{resourceName}' not found.");
        }

        byte[] buffer = new byte[stream.Length];
        stream.ReadExactly(buffer);

        GuiLoadStyleFromMemory(buffer);
    }
}
