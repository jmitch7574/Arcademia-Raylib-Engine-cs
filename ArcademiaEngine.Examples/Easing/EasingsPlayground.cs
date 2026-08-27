using System.Numerics;

using ArcademiaEngine.Core;

using Raylib_cs;

namespace ArcademiaEngine.Examples.Easing;

/// <summary>
/// Class to demonstrate all the easings functions available in <see cref="Easings"/>.
/// /// </summary>
public class EasingsPlayground : Scene
{
    /// <summary>
    /// Scene viewport.
    /// </summary>
    readonly Viewport viewport;

    /// <summary>
    /// Oscillation Time.
    /// </summary>
    private float oscilTime = 0;

    /// <summary>
    /// Collection of all our easing functions.
    /// </summary>
    private readonly Dictionary<string, Func<float, float>> easingsDict = new()
    {
        { "Linear", Easings.Linear },
        { "InSine", Easings.InSine },
        { "OutSine", Easings.OutSine },
        { "InOutSine", Easings.InOutSine },
        { "InExpo", Easings.InExpo },
        { "OutExpo", Easings.OutExpo },
        { "InOutExpo", Easings.InOutExpo },
        { "InQuad", Easings.InQuad },
        { "OutQuad", Easings.OutQuad },
        { "InOutQuad", Easings.InOutQuad },
        { "InCubic", Easings.InCubic },
        { "OutCubic", Easings.OutCubic },
        { "InOutCubic", Easings.InOutCubic },
        { "InQuart", Easings.InQuart },
        { "OutQuart", Easings.OutQuart },
        { "InOutQuart", Easings.InOutQuart },
        { "InQuint", Easings.InQuint },
        { "OutQuint", Easings.OutQuint },
        { "InOutQuint", Easings.InOutQuint },
        { "InCirc", Easings.InCirc },
        { "OutCirc", Easings.OutCirc },
        { "InOutCirc", Easings.InOutCirc },
        { "InElastic", Easings.InElastic },
        { "OutElastic", Easings.OutElastic },
        { "InOutElastic", Easings.InOutElastic },
        { "InBack", Easings.InBack },
        { "OutBack", Easings.OutBack },
        { "InOutBack", Easings.InOutBack },
        { "InBounce", Easings.InBounce },
        { "OutBounce", Easings.OutBounce },
        { "InOutBounce", Easings.InOutBounce },
    };

    public EasingsPlayground()
        : base("EasingsPlayground")
    {
        viewport = new Viewport(640, 360);
    }

    protected override void Update()
    {
        // Convert the scenes lifetime into an oscillation time for our easings linearly going from 0-1-0 and looping.
        if ((int)Lifetime == 0)
        {
            oscilTime = (Lifetime % 1);
        }
        else if ((int)Lifetime == 1)
        {
            oscilTime = 1 - (Lifetime % 1);
        }
        else if ((int)Lifetime == 2)
        {
            oscilTime = 0;
        }
        else
        {
            Lifetime = 0;
        }
    }

    public override void Draw()
    {
        // There are 31 functions in Easings.cs, 30 excluding Linear.
        // Linear shall be at the top, with a 5x6 grid underneath.

        viewport.Begin();

        Raylib.ClearBackground(Color.Black);

        Raylib.DrawText("Easings", 5, 5, 10, Color.White);

        DrawEasing("Linear", easingsDict["Linear"], new Vector2(5, 20));

        for (int i = 1; i < easingsDict.Count; i++)
        {
            int realIndex = i - 1;

            KeyValuePair<string, Func<float, float>> easingFunc = easingsDict.ElementAt(i);

            int posX = 5 + (100 * (realIndex % 6));
            int posY = 50 * ((int)(realIndex / 6) + 1);

            DrawEasing(easingFunc.Key, easingFunc.Value, new Vector2(posX, posY));
        }

        viewport.End();
        viewport.Draw();
    }

    void DrawEasing(string easingName, Func<float, float> func, Vector2 position)
    {
        Raylib.DrawText(easingName, (int)position.X, (int)position.Y, 10, Color.White);
        Raylib.DrawLine(
            (int)position.X,
            (int)(position.Y + 25),
            (int)(position.X + 60),
            (int)(position.Y + 25),
            Color.White
        );
        Raylib.DrawCircle(
            (int)(position.X + (60 * func(oscilTime))),
            (int)(position.Y + 25),
            5,
            Color.Red
        );
    }

    public override bool Equals(object? obj)
    {
        return obj is EasingsPlayground playground &&
               oscilTime == playground.oscilTime;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(oscilTime);
    }
}