using ArcademiaEngine.Core;
using ArcademiaEngine.Examples.Easing;
using ArcademiaEngine.Game;

using Raylib_cs;

namespace ArcademiaEngine.Desktop;

/// <summary>
/// Class for loading desktop version of the game.
/// </summary>
public class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        bool useImGui = false;
        bool isArcademia = false;

#if DEBUG
        // Enable the use of the ImGui inspector in all debug builds.
        useImGui = true;
#endif

#if ARCADEMIA
		// Enable the arcademia flag for easy condition checks instead of conditional compilations all the time.
		isArcademia = true;
#endif

        const int width = 1920;
        const int height = 1080;

        // Initialize desktop window.
#if RELEASE
		Raylib.InitWindow(Raylib.GetMonitorWidth(Raylib.GetCurrentMonitor()), Raylib.GetMonitorHeight(Raylib.GetCurrentMonitor()), CONTSANTS.GAME_NAME);
#else
        Raylib.InitWindow(width, height, GameConstants.GameName);
#endif
        Raylib.SetTargetFPS(60);

        // Initialize our shared game core.
        Launcher.Init(new EngineConfig { EnableImGui = useImGui, IsWeb = false, IsArcademia = isArcademia });

#if DEBUG
        // Load Core Assembly into scene manager
        SceneManager.LoadAssemblyIntoSceneMap(typeof(Launcher).Assembly);

        // Grab a random example scene to get its assembly and load into scene manager.
        SceneManager.LoadAssemblyIntoSceneMap(typeof(EasingsPlayground).Assembly);
#endif

        // Run the game.
        while (!Raylib.WindowShouldClose())
        {
            Launcher.Tick();
        }

        Raylib.CloseWindow();
        Launcher.Shutdown();
    }
}