namespace ArcademiaEngine.Game;

using ArcademiaEngine.Core;

using Raylib_cs;


/// <summary>
/// Contains the running game and manages all runtime game logic.
/// </summary>
public static class Launcher
{
    /// <summary>
    /// The final viewport that gets drawn to the screen every frame.
    /// /// </summary>
    private static Viewport mainViewport;

    public static void Init(EngineConfig config)
    {
        Engine.SetSettings(config);

        // No automatic exit key. Make your own exit logic.
        Raylib.SetExitKey(KeyboardKey.Null);

        // Initialise systems.
        InputGraphics.Init();

        if (Engine.IsInspectorEnabled())
        {
            // Initialise Inspector if the launcher setting is enabled.
            Inspector.Init();
        }

        mainViewport = new Viewport(Raylib.GetScreenWidth(), Raylib.GetScreenHeight());

        // Load a default scene.
        SceneManager.SetScene(new RaylibLogo());

        // Load actions.
        ActionMap.Load();
    }

    /// <summary>
    /// Cleanly shuts down all necessary services before program ends.
    /// </summary>
    public static void Shutdown()
    {
        if (Engine.IsInspectorEnabled())
            Inspector.Shutdown();
    }

    /// <summary>
    /// Perform a single frame in our application.
    /// </summary>
    public static void Tick()
    {
        Update();
        Draw();
    }

    /// <summary>
    /// Perform core engine update logic.
    /// </summary>
    private static void Update()
    {
        // Check if a scene swap needs to occur.
        SceneManager.SwapScene();

        // Update core engine systems.
        SceneManager.Update();
        InputManager.Update();
        Inspector.Update();

        if (Raylib.IsWindowResized())
        {
            // If the game's window has changed size, update the main viewport.
            mainViewport = new Viewport(Raylib.GetScreenWidth(), Raylib.GetScreenHeight());
        }

    }

    /// <summary>
    /// Draw current scene and engine systems to the screen.
    /// </summary>
    private static void Draw()
    {
        Raylib.BeginDrawing();

        mainViewport.Begin();
        Raylib.ClearBackground(Color.RayWhite);

        SceneManager.Draw();

        mainViewport.End();

        if (Inspector.Active)
            mainViewport.Draw(new Rectangle(0, 0, mainViewport.Width - Inspector.InspectorWidth, mainViewport.Height - Inspector.ConsoleHeight));
        else
            mainViewport.Draw();


        if (Engine.IsInspectorEnabled())
        {
            Raylib.SetMouseScale(1, 1);
            Inspector.Draw(mainViewport.Width, mainViewport.Height);
        }

        Raylib.EndDrawing();
    }
}