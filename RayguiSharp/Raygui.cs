// Port of raygui.h 5.0: global state and Gui Setup Functions

using System;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using RayguiSharp.Internal;
using Raylib_cs;

namespace RayguiSharp;

/// <summary>
/// raygui, a simple and easy-to-use immediate mode gui library, ported to C#.
/// </summary>
/// <remarks>
/// Intended to be used with <c>using static RayguiSharp.Raygui;</c>.
/// </remarks>
public static unsafe partial class Raygui
{
    /// <summary>
    /// Major version of the ported raygui release.
    /// </summary>
    public const int RAYGUI_VERSION_MAJOR = 5;

    /// <summary>
    /// Minor version of the ported raygui release.
    /// </summary>
    public const int RAYGUI_VERSION_MINOR = 0;

    /// <summary>
    /// Patch version of the ported raygui release.
    /// </summary>
    public const int RAYGUI_VERSION_PATCH = 0;

    /// <summary>
    /// Version of the ported raygui release.
    /// </summary>
    public const string RAYGUI_VERSION = "5.0";

    /// <summary>
    /// Value of GuiListViewProperty.ScrollbarSide that puts the scroll bar on the left.
    /// </summary>
    public const int SCROLLBAR_LEFT_SIDE = 0;

    /// <summary>
    /// Value of GuiListViewProperty.ScrollbarSide that puts the scroll bar on the right.
    /// </summary>
    public const int SCROLLBAR_RIGHT_SIDE = 1;

    /// <summary>
    /// Size of icons in pixels, squared.
    /// </summary>
    public const int RAYGUI_ICON_SIZE = 16;

    /// <summary>
    /// Maximum number of icons.
    /// </summary>
    public const int RAYGUI_ICON_MAX_ICONS = 512;

    /// <summary>
    /// Maximum number of icons backed into the font atlas.
    /// </summary>
    public const int RAYGUI_ICON_MAX_FONT_BACKED = 257;

    /// <summary>
    /// Maximum length of an icon name id.
    /// </summary>
    public const int RAYGUI_ICON_MAX_NAME_LENGTH = 32;

    /// <summary>
    /// Padding between backed icons in the font atlas.
    /// </summary>
    public const int RAYGUI_ICON_FONT_ATLAS_PADDING = 1;

    /// <summary>
    /// Number of unsigned int elements that hold one icon's pixels.
    /// </summary>
    public const int RAYGUI_ICON_DATA_ELEMENTS = RAYGUI_ICON_SIZE * RAYGUI_ICON_SIZE / 32;

    private const int RAYGUI_MAX_CONTROLS = 16;

    private const int RAYGUI_MAX_PROPS_BASE = 16;

    private const int RAYGUI_MAX_PROPS_EXTENDED = 8;

    private static GuiState guiState = GuiState.Normal;

    private static bool guiLocked;

    // Internal, not private: a property list component reads it directly, the same access its
    // own C original has for free by being compiled into the same translation unit as this file.
    internal static float guiAlpha = 1.0f;

    private static bool guiTooltip;

    private static sbyte* guiTooltipPtr;

    // Not part of raygui: backs the Managed GuiSetTooltip(string?) overload. guiTooltipPtr is
    // read back later in the same frame by whichever control ends up focused, so (unlike the
    // Base overload, which stores the caller's own pointer as-is, matching C, where a literal
    // has static storage duration) the Managed overload needs a copy that outlives its own call;
    // a stackalloc scratch buffer would not. Grown on demand, never shrunk or freed, matching
    // guiTextSplitBuffer's own static-for-the-process-lifetime allocation.
    private static sbyte* guiTooltipBuffer;

    private static int guiTooltipBufferSize;

    /// <summary>
    /// Enables the gui global state.
    /// </summary>
    public static void GuiEnable()
    {
        if (guiState == GuiState.Disabled) guiState = GuiState.Normal;
    }

    /// <summary>
    /// Disables the gui global state.
    /// </summary>
    public static void GuiDisable()
    {
        if (guiState == GuiState.Normal) guiState = GuiState.Disabled;
    }

    /// <summary>
    /// Locks the gui global state so no input is processed.
    /// </summary>
    public static void GuiLock()
    {
        guiLocked = true;
    }

    /// <summary>
    /// Unlocks the gui global state.
    /// </summary>
    public static void GuiUnlock()
    {
        guiLocked = false;
    }

    /// <summary>
    /// Checks whether the gui is locked.
    /// </summary>
    /// <returns><c>true</c> while the gui is locked.</returns>
    public static bool GuiIsLocked()
    {
        return guiLocked;
    }

    /// <summary>
    /// Sets the gui controls transparency, clamped to the 0.0f to 1.0f range.
    /// </summary>
    public static void GuiSetAlpha(float alpha)
    {
        if (alpha < 0.0f) alpha = 0.0f;
        else if (alpha > 1.0f) alpha = 1.0f;

        guiAlpha = alpha;
    }

    /// <summary>
    /// Sets the gui global state, forcing it on every control until it is set back to normal.
    /// </summary>
    public static void GuiSetState(int state)
    {
        guiState = (GuiState)state;
    }

    /// <summary>
    /// Sets the gui global state, forcing it on every control until it is set back to normal.
    /// </summary>
    public static void GuiSetState(GuiState state)
    {
        GuiSetState((int)state);
    }

    /// <summary>
    /// Gets the gui global state.
    /// </summary>
    /// <returns>The current <see cref="GuiState"/>.</returns>
    public static GuiState GuiGetState()
    {
        return guiState;
    }

    /// <summary>
    /// Enables gui tooltips.
    /// </summary>
    public static void GuiEnableTooltip()
    {
        guiTooltip = true;
    }

    /// <summary>
    /// Disables gui tooltips.
    /// </summary>
    public static void GuiDisableTooltip()
    {
        guiTooltip = false;
    }

    /// <summary>
    /// Sets the tooltip string shown by the next focused control.
    /// </summary>
    /// <remarks>The string is not copied: it must outlive every frame it is shown in.</remarks>
    public static void GuiSetTooltip(sbyte* tooltip)
    {
        guiTooltipPtr = tooltip;
    }

    /// <summary>
    /// Sets the tooltip string shown by the next focused control.
    /// </summary>
    public static void GuiSetTooltip(string? tooltip)
    {
        if (tooltip == null)
        {
            guiTooltipPtr = null;
            return;
        }

        int byteCount = Encoding.UTF8.GetByteCount(tooltip);
        int required = byteCount + 1;

        if (required > guiTooltipBufferSize)
        {
            NativeMemory.Free(guiTooltipBuffer);
            guiTooltipBuffer = (sbyte*)NativeMemory.Alloc((nuint)required);
            guiTooltipBufferSize = required;
        }

        Span<byte> destination = new Span<byte>(guiTooltipBuffer, byteCount);
        Encoding.UTF8.GetBytes(tooltip, destination);
        guiTooltipBuffer[byteCount] = 0;

        guiTooltipPtr = guiTooltipBuffer;
    }

    // Draws the tooltip set by GuiSetTooltip under a focused control, if tooltips are enabled.
    private static void GuiTooltip(Rectangle controlRec)
    {
        if (guiLocked || !guiTooltip || (guiTooltipPtr == null) || guiControlExclusiveMode)
        {
            return;
        }

        Vector2 textSize = RaylibBackend.MeasureTextEx(
            guiFont,
            guiTooltipPtr,
            GuiGetStyle(0, (int)GuiDefaultProperty.TextSize),
            GuiGetStyle(0, (int)GuiDefaultProperty.TextSpacing));

        if ((controlRec.X + textSize.X + 16) > RaylibBackend.GetScreenWidth())
        {
            controlRec.X -= textSize.X + 16 - controlRec.Width;
        }

        GetTextLines(guiTooltipPtr, out int lineCount);

        if ((controlRec.Y + controlRec.Height + textSize.Y + 4 + (8 * lineCount)) > RaylibBackend.GetScreenHeight())
        {
            controlRec.Y -= controlRec.Height + textSize.Y + 4 + (8 * lineCount);
        }

        Rectangle tooltipBounds = new Rectangle(controlRec.X, controlRec.Y + controlRec.Height + 4, textSize.X + 16, textSize.Y + (8.0f * lineCount));

        GuiPanel(tooltipBounds, (sbyte*)null);

        int textPadding = GuiGetStyle((int)GuiControl.Label, (int)GuiControlProperty.TextPadding);
        int textAlignment = GuiGetStyle((int)GuiControl.Label, (int)GuiControlProperty.TextAlignment);
        GuiSetStyle((int)GuiControl.Label, (int)GuiControlProperty.TextPadding, 0);
        GuiSetStyle((int)GuiControl.Label, (int)GuiControlProperty.TextAlignment, (int)GuiTextAlignment.Center);
        GuiLabel(tooltipBounds, guiTooltipPtr);
        GuiSetStyle((int)GuiControl.Label, (int)GuiControlProperty.TextAlignment, textAlignment);
        GuiSetStyle((int)GuiControl.Label, (int)GuiControlProperty.TextPadding, textPadding);
    }
}
