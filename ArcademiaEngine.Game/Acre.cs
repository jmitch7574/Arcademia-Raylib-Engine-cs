using ArcademiaEngine.Core;

using Raylib_cs;

namespace ArcademiaEngine.Game;

/// <summary>
/// Acre (Arcademia Cross-platform Raylib Engine) is the class that handles
/// the platform-agnostic game initialisation and update loops.
/// </summary>
public static class Acre
{
    public static IAchievementsProvider? AchievementsProvider;

    public static bool IsGameRunning { get; private set; } = true;

    public static void Init(EngineConfig config)
    {
        string webStatus = config.IsWeb ? "ON" : "OFF";
#if DEBUG
        Console.WriteLine($"Initialising Acre with Debug: ON and Web: {webStatus}");
#else
        Console.WriteLine($"Initialising Acre with Debug: OFF and Web: {webStatus}");
#endif

        // == Engine Config.
        Engine.InitialiseEngine(config);

        // Load a default scene.
        SceneManager.SetSceneForce(new RaylibLogo());
    }

    public static void RegisterAchievementsProvider(IAchievementsProvider provider) => AchievementsProvider = provider;

    /// <summary>
    /// Cleanly shuts down all necessary services before program ends.
    /// </summary>
    public static void Shutdown()
    {
        IsGameRunning = false;
        Engine.ShutdownEngine();
    }

    /// <summary>
    /// Perform a single frame in our application.
    /// </summary>
    public static void Tick()
    {
        Profiler.BeginFrame();

        try
        {
            // Perform an update tick.
            Update();

            // Perform a draw tick.
            Draw();
        }
        catch (Exception ex)
        {
            Inspector.Error("ACRE FATAL: " + ex);
            throw;
        }
    }

    /// <summary>
    /// Perform core engine update logic.
    /// </summary>
    private static void Update()
    {
        Profiler.Start("Update Tick");

        // Update core engine systems.
        Engine.UpdateSubsystems();


        // Check if a scene swap needs to occur.
        SceneManager.SwapScene();


        if (!Time.IsFreezeFrame())
        {
            SceneManager.Update();
            InputManager.Update();
        }

        Inspector.Update();

        if (Raylib.IsKeyPressed(KeyboardKey.F11))
        {
            Engine.TakeScreenshot();
        }


        Profiler.End("Update Tick");
    }

    /// <summary>
    /// Draw current scene and engine systems to the screen.
    /// </summary>
    private static void Draw()
    {
        Profiler.Start("Draw Tick");
        Raylib.BeginDrawing();

        Viewport.MainViewport.Begin();
        Raylib.ClearBackground(Palette.Raylib.RayWhite);

        SceneManager.Draw();

        ToastManager.Draw();

        if (!Raylib.IsAudioDeviceReady())
        {
            Raylib.DrawText("AUDIO DEVICE NOT INITIALISED", 5, 5, 10, Palette.Raylib.Red);
        }

        Viewport.MainViewport.End();

        if (Inspector.Active)
        {
            float newViewportWidth = Viewport.MainViewport.Width - Inspector.InspectorWidth;
            float newViewportHeight = newViewportWidth / Engine.Aspect;

            Viewport.MainViewport.Draw(new Rectangle(0, 0, newViewportWidth, newViewportHeight));
            Raylib.SetMouseScale(1, 1);
            Inspector.Draw((int)(Viewport.MainViewport.Height - newViewportHeight));
        }
        else
            Viewport.MainViewport.Draw();

        Transition.Draw();


        if (Inspector.Active)
        {
        }

        Profiler.End("Draw Tick");


        Raylib.EndDrawing();

    }
}