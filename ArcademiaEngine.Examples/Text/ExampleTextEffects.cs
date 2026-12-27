using System.Numerics;

using ArcademiaEngine.Core;
using ArcademiaEngine.Core.Text;

using ImGuiNET;

using Raylib_cs;

namespace ArcademiaEngine.Examples.Text;

/// <summary>
/// Demonstration of all the engine's available text effects defined under <see cref="Core.Engine.Text.Modifiers"/>.
/// </summary>
public class ExampleTextEffects : Scene, ISceneInspector
{
    /// <summary>
    /// Font used within the scene on all text.
    /// </summary>
    private Font jersey;

    /// <summary>
    /// Text settings for the left column (effect names).
    /// </summary>
    private TextSettings leftTextSettings;

    /// <summary>
    /// Text settings for the right column (effect text).
    /// </summary>
    private TextSettings rightTextSettings;

    /// <summary>
    /// How long transition effects like fade last for looping logic.
    /// </summary>
    private const float TransitionDuration = 10.0f;

    /// <summary>
    /// A list of effects to display.
    /// </summary>
    private readonly Dictionary<string, string> items = new()
{
    {"Color:", $"[color={Palette.Raylib.Red.ToHex()}]red[/color] [color={Palette.Raylib.Green.ToHex()}]green[/color] [color={Palette.Raylib.Blue.ToHex()}]blue[/color]"},
    {"Fade:", $"[fade InTime=0 OutTime={TransitionDuration}]Let there be fading[/fade]"},
    {"Glow:", "[glow Strength=1 radius=1.5]Shine!!! [color=#ff0000]all the colours!!![/color][/glow]"},
    {"Inheriting Glow:", "[rainbow][glow Strength=5 Radius=1.5 Inherit=true][color=#ffffff][outline color=#000000]The inheriting glow[/outline][/color][/glow][/rainbow]"},
    {"Outline:", "I love being [outline color=#ff0000]OUTLINED TEXT!!!![/outline] but what if I had a [highlight color=#0000ff]BIG BLUE HIGHLIGHT[/highlight]"},
    {"Rainbow:", "[rainbow]rainbows!!![/rainbow] and [rainbow Speed=0.5 Sat=0.2 Val=0.8]pastel rainbows!!!![/rainbow]"},
    {"Sparkle:", """[sparkle Freq=10 Colors="#d50000, #a04800, #570000"]Villains[/sparkle] and [sparkle Freq=5 Colors="#000f84, #00aeff, #00e1ff"]Heroes[/sparkle]"""},
    {"Sparkle (Outline & Fade):", $"""[fade InTime=0 OutTime={TransitionDuration}][outline color=#d50000][sparkle Freq=10 Colors="#d50000, #a04800, #570000"]Villains[/sparkle][/outline] and [outline color=#00e1ff][sparkle Freq=5 Colors="#000f84, #00aeff, #00e1ff"]Heroes[/sparkle][/outline][/fade]"""},
    {"Wave:", "[wave]im waving wave back[/wave]"},
    {"Wave (Sync):", "[wave Frequency=0 Speed=1 Amplitude=3]im waving in sync[/wave]"},
    {"Shake:", "[shake Amplitude=2]im shaking because im angry i think.[/shake]"},
    {"Shake (Slow):", "[shake Amplitude=2 Speed=0.01]im shaking but slower.[/shake]"},
    {"Shake + Sparkle:", """Im a [shake][outline color=#d50000][sparkle Freq=10 Colors="#d50000, #a04800, #570000"]Villain.[/sparkle][/outline][/shake]"""},
    {"Everything:", "[rainbow Speed=0.5 Sat=0.2 Val=0.8][wave][glow Strength=1.5]The Everything Text[/glow][/wave][/rainbow]"},
    {"Wave Transition:", "[wavetrans Start=360]I come in from the bottom[/wavetrans]"},
};

    private readonly List<RichText> textObjects = [];

    public ExampleTextEffects() : base("ExampleTextEffects")
    {
    }


    public override void SceneStart()
    {
        // Load Jersey Font.
        jersey = Raylib.LoadFontEx("Resources/fonts/jersey_10.ttf", 80, null, 0);

        // Define Text settings.
        leftTextSettings = new TextSettings()
        {
            FontSize = 20,
            Font = jersey,
            Color = Palette.White,
            HorizontalAlignment = Alignment.End,
            VerticalAlignment = Alignment.Middle
        };
        rightTextSettings = leftTextSettings with { HorizontalAlignment = Alignment.Start };

        int currentY = 30;

        int alignLeft = 250;
        int alignRight = 260;

        // Define some shorthand functions for positioning logic.
        void Increment() => currentY += 25;
        Vector2 GetPosLeft() => new(alignLeft, currentY);
        Vector2 GetPosRight() => new(alignRight, currentY);

        // Create all of our rich text objects.
        foreach (KeyValuePair<string, string> effect in items)
        {
            textObjects.Add(new(effect.Key, GetPosLeft(), leftTextSettings));
            textObjects.Add(new(effect.Value, GetPosRight(), rightTextSettings));
            Increment();
        }
    }

    public override void SceneEnd()
    {
        Raylib.UnloadFont(jersey);
    }

    public override void Draw()
    {
        Raylib.ClearBackground(Palette.CornflowerBlue);

        Raylib.BeginMode2D(GameCamera.CreateForRect(new Rectangle(0, 0, 768, 512), true));

        foreach (RichText textObject in textObjects)
        {
            // Draw rich text.
            textObject.Draw();

            // Loop transition effects.
            textObject.Lifetime %= TransitionDuration;
        }

        Raylib.EndMode2D();
    }

    protected override void Update()
    {

    }

    public void DrawInspector()
    {
        if (ImGui.Button("Reset Timer"))
        {
            foreach (RichText textObject in textObjects)
            {
                // Loop transition effects.
                textObject.Lifetime = 0;
            }
        }
    }
}