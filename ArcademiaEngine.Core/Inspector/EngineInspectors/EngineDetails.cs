using System.Diagnostics;
using System.Numerics;
using System.Runtime.InteropServices;

using ImGuiNET;

using Raylib_cs;

namespace ArcademiaEngine.Core;

/// <summary>
/// Draws details abotu the engine
/// </summary>
public sealed class EngineDetails() : InspectorTab("Engine")
{
    private const int MinFps = 15;
    private const int UncappedFps = 360;

    private static int targetFps = Raylib.GetMonitorRefreshRate(Raylib.GetCurrentMonitor());
    private static bool enableVsync = true;

    private readonly Process GameProcess = Process.GetCurrentProcess();
    private const int bytesToMB = 1048576;

    private static int currentResolutionOption = 0;
    string[] resolutionLabels = Engine.resolutions.Select(r => r.Label).ToArray();

    protected override void DrawInspectorItems()
    {
        ImGui.Text($"{DateTime.Now:t}");

        // Engine and packages versions.
        ImGui.SeparatorText("Arcademia Cross Platform Raylib Engine (ACRE)");
        ImGui.Text($"Engine Version: {Engine.EngineVersion}");
        ImGui.Text($"{RuntimeInformation.FrameworkDescription}");
        ImGui.Text($"Raylib v{Raylib.RAYLIB_VERSION}");
        ImGui.Text($"DearImGui v{ImGui.GetVersion()}");

        // Draw internal details.
        ImGui.SeparatorText("Engine Details");
        ImGui.Text($"Arcademia Mode: {Engine.IsArcademia()}");
        ImGui.Text($"Web Mode: {Engine.IsWeb()}"); // NOTE: Technically redundant since ImGui is always disabled on web for now.

        // Screen Size, Resolution, Fullscreening, and Viewport Size
        ImGui.SeparatorText("Resolution");

        ImGui.Text($"Current Screen Size: {Raylib.GetScreenWidth()}x{Raylib.GetScreenHeight()}");
        ImGui.Text($"Screen Aspect Ratio: {Engine.Aspect}");
        ImGui.Text($"Viewport Resolution: {Viewport.MainViewport.Width}x{Viewport.MainViewport.Height}");
        if (ImGui.Button(Engine.Fullscreen ? "Exit Fullscreen" : "Enter Fullscreen"))
        {
            Engine.SetFullscreen(!Engine.Fullscreen);
        }
        ImGui.Separator();
        ImGui.TextColored(Raylib.ColorNormalize(Engine.Fullscreen ? Palette.Raylib.Red : Palette.White), $"Windowed Resolution: {Engine.WindowedResolution.X}x{Engine.WindowedResolution.Y}");

        if (ImGui.Combo("Resolution Options", ref currentResolutionOption, resolutionLabels, resolutionLabels.Length))
        {
            Vector2 newRes = new(Engine.resolutions[currentResolutionOption].Width, Engine.resolutions[currentResolutionOption].Height);
            Engine.SetResolution(newRes);
        }

        // Performance
        ImGui.SeparatorText("Performance");

        ImGui.Text($"FPS: {float.Floor(1 / Time.DeltaTime)}");

        // Dynamic FPS limiter slider.
        string format = targetFps >= UncappedFps ? "Uncapped" : "%d FPS";
        if (ImGui.SliderInt("Target FPS", ref targetFps, MinFps, UncappedFps, format))
        {
            Raylib.SetTargetFPS(targetFps >= UncappedFps ? 0 : targetFps);
        }

        // Vsync Checkbox.
        if (ImGui.Checkbox("VSync", ref enableVsync))
        {
            if (enableVsync) Raylib.SetWindowState(ConfigFlags.VSyncHint);
            else Raylib.ClearWindowState(ConfigFlags.VSyncHint);
        }

        ImGui.InputFloat("Time Scale: ", ref Time.TimeScale, 0.05f);

        ImGui.Separator();

        ImGui.Text($"Total Memory Assigned to Dotnet Process: {GameProcess.PrivateMemorySize64 / bytesToMB} MB");
        ImGui.Text($"Total Memory Used: {GC.GetTotalMemory(false) / bytesToMB} MB");

        ImGui.Separator();

        ImGui.Text("Profiler:");

        Color textColor(double time) => time switch
        {
            <= 0.1 => Palette.Raylib.Green,
            < 1 => Palette.Raylib.Yellow,
            _ => Palette.Raylib.Red
        };

        foreach (var pair in Profiler.Timings)
        {
            string text = $"{pair.Key}: {pair.Value:F2} ms";
            ImGui.TextColored(Raylib.ColorNormalize(textColor(pair.Value)), text);
        }
    }
}