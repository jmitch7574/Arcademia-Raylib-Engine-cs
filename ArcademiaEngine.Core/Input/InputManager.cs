using ArcademiaEngine.Core;

using Raylib_cs;

namespace ArcademiaEngine.Core;

/// <summary>
/// Manages all custom input logic.
/// </summary>
public class InputManager
{
    /// <summary>
    /// The maximum amount of player slots which can be a keyboard player.
    /// </summary>
    public const int MaxKeyboardPlayers = 2;

    /// <summary>
    /// The maximum amount of players the game can support.
    /// </summary>
    public const int EngineMaxPlayers = 4;

    public static int CurrentMaxPlayers = EngineMaxPlayers;

    /// <summary>
    /// How many controller slots will be polled by raylib for input.
    /// </summary>
    public const int MaxControllerPolls = 128;

    /// <summary>
    /// Players.
    /// </summary>
    public static readonly PlayerSlot[] Players;

    public static PlayerSlot[] ActivePlayers => Players.Where(p => p.IsActive == true).ToArray();

    /// <summary>
    /// Unique colours assigned to each player slot.
    /// </summary>
    public static readonly Color[] PlayerColours = [
        new(245, 46, 46, 255), new(84, 99, 255, 255), new(255, 199, 23, 255), new(31, 158, 64, 255),
        new(255, 102, 25, 255), new(36, 212, 196, 255), new(212, 28, 229, 255), new(74, 69, 89, 255)
    ];

    /// <summary>
    /// Can players join and leave.
    /// </summary>
    public static bool IsListening;

    /// <summary>
    /// Event which is fired when a new player joins with the given player slot.
    /// </summary>
    public static event Action<int>? PlayerJoined;

    /// <summary>
    /// Event which is fired when a player leaves the given player slot.
    /// </summary>
    public static event Action<int>? PlayerDropped;

    /// <summary>
    /// Event which is fired when a player's input disconnects in the given player slot.
    /// </summary>
    public static event Action<int>? PlayerDisconnected;

    /// <summary>
    /// Event which is fired when a player's input reconnects with the given player slot.
    /// </summary>
    public static event Action<int>? PlayerReconnected;

    static InputManager()
    {
        // Allocate Player Slots.
        Players = new PlayerSlot[EngineMaxPlayers];
        for (int i = 0; i < EngineMaxPlayers; i++) Players[i] = new(i);

        // Warn the user if there aren't enough colors to support maximum player count.
        if (EngineMaxPlayers > PlayerColours.Length)
        {
            Inspector.Warn("[INPUT]: Not enough colors to support maximum player count. Game will crash if player count exceeds colors.");
        }
    }

    public static void Update()
    {
        CurrentMaxPlayers = Math.Clamp(CurrentMaxPlayers, 0, EngineMaxPlayers);
        TrimPlayers(CurrentMaxPlayers);

        // Update player lifetimes.
        foreach (PlayerSlot player in Players)
        {
            if (player.IsActive)
            {
                player.Input.Lifetime += Time.DeltaTime;
                player.Input.TimeSinceIdentifyingInput += Time.DeltaTime;
            }
        }

        CheckPlayerJoins();
        CheckControllerDisconnects();

        if (IsListening)
        {
            CheckPlayerDrops();
            ClearDisconnectedPlayers();
        }

        TrimPlayers(CurrentMaxPlayers);
    }

    /// <summary>
    /// Check for player joins or player identifying inputs.
    /// </summary>
    private static void CheckPlayerJoins()
    {
        // Arcademia has special join logic.
        // Arcademia players are always joined to the respective slot, instead of the next empty slot.
        // Arcademia player one (left inputs) will always join as player one, and Arcademia player two (right inputs) will always join as player two.
        if (Engine.IsArcademia())
        {
            if (Raylib.IsKeyPressed((KeyboardKey)ArcademiaKeybind.P1_A))
            {
                if (Players[0].IsActive)
                {
                    Players[0].Input.TimeSinceIdentifyingInput = 0;
                }
                else if (IsListening)
                {
                    Players[0].IsActive = true;
                    Players[0].Input = new(true, 0);
                    PlayerJoined?.Invoke(0);
                }
            }

            if (Raylib.IsKeyPressed((KeyboardKey)ArcademiaKeybind.P2_A))
            {
                if (Players[1].IsActive)
                {
                    Players[1].Input.TimeSinceIdentifyingInput = 0;
                }
                else if (IsListening)
                {
                    Players[1].IsActive = true;
                    Players[1].Input = new(true, 1);
                    PlayerJoined?.Invoke(1);
                }
            }

            return;
        }

        ButtonAction joinGame = ActionMap.GetButtonAction("JoinGame");

        // Check keyboard inputs.
        for (int i = 0; i < MaxKeyboardPlayers; i++)
        {
            // Check if the currenlty checked keyboard slot is taken.
            bool keyboardTaken = false;
            for (int j = 0; j < EngineMaxPlayers; j++)
            {
                if (Players[j].IsActive && Players[j].Input.IsKeyboard && Players[j].Input.InputIdx == i)
                {
                    keyboardTaken = true;
                    if (Players[j].Input.IsActionDown("JoinGame"))
                    {
                        // If the keyboard is taken and receives identifying input then update value.
                        Players[j].Input.TimeSinceIdentifyingInput = 0;
                    }
                }
            }

            // Skip joining logic if the keyboard is taken.
            if (keyboardTaken)
                continue;

            // Has the keyboard slot pressed the join key.
            if (Raylib.IsKeyPressed(joinGame.KeyboardKeys[i]))
            {
                // Is there a disconnected player.
                if (GetNextDisconnectedPlayerSlot() != -1)
                {
                    int slot = GetNextDisconnectedPlayerSlot();
                    Players[slot].Input = new PlayerInput(true, i, Players[slot].Input.Lifetime);
                    PlayerReconnected?.Invoke(slot);
                }
                // Is there an inactive player slot.
                else if (IsListening && IsThereAvailablePlayerSlot())
                {
                    int slot = GetNextInactivePlayerSlot();
                    Players[slot].Input = new PlayerInput(true, i);
                    Players[slot].IsActive = true;
                    PlayerJoined?.Invoke(slot);
                }

            }
        }

        // Check controller inputs.
        for (int gamepadIdx = 0; gamepadIdx < MaxControllerPolls; gamepadIdx++)
        {
            // Is gamepad valid and available.
            if (!Raylib.IsGamepadAvailable(gamepadIdx))
                continue;

            // If this controller is already registered, skip it.
            bool controllerTaken = false;
            for (int j = 0; j < EngineMaxPlayers; j++)
            {
                if (Players[j].IsActive && !Players[j].Input.IsKeyboard && Players[j].Input.IsConnected &&
                    Players[j].Input.InputIdx == gamepadIdx)
                {
                    controllerTaken = true;
                    if (Raylib.IsGamepadButtonPressed(gamepadIdx, joinGame.GamepadButton))
                    {
                        Players[j].Input.TimeSinceIdentifyingInput = 0;
                    }
                }
            }

            if (controllerTaken)
                continue;

            // Check if the start button of this controller is pressed.
            if (Raylib.IsGamepadButtonPressed(gamepadIdx, joinGame.GamepadButton))
            {
                if (GetNextDisconnectedPlayerSlot() != -1)
                {
                    int slot = GetNextDisconnectedPlayerSlot();
                    Players[slot].Input = new PlayerInput(false, gamepadIdx, Players[slot].Input.Lifetime);
                    PlayerReconnected?.Invoke(slot);
                }

                else if (IsListening && IsThereAvailablePlayerSlot())
                {
                    int slot = GetNextInactivePlayerSlot();
                    Players[slot].Input = new PlayerInput(false, gamepadIdx);
                    Players[slot].IsActive = true;
                    PlayerJoined?.Invoke(slot);
                }
            }
        }
    }

    /// <summary>
    /// Check if any players have hit the drop out key.
    /// </summary>
    private static void CheckPlayerDrops()
    {
        for (int i = 0; i < EngineMaxPlayers; i++)
        {
            if (Players[i].IsActive && Players[i].Input.IsConnected && Players[i].Input.IsActionPressed("DropOut"))
            {
                Players[i].IsActive = false;
                PlayerDropped?.Invoke(i);
            }
        }
    }

    /// <summary>
    /// Check if any controllers have disconnected.
    /// </summary>
    private static void CheckControllerDisconnects()
    {
        for (int i = 0; i < EngineMaxPlayers; i++)
        {
            if (Players[i].IsActive && Players[i].Input.IsConnected && !Players[i].Input.IsKeyboard)
            {
                if (!Raylib.IsGamepadAvailable(Players[i].Input.InputIdx))
                {
                    Players[i].Input.IsConnected = false;
                    PlayerDisconnected?.Invoke(i);

                    ToastManager.AddToast(new Toast("Controller Disconnected", $"Player {i + 1}'s controller has disconnected", "controller"));
                }
            }
        }
    }

    /// <summary>
    /// Clear any players marked as disconnected.
    /// </summary>
    private static void ClearDisconnectedPlayers()
    {
        for (int i = 0; i < Players.Length; i++)
        {
            PlayerSlot ps = Players[i];

            if (ps.IsActive && !ps.Input.IsConnected && !ps.Input.IsKeyboard)
            {
                ps.IsActive = false;
                PlayerDropped?.Invoke(i);
            }
        }
    }

    /// <summary>
    /// Check if any gamepad has a button held.
    /// </summary>
    /// <param name="button">The gamepad button to check</param>
    /// <remarks>This checks every polling controller, not just player slots</remarks>
    public static bool GetGlobalGamepadButtonDown(GamepadButton button) => Enumerable.Range(0, MaxControllerPolls)
                                                                            .Where(id => Raylib.IsGamepadAvailable(id))
                                                                            .Any(id => Raylib.IsGamepadButtonDown(id, button));

    /// <summary>
    /// Check if any gamepad has pressed a button.
    /// </summary>
    /// <param name="button">The gamepad button to check</param>
    /// <remarks>This checks every polling controller, not just player slots</remarks>
    public static bool GetGlobalGamepadButtonPressed(GamepadButton button) => Enumerable.Range(0, MaxControllerPolls)
                                                                            .Where(id => Raylib.IsGamepadAvailable(id))
                                                                            .Any(id => Raylib.IsGamepadButtonPressed(id, button));

    /// <summary>
    /// Check if any gamepad has released a button.
    /// </summary>
    /// <param name="button">The gamepad button to check</param>
    /// <remarks>This checks every polling controller, not just player slots</remarks>
    public static bool GetGlobalGamepadButtonReleased(GamepadButton button) => Enumerable.Range(0, MaxControllerPolls)
                                                                            .Where(id => Raylib.IsGamepadAvailable(id))
                                                                            .Any(id => Raylib.IsGamepadButtonReleased(id, button));

    /// <summary>
    /// Check every controller for the value of a gamepad axis
    /// </summary>
    /// <param name="button">The gamepad button to check</param>
    /// <remarks>This checks every polling controller, not just player slots.</remarks>
    /// <returns>A sum of this axis across all controllers.</returns>
    public static float GetGlobalAxis(GamepadAxis axis) => float.Clamp(Enumerable.Range(0, MaxControllerPolls)
                                                                            .Where(id => Raylib.IsGamepadAvailable(id))
                                                                            .Sum(id => Raylib.GetGamepadAxisMovement(id, axis)), -1.0f, 1.0f);

    /// <summary>
    /// Get the count of all active players.
    /// </summary>
    public static int GetPlayerCount() => Players.Count(ps => ps.IsActive);

    /// <summary>
    /// Get the count of all active keyboard players.
    /// </summary>
    public static int GetKeyboardPlayerCount() => Players.Count(ps => ps.IsActive && ps.Input.IsKeyboard);

    /// <summary>
    /// Get the count of all active controller players.
    /// </summary>
    public static int GetControllerPlayerCount() => Players.Count(ps => ps.IsActive && !ps.Input.IsKeyboard);

    /// <summary>
    /// Get the count of all active controller players who's input is still connected.
    /// </summary>
    public static int GetConnectedControllerPlayerCount() => Players.Count(ps => ps.IsActive && !ps.Input.IsKeyboard && ps.Input.IsConnected);

    /// <summary>
    /// Check if there is an available player slot.
    /// </summary>
    public static bool IsThereAvailablePlayerSlot() => Players.Any(ps => !ps.IsActive);

    /// <summary>
    /// Get the first empty player slot.
    /// </summary>
    /// <returns></returns>
    public static int GetNextInactivePlayerSlot() => Players.First(ps => !ps.IsActive).PlayerIndex;

    /// <summary>
    /// Get the first active player slot with a disconnected input.
    /// </summary>
    /// <returns></returns>
    public static int GetNextDisconnectedPlayerSlot()
    {
        return Players.Any(ps => ps.IsActive && !ps.Input.IsConnected)
            ? Players.First(ps => ps.IsActive && !ps.Input.IsConnected).PlayerIndex
            : -1;
    }

    public static void TrimPlayers(int newPlayerCount)
    {
        int trackedPlayerCount = 0;
        int indexTracker = 0;

        while (trackedPlayerCount < newPlayerCount)
        {
            if (indexTracker >= EngineMaxPlayers) return;

            PlayerSlot player = Players[indexTracker++];

            if (player.IsActive) trackedPlayerCount++;
        }

        for (int i = indexTracker; i < EngineMaxPlayers; i++)
        {
            PlayerSlot player = Players[i];

            player.IsActive = false;
        }
    }
}