using System.Numerics;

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
		bool enableInspector = false;
		bool isArcademia = false;

#if DEBUG
		// Enable the use of the ImGui inspector in all debug builds.
		enableInspector = true;
#endif

#if ARCADEMIA
        // Enable the arcademia flag for easy condition checks instead of conditional compilations all the time.
        isArcademia = true;
		ArcademiaAPI.Leaderboard.Configure();
#endif

		int currentMonitor = Raylib.GetCurrentMonitor();

		// Query the exact dimensions and position of that specific monitor
		int monitorWidth = Raylib.GetMonitorWidth(currentMonitor);
		int monitorHeight = Raylib.GetMonitorHeight(currentMonitor);
		Vector2 monitorPos = Raylib.GetMonitorPosition(currentMonitor);

		// Initialize desktop window.

#if DEBUG
		// == FORCE 1080p
		Raylib.SetConfigFlags(ConfigFlags.Msaa4xHint | ConfigFlags.VSyncHint | ConfigFlags.BorderlessWindowMode);
		Raylib.InitWindow(1920, 1080, GameConstants.GameName);
#else
		// == DEFAULT SETTINGS
		Raylib.SetConfigFlags(ConfigFlags.Msaa4xHint | ConfigFlags.VSyncHint | ConfigFlags.BorderlessWindowMode | ConfigFlags.FullscreenMode | ConfigFlags.ResizableWindow);
		Raylib.InitWindow(monitorWidth, monitorHeight, GameConstants.GameName);
#endif

		// == FORCE 1080p
		// Raylib.SetConfigFlags(ConfigFlags.Msaa4xHint | ConfigFlags.VSyncHint | ConfigFlags.BorderlessWindowMode);
		// Raylib.InitWindow(1920, 1080, GameConstants.GameName);

		Raylib.SetWindowPosition((int)monitorPos.X, (int)monitorPos.Y);
		Raylib.InitAudioDevice();


		// Initialize our shared game core.
		Acre.Init(new EngineConfig { EnableInspector = enableInspector, IsWeb = false, IsArcademia = isArcademia });

#if DEBUG
		// Load Core Assembly into scene manager
		SceneManager.LoadAssemblyIntoSceneMap(typeof(Acre).Assembly);

		// Load Example Scenes into scene manager
		SceneManager.LoadAssemblyIntoSceneMap(typeof(EasingsPlayground).Assembly);
#endif

		// Run the game.
		while (!Raylib.WindowShouldClose() && Acre.IsGameRunning)
		{
			Acre.Tick();
		}

		Raylib.CloseWindow();
	}
}