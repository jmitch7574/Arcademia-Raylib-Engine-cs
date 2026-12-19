using System.Numerics;
using System.Runtime.CompilerServices;
using Raylib_cs;

namespace RayguiSharp.Internal;

/// <remarks>
/// The C# form of raygui's input customization macros (raygui.h:398-449), which is where gate 4
/// swaps real input for a script. Every read goes through <see cref="RaylibBackend"/>.
/// </remarks>
internal static class GuiInput
{
    internal static Vector2 PointerPosition
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => RaylibBackend.GetMousePosition();
    }

    internal static bool ButtonDown
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => RaylibBackend.IsMouseButtonDown((int)MouseButton.Left)
            || RaylibBackend.IsGamepadButtonDown(0, (int)GamepadButton.RightFaceDown);
    }

    internal static bool ButtonDownAlt
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => RaylibBackend.IsMouseButtonDown((int)MouseButton.Right)
            || RaylibBackend.IsGamepadButtonDown(0, (int)GamepadButton.RightFaceRight);
    }

    internal static bool ButtonPressed
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => RaylibBackend.IsMouseButtonPressed((int)MouseButton.Left)
            || RaylibBackend.IsGamepadButtonPressed(0, (int)GamepadButton.RightFaceDown);
    }

    internal static bool ButtonPressedMid
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => RaylibBackend.IsMouseButtonPressed((int)MouseButton.Middle)
            || RaylibBackend.IsGamepadButtonPressed(0, (int)GamepadButton.RightFaceUp);
    }

    internal static bool ButtonReleased
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => RaylibBackend.IsMouseButtonReleased((int)MouseButton.Left)
            || RaylibBackend.IsGamepadButtonReleased(0, (int)GamepadButton.RightFaceDown);
    }

    internal static float ScrollDelta
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => RaylibBackend.GetMouseWheelMove()
            + (RaylibBackend.GetGamepadAxisMovement(0, (int)GamepadAxis.RightTrigger) + 1)
            - (RaylibBackend.GetGamepadAxisMovement(0, (int)GamepadAxis.LeftTrigger) + 1);
    }

    internal static int InputKey
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => RaylibBackend.GetCharPressed();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool KeyDown(int key) => RaylibBackend.IsKeyDown(key);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool KeyPressed(int key) => RaylibBackend.IsKeyPressed(key);
}
