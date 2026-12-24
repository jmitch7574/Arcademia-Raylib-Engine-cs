using System.Numerics;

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

public record ResolutionOption(int Width, int Height, string Label);

public static class Engine
{
    public const string EngineVersion = "1.0.0";

    private static EngineConfig config;

    public static void SetSettings(EngineConfig newConfig) => config = newConfig;

    public static bool IsArcademia() => config.IsArcademia;

    public static bool IsWeb() => config.IsWeb;

    public static bool IsInspectorEnabled() => config.EnableInspector;

    public static bool Fullscreen
    {
        get;
        set
        {
            field = value;
            RefreshScreen();
        }
    }

    public static Vector2 WindowedResolution
    {
        get;
        set
        {
            field = value;
            RefreshScreen();
        }
    }

    public static ResolutionOption[] resolutions =
    [
        new(1920, 1080,  "1920 x 1080 (Standard Arcademia)"),
        new(1600, 1200,  "1600 x 1200 (NWU)")
    ];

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

        WindowedResolution = new(1920, 1080);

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

    public static void RefreshScreen()
    {
        Raylib.ClearWindowState(ConfigFlags.FullscreenMode);
        Raylib.ClearWindowState(ConfigFlags.BorderlessWindowMode);

        if (Fullscreen)
        {
            Raylib.SetWindowState(ConfigFlags.FullscreenMode);
            Raylib.SetWindowState(ConfigFlags.BorderlessWindowMode);
        }
        else
        {
            Vector2 targetResolution = WindowedResolution;
#if DEBUG
            targetResolution.X += Inspector.InspectorWidth;
            targetResolution.Y += Inspector.ConsoleHeight;
#endif
            Raylib.SetWindowSize((int)targetResolution.X, (int)targetResolution.Y);
        }

        if (Raylib.IsWindowReady()) Viewport.UpdateMainViewport();
    }

    public static void ShutdownEngine()
    {
        if (IsInspectorEnabled())
            Inspector.Shutdown();
    }

    public static void TakeScreenshot()
    {
        DateTime now = DateTime.UtcNow;
        string screenshotPath = UserDataProvider.CreatePath(
            Path.Combine("Screenshots", $"{now:yyyy-MM-dd-HH-mm-ss}.png"));

        Image image = Raylib.LoadImageFromTexture(Viewport.MainViewport.RenderTexture.Texture);
        Raylib.ImageFlipVertical(ref image);
        try
        {
            Raylib.ExportImage(image, screenshotPath);
            ToastManager.AddToast(new Toast("Screenshot Taken", "", "screenshot"));
        }
        catch
        {
            ToastManager.AddToast(new Toast("Screenshot Failed", "", "screenshot-failed"));
        }
        finally
        {
            Raylib.UnloadImage(image);
        }
    }

}