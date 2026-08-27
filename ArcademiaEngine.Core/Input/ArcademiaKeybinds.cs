using Raylib_cs;

namespace ArcademiaEngine.Core;

/// <summary>
/// An enum wrapper for converting Arcademia inputs to keyboard inputs.
/// </summary>
public enum ArcademiaKeybind
{
    P1_START = KeyboardKey.Enter,
    P1_EXIT = KeyboardKey.Escape,

    P1_JOYSTICK_UP = KeyboardKey.Up,
    P1_JOYSTICK_DOWN = KeyboardKey.Down,
    P1_JOYSTICK_LEFT = KeyboardKey.Left,
    P1_JOYSTICK_RIGHT = KeyboardKey.Right,

    P1_A = KeyboardKey.Z,
    P1_B = KeyboardKey.X,
    P1_C = KeyboardKey.C,
    P1_D = KeyboardKey.V,
    P1_E = KeyboardKey.B,
    P1_F = KeyboardKey.N,

    P2_START = KeyboardKey.Backspace,
    P2_EXIT = KeyboardKey.Q,

    P2_JOYSTICK_UP = KeyboardKey.W,
    P2_JOYSTICK_DOWN = KeyboardKey.S,
    P2_JOYSTICK_LEFT = KeyboardKey.A,
    P2_JOYSTICK_RIGHT = KeyboardKey.D,

    P2_A = KeyboardKey.F,
    P2_B = KeyboardKey.G,
    P2_C = KeyboardKey.H,
    P2_D = KeyboardKey.J,
    P2_E = KeyboardKey.K,
    P2_F = KeyboardKey.L,
}