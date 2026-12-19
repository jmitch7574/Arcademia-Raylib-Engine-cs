using Raylib_cs;

namespace ArcademiaEngine.Core;

public static class Time
{
    private const float MaxDeltaTime = 0.1f;

    public static float TimeScale = 1.0f;

    public static float UnscaledDeltaTime { get; private set; } = 0f;

    public static float DeltaTime { get; private set; } = 0f;

    public static float UnscaledGameTime { get; private set; } = 0f;

    public static float GameTime { get; private set; } = 0f;

    private static float freezeTime = 0;


    public static void Update()
    {
        // Get the raw time since last frame.
        float rawDelta = Raylib.GetFrameTime();

        // Prevent large delta times caused by stutters or freezes.
        float destutteredDelta = float.Min(MaxDeltaTime, rawDelta);

        // Set the public delta time variables.
        DeltaTime = destutteredDelta * TimeScale;
        UnscaledDeltaTime = destutteredDelta;

        // Set game time values.
        UnscaledGameTime += UnscaledDeltaTime;
        GameTime += DeltaTime;

        freezeTime = float.Max(0, freezeTime - UnscaledDeltaTime);
    }

    public static void AddFreezeTime(float i)
    {
        freezeTime += i;
    }

    public static bool IsFreezeFrame()
    {
        return freezeTime > 0;
    }
}