using System.Numerics;

using ArcademiaEngine.Core;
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


		// Initialize desktop window.

#if DEBUG
		// == FORCE 1080p
		Raylib.SetConfigFlags(ConfigFlags.Msaa4xHint | ConfigFlags.VSyncHint | ConfigFlags.BorderlessWindowMode);
		Raylib.InitWindow(1920, 1080, GameConstants.GameName);
		Engine.WindowedResolution = new Vector2(1920, 1080);
		Engine.Fullscreen = false;
#else
		// == DEFAULT SETTINGS
		Raylib.SetConfigFlags(ConfigFlags.Msaa4xHint | ConfigFlags.VSyncHint | ConfigFlags.BorderlessWindowMode | ConfigFlags.FullscreenMode);
		Raylib.InitWindow(1, 1, GameConstants.GameName);

		Engine.WindowedResolution = new Vector2(Raylib.GetScreenWidth(), Raylib.GetScreenHeight());
		Engine.Fullscreen = true;
#endif

		Raylib.InitAudioDevice();


		// Initialize our shared game core.
		Acre.Init(new EngineConfig { EnableInspector = enableInspector, IsWeb = false, IsArcademia = isArcademia });

#if DEBUG
		// Load Core Assembly into scene manager
		SceneManager.LoadAssemblyIntoSceneMap(typeof(Acre).Assembly);

		// Load Example Scenes into scene manager
		SceneManager.LoadAssemblyIntoSceneMap(typeof(ArcademiaEngine.Examples.Animation.EasingsPlayground).Assembly);
#endif

		// Run the game.
		while (!Raylib.WindowShouldClose() && Acre.IsGameRunning)
		{
			Acre.Tick();
		}

		Raylib.CloseWindow();
	}
}