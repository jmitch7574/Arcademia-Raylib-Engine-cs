namespace ArcademiaEngine.Core;

/// <summary>
/// Configuraiton that can be given to a generic player select screen.
/// </summary>
public struct PlayerConnectConfig
{
    public int MinPlayers;
    public int MaxPlayers;
    public Action OnComplete;
}