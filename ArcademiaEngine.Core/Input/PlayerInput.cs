using System.Data;
using System.Numerics;

using ArcademiaEngine.Core;

using Raylib_cs;

/// <summary>
/// Represents a player input device.
/// </summary>
public class PlayerInput
{
    /// <summary>
    /// Is this device a keyboard or controller.
    /// </summary>
    public bool IsKeyboard;

    /// <summary>
    /// The specific input index, tracked separately between keyboards and controllers.
    /// </summary>
    public int InputIdx;

    /// <summary>
    /// Is this device connected.
    /// </summary>
    /// <remarks>This boolean is always true for keyboards.</remarks>
    public bool IsConnected;

    /// <summary>
    /// How many seconds this input device has been active.
    /// </summary>
    public float Lifetime = 0;

    /// <summary>
    /// Time since this device has made an input.
    /// </summary>
    public float TimeSinceIdentifyingInput = 0;

    public PlayerInput()
    {
        IsKeyboard = false;
        InputIdx = -1;

        IsConnected = false;
    }

    public PlayerInput(bool isKeyboard, int inputIdx)
    {
        IsKeyboard = isKeyboard;
        InputIdx = inputIdx;

        IsConnected = true;
    }

    public PlayerInput(bool isKeyboard, int inputIdx, float lifetime)
    {
        IsKeyboard = isKeyboard;
        InputIdx = inputIdx;

        IsConnected = true;
        Lifetime = lifetime;
    }

    /// <summary>
    /// Get's a string name for the input device.
    /// </summary>
    public string GetFriendlyName()
    {
        if (!IsConnected) return "None";
        if (Engine.IsArcademia()) return $"Player {InputIdx}";
        if (IsKeyboard) return $"Keyboard {InputIdx}";
        else return Raylib.GetGamepadName_(InputIdx);
    }

    /// <summary>
    /// Get the status of an action.
    /// </summary>
    /// <param name="actionName">The name of the action</param>
    /// <param name="keyCheck">The function used to check key status: KeyDown, KeyPressed, KeyReleased.</param>
    /// <param name="gamepadCheck"></param>
    /// <returns></returns>
    private bool CheckAction(string actionName, Func<KeyboardKey, bool> keyCheck, Func<int, GamepadButton, bool> gamepadCheck)
    {
        ButtonAction action = ActionMap.GetButtonAction(actionName);
        if (action == null) return false;

        if (Engine.IsArcademia())
            return keyCheck((KeyboardKey)action.ArcademiaButtons[InputIdx]);

        if (IsKeyboard) return keyCheck(action.KeyboardKeys[InputIdx]);

        return gamepadCheck(InputIdx, action.GamepadButton);
    }

    /// <summary>
    /// Check if an action has been pressed by this player.
    /// </summary>
    /// <param name="actionName">Name of the action to check</param>
    public bool IsActionPressed(string actionName)
        => CheckAction(actionName, k => Raylib.IsKeyPressed(k), (idx, b) => Raylib.IsGamepadButtonPressed(idx, b));


    /// <summary>
    /// Check if an action is being held down by ths player.
    /// </summary>
    /// <param name="actionName">Name of the action to check</param>
    public bool IsActionDown(string actionName)
        => CheckAction(actionName, k => Raylib.IsKeyDown(k), (idx, b) => Raylib.IsGamepadButtonDown(idx, b));


    /// <summary>
    /// Check if an action has been released by this player.
    /// </summary>
    /// <param name="actionName">Name of the action to check</param>
    public bool IsActionReleased(string actionName)
        => CheckAction(actionName, k => Raylib.IsKeyReleased(k), (idx, b) => Raylib.IsGamepadButtonReleased(idx, b));

    /// <summary>
    /// Get the value of an axis action from ths player.
    /// </summary>
    /// <param name="action">The axis action to query</param>
    /// <returns></returns>
    private float GetAxisAction(AxisAction action)
    {
        if (Engine.IsArcademia())
            return Raylib.IsKeyDown((KeyboardKey)action.PositiveAction.ArcademiaButtons[InputIdx]) -
                   Raylib.IsKeyDown((KeyboardKey)action.NegativeAction.ArcademiaButtons[InputIdx]);

        if (IsKeyboard) return Raylib.IsKeyDown(action.PositiveAction.KeyboardKeys[InputIdx]) -
                               Raylib.IsKeyDown(action.NegativeAction.KeyboardKeys[InputIdx]);


        float buttonValue = Raylib.IsGamepadButtonDown(InputIdx, action.PositiveAction.GamepadButton) -
                            Raylib.IsGamepadButtonDown(InputIdx, action.NegativeAction.GamepadButton);
        float axisValue = Raylib.GetGamepadAxisMovement(InputIdx, action.ControllerAxis);

        if (Math.Abs(buttonValue + axisValue) < 0.1) return 0;

        return Math.Clamp(buttonValue + axisValue, -1.0f, 1.0f);
    }

    /// <summary>
    /// Get the axis value of an action from this player.
    /// </summary>
    /// <param name="actionName">The name of an axis action to query.</param>
    /// <returns></returns>
    public float GetAxisAction(string actionName)
    {
        AxisAction action = ActionMap.GetAxisAction(actionName);
        if (action == null) return 0;

        return GetAxisAction(action);
    }

    /// <summary>
    /// Get the value of a vector action from this player.
    /// </summary>
    /// <param name="actionName">Name of the vector action.</param>
    /// <returns></returns>
    public Vector2 GetVectorAction(string actionName)
    {
        VectorAction action = ActionMap.GetVectorAction(actionName);
        if (action == null) return new(0, 0);

        return new Vector2(GetAxisAction(action.AxisX), GetAxisAction(action.AxisY));
    }
}