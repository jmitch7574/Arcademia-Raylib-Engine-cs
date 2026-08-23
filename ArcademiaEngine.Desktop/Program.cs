using System;
using ArcademiaEngine.Core;
using Raylib_cs;

namespace ArcademiaEngine.Desktop;

public class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        bool useImGui = false;
        bool isArcademia = false;

#if DEBUG
        useImGui = true;
#endif

#if ARCADEMIA
            isArcademia = true;
#endif

        const int width = 1920;
        const int height = 1080;

        // Initialize desktop window
#if RELEASE
            Raylib.InitWindow(Raylib.GetMonitorWidth(Raylib.GetCurrentMonitor()), Raylib.GetMonitorHeight(Raylib.GetCurrentMonitor()), CONTSANTS.GAME_NAME);
#else
        Raylib.InitWindow(width, height, CONTSANTS.GAME_NAME);
#endif
        Raylib.SetTargetFPS(60);

        // Initialize our shared game core
        Launcher.Init(new LauncherConfig { EnableImGui = useImGui, IsWeb = false, IsArcademia = isArcademia });

#if DEBUG
        SceneManager.LoadAssemblyIntoSceneMap(typeof(Program).Assembly);            // Load Own Assembly
        SceneManager.LoadAssemblyIntoSceneMap(typeof(EasingsPlayground).Assembly);  // Grab a random example scene to get its assembly
#endif

        // Native blocking loop: tightly runs execution cycles
        while (!Raylib.WindowShouldClose())
        {
            Launcher.Tick();
        }

        Raylib.CloseWindow();
        Launcher.Shutdown();
    }
}
