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

    public static bool Fullscreen { get; private set; }

    public static Vector2 WindowedResolution { get; private set; }

    public static float Aspect => (float)Raylib.GetScreenWidth() / (float)Raylib.GetScreenHeight();

    public static ResolutionOption[] resolutions =
    [
        new(1920, 1080,  "1920 x 1080 (UoL)"),
        new(1600, 1200,  "1600 x 1200 (NWU)"),
        new(1280, 720,  "1280 x 720 (Web Build)"),
        new(2560, 1440,  "2560 x 1440 (QHD)"),
        new(3840, 2160,  "3840 x 2160 (4K)"),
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

        if (Raylib.IsWindowResized())
        {
            int monitor = Raylib.GetCurrentMonitor();
            Fullscreen = Raylib.IsWindowFullscreen() || Raylib.IsWindowMaximized() || (Raylib.GetScreenWidth() == Raylib.GetMonitorWidth(monitor) && Raylib.GetScreenHeight() == Raylib.GetMonitorHeight(monitor));
            RefreshScreen();
        }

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

    public static void SetFullscreen(bool isFullscreen)
    {
        Fullscreen = isFullscreen;

        Raylib.ClearWindowState(ConfigFlags.BorderlessWindowMode);

        if (isFullscreen) Raylib.SetWindowState(ConfigFlags.BorderlessWindowMode);

        RefreshScreen();
    }

    public static void SetResolution(Vector2 resolution)
    {
        WindowedResolution = resolution;
        RefreshScreen();
    }

    public static void RefreshScreen()
    {
        Vector2 targetResolution = WindowedResolution;
        if (!Fullscreen) Raylib.SetWindowSize((int)targetResolution.X, (int)targetResolution.Y);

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