using System.Numerics;

using ArcademiaEngine.Core;
using ArcademiaEngine.Core.Text;

using Raylib_cs;

namespace ArcademiaEngine.Examples.Text;

/// <summary>
/// Demonstration of all the engine's available text effects defined under <see cref="Core.Engine.Text.Modifiers"/>.
/// </summary>
public class ExampleTextEffects : Scene
{
    /// <summary>
    /// Scene viewport.
    /// </summary>
    readonly Viewport viewport = new(640, 360);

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
    /// <returns></returns>
    private readonly Dictionary<string, string> items = new()
    {
        {"Color:", """<color value="#ff0000">red</color> <color value="#00ff00">green</color> <color value="#0000ff">blue</color>"""},
        {"Fade:", $"""<fade InTime="0" OutTime="{TransitionDuration}">Let there be fading</fade>"""},
        {"Glow:", $"""<glow Strength="1.5">Shine!!! <color value="#ff0000">all the colours!!!</color></glow>"""},
        {"Item:", """Bring me <item>five billion monies</item>"""},
        {"Outline:", """I love being <outline color="#ff0000">OUTLINED TEXT!!!!</outline> but what if I had a <outline Size="5" color="#0000ff">BIG BLUE OUTLINE</outline>"""},
        {"Rainbow:", """<rainbow>rainbows!!!</rainbow> and <rainbow Speed="0.5" Sat="0.2" Val="0.8">pastel rainbows!!!!</rainbow>"""},
        {"Sparkle:", """<sparkle Freq="10" Colors="#d50000, #a04800, #570000">Villains</sparkle> and <sparkle Freq="5" Colors="#000f84, #00aeff, #00e1ff">Heroes</sparkle>"""},
        {"Sparkle (Outline):", """<outline color="#d50000"><sparkle Freq="10" Colors="#d50000, #a04800, #570000">Villains</sparkle></outline> and <outline color="#00e1ff"><sparkle Freq="5" Colors="#000f84, #00aeff, #00e1ff">Heroes</sparkle></outline>"""},
        {"Wave:", "<wave>im waving wave back</wave>"},
        {"Everything:", """<rainbow Speed="0.5" Sat="0.2" Val="0.8"><wave><glow Strength="1.5">The Everything Text</glow></wave></rainbow>"""},
    };

    private readonly List<RichText> textObjects = [];

    public ExampleTextEffects() : base("ExampleTextEffects")
    {
        // Load Jersey Font.
        jersey = Raylib.LoadFontEx("Resources/fonts/jersey_10.ttf", 80, null, 0);

        // Define Text settings.
        leftTextSettings = new TextSettings()
        {
            FontSize = 20,
            Font = jersey,
            Color = Color.Gray,
            HorizontalAlignment = Alignment.End,
            VerticalAlignment = Alignment.Middle
        };
        rightTextSettings = leftTextSettings with { Color = Color.White, HorizontalAlignment = Alignment.Start };

        int currentY = 30;

        int alignLeft = 150;
        int alignRight = 160;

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

    public override void Draw()
    {
        foreach (RichText textObject in textObjects)
        {
            // Predraw rich text effects.
            textObject.ViewportDraw();
        }

        viewport.Begin();
        Raylib.ClearBackground(Color.Black);

        foreach (RichText textObject in textObjects)
        {
            // Draw rich text.
            textObject.Draw();

            // Loop transition effects.
            textObject.Lifetime %= TransitionDuration;
        }

        viewport.End();
        viewport.Draw();
    }

    protected override void Update()
    {

    }
}