using Raylib_cs;

namespace ArcademiaEngine.Core;

/// <summary>
/// Core Engine Settings.
/// </summary>
public struct EngineConfig
{
    public bool IsWeb;
    public bool IsArcademia;
    public bool EnableInspector;
}

public static class Engine
{
    public const string EngineVersion = "1.0.0";

    private static EngineConfig config;

    public static void SetSettings(EngineConfig newConfig) => config = newConfig;

    public static bool IsArcademia() => config.IsArcademia;

    public static bool IsWeb() => config.IsWeb;

    public static bool IsInspectorEnabled() => config.EnableInspector;

    public static void InitialiseEngine(EngineConfig engineConfig)
    {
        // Set engine settings.
        SetSettings(engineConfig);

        // Initialise the main buffer.
        Viewport.InitialiseMainViewport();

        // No automatic exit key. Make your own exit logic.
        Raylib.SetExitKey(KeyboardKey.Null);

        // Initialise systems.
        InputGraphics.Init();

        if (Engine.IsInspectorEnabled())
        {
            // Initialise Inspector if the launcher setting is enabled.
            Inspector.Init();
        }

        // Load actions.
        ActionMap.Load();
    }

    public static void UpdateSubsystems()
    {
        Profiler.Start("Engine Subsystems");

        // Check if main viewport needs resizing.
        Viewport.UpdateMainViewport();

        // Update time values.
        Time.Update();

        // Update the fade transition.
        Transition.Update();

        // Update toasts.
        ToastManager.Update();

        Profiler.End("Engine Subsystems");

    }

    public static void ShutdownEngine()
    {
        if (IsInspectorEnabled())
            Inspector.Shutdown();
    }

}