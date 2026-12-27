using System;

using ArcademiaEngine.Core;

using Raylib_cs;

public static class Transition
{
    private static Action? onMidpointReached;
    private static float timer;
    private static float duration;
    private static Color overlayColor;
    private static bool hasTriggeredCallback;

    public static bool IsTransitioning { get; private set; }

    /// <summary>
    /// Starts a screen fade transition.
    /// </summary>
    public static bool Begin(Action? onMidpoint = null, float transitionDuration = 1.0f, Color? color = null)
    {
        if (IsTransitioning) return false;

        IsTransitioning = true;
        onMidpointReached = onMidpoint;
        timer = 0f;
        duration = Math.Max(0.05f, transitionDuration); // Prevent division by zero
        overlayColor = color ?? Palette.Black;
        hasTriggeredCallback = false;

        return true;
    }

    public static void Update()
    {
        if (!IsTransitioning) return;

        timer += Time.DeltaTime;
        float halfDuration = duration / 2f;

        // Trigger the callback at the halfway mark (peak coverage)
        if (!hasTriggeredCallback && timer >= halfDuration)
        {
            hasTriggeredCallback = true;
            onMidpointReached?.Invoke();
            onMidpointReached = null; // Prevent stale reference leaks
        }

        // End transition
        if (timer >= duration)
        {
            IsTransitioning = false;
        }
        else
        {
            IsTransitioning = true;
        }
    }

    public static void Draw()
    {
        if (!IsTransitioning) return;

        // Progress normalized between 0.0 and 1.0
        float progress = Math.Clamp(timer / duration, 0f, 1f);

        // Sine wave peaking at 1.0 in the middle (progress = 0.5)
        float alphaNormalized = MathF.Sin(progress * MathF.PI);

        // Convert 0.0-1.0 float alpha to 0-255 byte alpha
        byte alphaByte = (byte)(alphaNormalized * 255);

        Color drawColor = new Color(overlayColor.R, overlayColor.G, overlayColor.B, alphaByte);

        Raylib.DrawRectangle(0, 0, Raylib.GetScreenWidth(), Raylib.GetScreenHeight(), drawColor);
    }
}