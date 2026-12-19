using System.Numerics;
using System.Text.Json;
namespace ArcademiaEngine.Core;

using System.Text.Json.Serialization;

using Raylib_cs;

/// <summary>
/// Represents an action which can be pressed.
/// </summary>
public class ButtonAction
{
    /// <summary>
    /// The keyboard keys for this action. The index maps to the keyboard index.
    /// /// </summary>
    public List<KeyboardKey> KeyboardKeys { get; set; } = new();

    /// <summary>
    /// The Arcademia buttons for this action. The index maps to the player index.
    /// </summary>
    public List<ArcademiaKeybind> ArcademiaButtons { get; set; } = new();

    /// <summary>
    /// The gamepad button for this action. Index not required.
    /// </summary>
    public GamepadButton GamepadButton { get; set; } = new();
}

/// <summary>
/// Represents an action which can be a floating point value from -1.0 to 1.0.
/// </summary>
public class AxisAction
{
    /// <summary>
    /// The button action that represents a negative press.
    /// </summary>
    public ButtonAction NegativeAction { get; set; } = new();

    /// <summary>
    /// The button action that represents a positive press.
    /// </summary>
    public ButtonAction PositiveAction { get; set; } = new();


    /// <summary>
    /// Gamepad axis.
    /// </summary>
    public GamepadAxis ControllerAxis { get; set; } = new();
}

/// <summary>
/// Represents an action which is a vector2 ranging from (-1.0, -1.0) to (1.0, 1.0).
/// </summary>
public class VectorAction
{
    /// <summary>
    /// The axis action for the horizontal axis.
    /// </summary>
    public AxisAction AxisX { get; set; } = new();

    /// <summary>
    /// The axis action for the vertical axis.
    /// </summary>
    public AxisAction AxisY { get; set; } = new();
}

/// <summary>
/// Represents a set of actions that make up a "control scheme".
/// </summary>
public class ActionMap
{
    /// <summary>
    /// The currently loaded control scheme as a singleton.
    /// </summary>
    /// <remarks>The singleton pattern is preferred so that the class can be serialized to a file.</remarks>
    public static ActionMap LoadedMap { get; private set; } = new();

    /// <summary>
    /// Filepath of the action map.
    /// </summary>
    public static string Path = "action_map.json";

    /// <summary>
    /// Button actions in the control scheme.
    /// </summary>
    public Dictionary<string, ButtonAction> ButtonActions { get; set; } = [];

    /// <summary>
    /// Axis actions in the control scheme.
    /// </summary>
    public Dictionary<string, AxisAction> AxisActions { get; set; } = [];

    /// <summary>
    /// Vector actions in the control scheme.
    /// </summary>
    public Dictionary<string, VectorAction> VectorActions { get; set; } = [];

    static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    /// <summary>
    /// Save the currently loaded action map.
    /// </summary>
    public static void Save()
    {
        string json = JsonSerializer.Serialize(LoadedMap, JsonOptions);
        File.WriteAllText(Resources.GetPath(Path), json);
    }

    /// <summary>
    /// Load action map from file.
    /// </summary>
    public static void Load()
    {
        if (!File.Exists(Resources.GetPath(Path)))
        {
            LoadedMap = new();
            Inspector.Error($"Could not find action map at {Path}");
            return;
        }

        using StreamReader r = new(Resources.GetPath(Path));

        string json = r.ReadToEnd();

        LoadedMap = JsonSerializer.Deserialize<ActionMap>(json, JsonOptions);
    }

    /// <summary>
    /// Get a button action from a string name.
    /// </summary>
    public static ButtonAction GetButtonAction(string actionName)
    {
        return LoadedMap.ButtonActions[actionName];
    }

    /// <summary>
    /// Get an axis action from a string name.
    /// </summary>
    public static AxisAction GetAxisAction(string actionName)
    {
        return LoadedMap.AxisActions[actionName];
    }

    /// <summary>
    /// Get a vector action from a string name.
    /// </summary>
    public static VectorAction GetVectorAction(string actionName)
    {
        return LoadedMap.VectorActions[actionName];
    }

    /// <summary>
    /// Check the state of an action globally.
    /// </summary>
    /// <param name="actionName">Name of the action to check.</param>
    /// <param name="includeNonPlayers">Whether or not to include inputs that aren't currently bound to a player slot.</param>
    /// <param name="keyCheck">The key check to perform. KeyDown, KeyPressed, KeyReleased.</param>
    /// <param name="gamepadCheck">The gamepad check to perform. ButtonDown, ButtonPressed, ButtonReleased.</param>
    /// <returns></returns>
    private static bool CheckActionGlobal(string actionName, bool includeNonPlayers, Func<KeyboardKey, bool> keyCheck, Func<int, GamepadButton, bool> gamepadCheck)
    {
        // Get the target action.
        ButtonAction action = ActionMap.GetButtonAction(actionName);
        if (action == null) return false;

        // Get input devices which are currently assigned to a player slot.
        var activeKeyboardSlots = InputManager.Players.Where(p => p.Input != null && p.IsActive && p.Input.IsKeyboard).Select(p => p.Input.InputIdx).ToHashSet();
        var activeControllerSlots = InputManager.Players.Where(p => p.Input != null && p.IsActive && !p.Input.IsKeyboard).Select(p => p.Input.InputIdx).ToHashSet();

        // Arcademia Check.
        if (Engine.IsArcademia())
        {
            return action.ArcademiaButtons.
                Where((key, index) => includeNonPlayers || activeKeyboardSlots.Contains(index))
                .Any(key => keyCheck((KeyboardKey)key));
        }

        // Keyboard press check.
        bool keyboardPress = action.KeyboardKeys
            .Where((key, index) => includeNonPlayers || activeKeyboardSlots.Contains(index))
            .Any(key => keyCheck(key));

        // Controller press check.
        bool controllerPress = Enumerable.Range(0, InputManager.MaxControllerPolls)
            .Where((controller, index) => includeNonPlayers || activeControllerSlots.Contains(index))
            .Any(s => gamepadCheck(s, action.GamepadButton));


        return keyboardPress || controllerPress;
    }

    /// <summary>
    /// Check if an action is being pressed by any active player.
    /// </summary>
    /// <param name="actionName">Name of the action to check.</param>
    /// <param name="includeNonPlayers">Expand the search to include inputs not bound to a player slot.</param>
    public static bool IsActionPressedGlobal(string actionName, bool includeNonPlayers)
        => CheckActionGlobal(actionName, includeNonPlayers, k => Raylib.IsKeyPressed(k), (idx, b) => Raylib.IsGamepadButtonPressed(idx, b));

    /// <summary>
    /// Check if an action is being held down by any active player.
    /// </summary>
    /// <param name="actionName">Name of the action to check.</param>
    /// <param name="includeNonPlayers">Expand the search to include inputs not bound to a player slot.</param>
    public static bool IsActionDownGlobal(string actionName, bool includeNonPlayers)
        => CheckActionGlobal(actionName, includeNonPlayers, k => Raylib.IsKeyDown(k), (idx, b) => Raylib.IsGamepadButtonDown(idx, b));

    /// <summary>
    /// Check if an action has been released down by any active player.
    /// </summary>
    /// <param name="actionName">Name of the action to check.</param>
    /// <param name="includeNonPlayers">Expand the search to include inputs not bound to a player slot.</param>
    public static bool IsActionReleasedGlobal(string actionName, bool includeNonPlayers)
        => CheckActionGlobal(actionName, includeNonPlayers, k => Raylib.IsKeyReleased(k), (idx, b) => Raylib.IsGamepadButtonReleased(idx, b));

    /// <summary>
    /// Get the float value of an axis across all active players.
    /// </summary>
    /// <param name="action">The axis action to check.</param>
    /// <param name="includeNonPlayers">Expand the search to include inputs not bound to a player slot.</param>
    private static float GetAxisValueGlobal(AxisAction action, bool includeNonPlayers)
    {
        if (action == null) return 0f;

        float posValue = 0f;
        float negValue = 0f;
        float axisValue = 0f;

        // Get input devices which are currently assigned to a player slot.
        var activeKeyboardSlots = InputManager.Players.Where(p => p.Input != null && p.IsActive && p.Input.IsKeyboard).Select(p => p.Input.InputIdx).ToHashSet();
        var activeControllerSlots = InputManager.Players.Where(p => p.Input != null && p.IsActive && !p.Input.IsKeyboard).Select(p => p.Input.InputIdx).ToHashSet();

        if (Engine.IsArcademia())
        {
            for (int i = 0; i < action.PositiveAction.ArcademiaButtons.Count; i++)
            {
                if (!includeNonPlayers && !activeKeyboardSlots.Contains(i)) continue;
                if (Raylib.IsKeyDown((KeyboardKey)action.PositiveAction.ArcademiaButtons[i]))
                    posValue++;
            }

            for (int i = 0; i < action.NegativeAction.ArcademiaButtons.Count; i++)
            {
                if (!includeNonPlayers && !activeKeyboardSlots.Contains(i)) continue;
                if (Raylib.IsKeyDown((KeyboardKey)action.NegativeAction.ArcademiaButtons[i]))
                    negValue++;
            }
        }
        else
        {
            for (int i = 0; i < action.PositiveAction.KeyboardKeys.Count; i++)
            {
                if (!includeNonPlayers && !activeKeyboardSlots.Contains(i)) continue;
                if (Raylib.IsKeyDown(action.PositiveAction.KeyboardKeys[i]))
                    posValue++;
            }

            for (int i = 0; i < action.NegativeAction.KeyboardKeys.Count; i++)
            {
                if (!includeNonPlayers && !activeKeyboardSlots.Contains(i)) continue;
                if (Raylib.IsKeyDown(action.NegativeAction.KeyboardKeys[i]))
                    negValue++;
            }

            for (int i = 0; i < InputManager.MaxControllerPolls; i++)
            {
                if (!includeNonPlayers && !activeControllerSlots.Contains(i)) continue;
                float axis = Raylib.GetGamepadAxisMovement(i, action.ControllerAxis);
                if (float.Abs(axis) > float.Abs(axisValue))
                {
                    axisValue = axis;
                }
            }

            if (float.Abs(axisValue) < 0.1f)
            {
                axisValue = 0f;
            }
        }

        return Math.Clamp(posValue - negValue + axisValue, -1.0f, 1.0f);
    }

    /// <summary>
    /// Get the float value of an axis across all active players.
    /// </summary>
    /// <param name="actionName">The string name of the axis.</param>
    /// <param name="includeNonPlayers">Expand the search to include inputs not bound to a player slot.</param>
    public static float GetActionAxisGlobal(string actionName, bool includeNonPlayers)
    {
        AxisAction action = ActionMap.GetAxisAction(actionName);
        if (action == null) return 0;

        return GetAxisValueGlobal(action, includeNonPlayers);
    }


    /// <summary>
    /// Get the vector value of a vector action across all active players.
    /// </summary>
    /// <param name="actionName">The string name of the vector action.</param>
    /// <param name="includeNonPlayers">Expand the search to include inputs not bound to a player slot.</param>
    public static Vector2 GetActionVector2Global(string actionName, bool includeNonPlayers)
    {
        VectorAction action = ActionMap.GetVectorAction(actionName);
        if (action == null) return new(0, 0);

        return new Vector2(GetAxisValueGlobal(action.AxisX, includeNonPlayers), GetAxisValueGlobal(action.AxisY, includeNonPlayers));
    }
}