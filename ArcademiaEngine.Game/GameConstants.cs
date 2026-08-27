namespace ArcademiaEngine.Game;

public static class GameConstants
{
    /// <summary>
    /// The name of the game. Should be automatically be replaced by the template.
    /// </summary>
    public const string GameName = "ArcademiaEngine";

    /// <summary>
    /// Target FPS of the game.
    /// </summary>
    /// <remarks>Can be changed or outright disabled when set to zero. In which case, use proper delta-time calculations.</remarks>
    public const int TargetFPS = 60;
}