using System.Diagnostics;

using Raylib_cs;

public static class Profiler
{
    private static readonly Dictionary<string, double> timings = new();

    // Tracks active stopwatches that are currently running
    private static readonly Dictionary<string, Stopwatch> activeTimers = new();

    public static IReadOnlyDictionary<string, double> Timings => timings;

    [Conditional("DEBUG")]
    public static void BeginFrame()
    {
        timings.Clear();
    }

    /// <summary>
    /// Manually starts a timer without needing a using block.
    /// </summary>
    [Conditional("DEBUG")]
    public static void Start(string name)
    {
#if DEBUG
        if (!activeTimers.TryGetValue(name, out var sw))
        {
            sw = new Stopwatch();
            activeTimers[name] = sw;
        }
        sw.Restart();
#endif
    }

    /// <summary>
    /// Manually stops a timer and records its elapsed time.
    /// </summary>
    [Conditional("DEBUG")]
    public static void End(string name)
    {
#if DEBUG
        if (activeTimers.TryGetValue(name, out var sw))
        {
            sw.Stop();
            timings[name] = sw.Elapsed.TotalMilliseconds;
        }
#endif
    }

    [Conditional("DEBUG")]
    public static void DrawOverlay(int x, int y, int fontSize = 10)
    {
        Raylib.DrawRectangle(x - 5, y - 5, 250, (timings.Count + 1) * (fontSize + 4) + 10, new Color(0, 0, 0, 150));
        Raylib.DrawText("--- PERFORMANCE ---", x, y, fontSize, Palette.Raylib.Yellow);
        y += fontSize + 8;

        foreach (var pair in timings)
        {
            string text = $"{pair.Key}: {pair.Value:F2} ms";
            Raylib.DrawText(text, x, y, fontSize, Palette.Raylib.Green);
            y += fontSize + 4;
        }
    }
}