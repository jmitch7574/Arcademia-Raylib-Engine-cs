using System;
using System.Runtime.InteropServices.JavaScript;

using ArcademiaEngine.Core;
using ArcademiaEngine.Game;

using Raylib_cs;

namespace ArcademiaEngine.Web;

/// <summary>
/// Class for loading the web version of the engine.
/// </summary>
public partial class Program
{
    public static void Main()
    {
        // Web builds should be set at 720 to fit within styled 1080p websites.
        Raylib.SetConfigFlags(ConfigFlags.ResizableWindow | ConfigFlags.VSyncHint);
        Raylib.InitWindow(1280, 720, GameConstants.GameName);
        Raylib.SetTargetFPS(GameConstants.TargetFPS);

#if DEBUG
        Raylib.SetTargetFPS(0);
#endif

        Raylib.InitAudioDevice();

        // Initialise Launcher, enable IsWeb and force ImGui off 
        Acre.Init(new EngineConfig { EnableInspector = false, IsWeb = true });
    }

    // Web builds require updates and draws to go on a separate thread.
    [JSExport]
    public static void UpdateFrame()
    {
        try
        {
            // Perform an update tick.
            Acre.Tick();
        }
        catch (Exception ex)
        {
            Inspector.Error("WEB FATAL: " + ex);
            throw;
        }
    }
}