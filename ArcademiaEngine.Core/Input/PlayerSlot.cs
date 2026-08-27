using ArcademiaEngine.Core;

using Raylib_cs;

/// <summary>
/// Represents a slot that a player can inhabit.
/// Players slots can be empty if no player is active in that slot.
/// </summary>
public struct PlayerSlot
{
    /// <summary>
    /// The slot index.
    /// </summary>
    public int PlayerIndex { get; }

    /// <summary>
    /// If a player is currently active within this slot.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// The player's input device.
    /// </summary>
    public PlayerInput Input;

    public PlayerSlot(int playerIndex)
    {
        PlayerIndex = playerIndex;
        IsActive = false;
        Input = new();
    }

    /// <summary>
    /// Get a string name for this player.
    /// </summary>
    /// <returns></returns>
    public readonly string GetFriendlyName()
    {
        return $"Player: {PlayerIndex}";
    }

    /// <summary>
    /// Get the players colour.
    /// </summary>
    /// <returns></returns>
    public readonly Color GetColour()
    {
        return InputManager.PlayerColours[PlayerIndex];
    }
}