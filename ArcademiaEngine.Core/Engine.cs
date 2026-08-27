namespace ArcademiaEngine.Core;

/// <summary>
/// Core Engine Settings.
/// </summary>
public struct EngineConfig
{
    public bool IsWeb;
    public bool IsArcademia;
    public bool EnableImGui;
}

public static class Engine
{
    public const string EngineVersion = "1.0.0";

    private static EngineConfig config;

    public static void SetSettings(EngineConfig newConfig) => config = newConfig;

    public static bool IsArcademia() => config.IsArcademia;

    public static bool IsWeb() => config.IsWeb;

    public static bool IsInspectorEnabled() => config.EnableImGui;
}