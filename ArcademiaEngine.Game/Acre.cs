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

        if (Engine.IsArcademia())
        {
            AchievementsProvider = new ArcademiaAchievementsProvider();
        }
        else if (!Engine.IsWeb())
        {
            AchievementsProvider = new DesktopAchievementsProvider();
        }
    }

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
            DateTime now = DateTime.UtcNow;
            string screenshotPath = UserDataProvider.CreatePath(
                Path.Combine("Screenshots", $"{now:yyyy-MM-dd-HH-mm-ss}.png"));

            Image image = Raylib.LoadImageFromScreen();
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
        Raylib.ClearBackground(Color.RayWhite);

        SceneManager.Draw();

        ToastManager.Draw();

        if (!Raylib.IsAudioDeviceReady())
        {
            Raylib.DrawText("AUDIO DEVICE NOT INITIALISED", 5, 5, 10, Color.Red);
        }

        Viewport.MainViewport.End();

        if (Inspector.Active)
            Viewport.MainViewport.Draw(new Rectangle(0, 0, Viewport.MainViewport.Width - Inspector.InspectorWidth, Viewport.MainViewport.Height - Inspector.ConsoleHeight));
        else
            Viewport.MainViewport.Draw();

        Transition.Draw();


        if (Engine.IsInspectorEnabled())
        {
            Raylib.SetMouseScale(1, 1);
            Inspector.Draw();
        }
        Profiler.End("Draw Tick");

#if DEBUG
        Raylib.DrawFPS(10, 10);
        Profiler.DrawOverlay(10, 50);
#endif

        Raylib.EndDrawing();

    }
}