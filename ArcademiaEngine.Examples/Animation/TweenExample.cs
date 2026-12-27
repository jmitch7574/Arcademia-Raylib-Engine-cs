using System.Numerics;

using ArcademiaEngine.Core;
using ArcademiaEngine.Core.Text;
using ArcademiaEngine.Core.Tweening;

using Raylib_cs;

namespace ArcademiaEngine.Examples.Animation;


public class TweenExample() : Scene("Tween Example")
{
    Tween unlimitedBounceTween;
    int unlimitedBounceCount;
    Vector2 unlimitedBouncePosition;
    Color unlimitedBounceColor;

    Tween limitedBounceTween;
    int limitedBounceCount;
    Vector2 limitedBouncePosition;


    public override void SceneStart()
    {
        unlimitedBounceCount = 0;
        unlimitedBounceTween = new Tween(
            2,                          // Tween loop lasts 2 seconds.
            Tween.TweenLoop.PingPong,   // Loop should reverse at its peak back to 0
            -1                          // -1 means unlimited loops
        );

        unlimitedBounceTween.AddClip(
            new Vector2(-100, 0),             // Initial Position
            new Vector2(-100, -200),          // End Position
            Vector2.Lerp,                     // Lerping Function
            Easings.OutCubic,                 // Easing Function
            v => unlimitedBouncePosition = v  // Setter
        );

        unlimitedBounceTween.AddClip(
            Palette.Raylib.Red,
            Palette.Raylib.Green,
            Color.Lerp,
            Easings.OutCubic,
            v => unlimitedBounceColor = v
        );

        unlimitedBounceTween.OnLoopCompleted += () => unlimitedBounceCount++;

        limitedBounceCount = 0;
        limitedBounceTween = new Tween(2, Tween.TweenLoop.PingPong, 10);
        limitedBounceTween.AddClip(new Vector2(100, 0), new Vector2(100, -200), Vector2.Lerp, Easings.OutCubic, v => limitedBouncePosition = v);
        limitedBounceTween.OnLoopCompleted += () => limitedBounceCount++;
    }

    public override void SceneEnd()
    {

    }

    protected override void Update()
    {
        unlimitedBounceTween.Update(Time.DeltaTime);
        limitedBounceTween.Update(Time.DeltaTime);
    }

    public override void Draw()
    {
        Camera2D camera = new Camera2D
        {
            Offset = new Vector2(Viewport.MainViewport.Width / 2, Viewport.MainViewport.Height / 2),
            Zoom = 2
        };

        Raylib.BeginMode2D(camera);

        Raylib.ClearBackground(new Color(100, 149, 237));

        Raylib.DrawCircleV(unlimitedBouncePosition, 5, unlimitedBounceColor);
        ImmediateText.Draw($"Unlimited", new Vector2(-100, 50), new TextSettings { Color = Palette.White, FontSize = 20, HorizontalAlignment = Alignment.Middle });
        ImmediateText.Draw($"{unlimitedBounceCount}", new Vector2(-100, 80), new TextSettings { Color = Palette.White, FontSize = 20, HorizontalAlignment = Alignment.Middle });

        Raylib.DrawCircleV(limitedBouncePosition, 5, Palette.Raylib.Yellow);
        ImmediateText.Draw($"Limited", new Vector2(100, 50), new TextSettings { Color = Palette.White, FontSize = 20, HorizontalAlignment = Alignment.Middle });
        ImmediateText.Draw($"{limitedBounceCount} / 10", new Vector2(100, 80), new TextSettings { Color = Palette.White, FontSize = 20, HorizontalAlignment = Alignment.Middle });

        Raylib.DrawLineV(new Vector2(-1000, 5f), new Vector2(1000, 5f), Palette.White);

        Raylib.EndMode2D();


    }
}