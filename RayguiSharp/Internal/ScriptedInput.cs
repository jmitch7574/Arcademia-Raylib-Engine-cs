#if RAYGUISHARP_SCRIPTED_INPUT

using System.Numerics;

namespace RayguiSharp.Internal;

/// <remarks>
/// The managed half of the scripted input seam. It mirrors <c>Harness/C/input_seam.h</c>: the
/// harness pushes one frame of events, then every input read that raygui performs comes from
/// here instead of Raylib-cs. Compiled only into the harness copy of the library, so release
/// builds contain none of it.
/// </remarks>
internal static class ScriptedInput
{
    /// <remarks>
    /// raygui itself calls no raylib time function, so this fixed step is the harness's frame
    /// duration rather than something the seam has to intercept.
    /// </remarks>
    internal const float FrameTime = 1.0f / 60.0f;

    private const int MaxKeys = 512;

    private const int MaxButtons = 8;

    private const int MaxChars = 64;

    private static readonly bool[] keyDown = new bool[MaxKeys];

    private static readonly bool[] keyDownPrevious = new bool[MaxKeys];

    private static readonly bool[] buttonDown = new bool[MaxButtons];

    private static readonly bool[] buttonDownPrevious = new bool[MaxButtons];

    private static readonly int[] chars = new int[MaxChars];

    private static int charCount;

    private static int charCursor;

    private static float mouseX;

    private static float mouseY;

    private static float wheelDelta;

    /// <remarks>
    /// Snapshots the previous frame, which is what makes pressed and released edges match raylib,
    /// and clears the per-frame wheel and character queue.
    /// </remarks>
    internal static void BeginFrame()
    {
        keyDown.CopyTo(keyDownPrevious, 0);
        buttonDown.CopyTo(buttonDownPrevious, 0);

        wheelDelta = 0.0f;
        charCount = 0;
        charCursor = 0;
    }

    internal static void Reset()
    {
        System.Array.Clear(keyDown);
        System.Array.Clear(keyDownPrevious);
        System.Array.Clear(buttonDown);
        System.Array.Clear(buttonDownPrevious);

        charCount = 0;
        charCursor = 0;
        mouseX = 0.0f;
        mouseY = 0.0f;
        wheelDelta = 0.0f;
    }

    internal static void SetMouse(int x, int y)
    {
        mouseX = x;
        mouseY = y;
    }

    internal static void SetButton(int button, bool down)
    {
        if ((button >= 0) && (button < MaxButtons))
        {
            buttonDown[button] = down;
        }
    }

    internal static void SetKey(int key, bool down)
    {
        if ((key >= 0) && (key < MaxKeys))
        {
            keyDown[key] = down;
        }
    }

    internal static void EnqueueChar(int codepoint)
    {
        if (charCount < MaxChars)
        {
            chars[charCount++] = codepoint;
        }
    }

    internal static void SetWheel(float delta)
    {
        wheelDelta = delta;
    }

    internal static Vector2 PointerPosition => new Vector2(mouseX, mouseY);

    internal static float ScrollDelta => wheelDelta;

    internal static bool IsButtonDown(int button)
    {
        return (button >= 0) && (button < MaxButtons) && buttonDown[button];
    }

    internal static bool IsButtonPressed(int button)
    {
        return (button >= 0) && (button < MaxButtons) && buttonDown[button] && !buttonDownPrevious[button];
    }

    internal static bool IsButtonReleased(int button)
    {
        return (button >= 0) && (button < MaxButtons) && !buttonDown[button] && buttonDownPrevious[button];
    }

    internal static bool IsKeyDown(int key)
    {
        return (key >= 0) && (key < MaxKeys) && keyDown[key];
    }

    internal static bool IsKeyPressed(int key)
    {
        return (key >= 0) && (key < MaxKeys) && keyDown[key] && !keyDownPrevious[key];
    }

    /// <remarks>
    /// One codepoint per call and 0 once drained, exactly like raylib's <c>GetCharPressed()</c>.
    /// </remarks>
    internal static int NextChar()
    {
        return charCursor >= charCount ? 0 : chars[charCursor++];
    }
}

#endif
