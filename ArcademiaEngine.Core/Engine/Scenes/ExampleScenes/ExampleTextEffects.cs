using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Timers;
using ArcademiaEngine.Core.Engine.Text;
using ImGuiNET;
using Raylib_cs;

public class ExampleTextEffects : Scene, ISceneInspector
{
    Viewport vp;

    Font Jersey;

    TextSettings LeftTextSettings;
    TextSettings RightTextSettings;

    private const float TransitionDurations = 10.0f;

    private readonly Dictionary<string, string> Items = new()
    {
        {"Color:", """<color value="#ff0000">red</color> <color value="#00ff00">green</color> <color value="#0000ff">blue</color>"""},
        {"Fade:", $"""<fade InTime="0" OutTime="{TransitionDurations}">Let there be fading</fade>"""},
        {"Glow:", $"""<glow Strength="1.5">Shine!!! <color value="#ff0000">all the colours!!!</color></glow>"""},
        {"Item:", """Bring me <item>five billion monies</item>"""},
        {"Outline:", """I love being <outline color="#ff0000">OUTLINED TEXT!!!!</outline> but what if I had a <outline Size="5" color="#0000ff">BIG BLUE OUTLINE</outline>"""},
        {"Rainbow:", """<rainbow>rainbows!!!</rainbow> and <rainbow Speed="0.5" Sat="0.2" Val="0.8">pastel rainbows!!!!</rainbow>"""},
        {"Sparkle:", """<sparkle Freq="10" Colors="#d50000, #a04800, #570000">Villains</sparkle> and <sparkle Freq="5" Colors="#000f84, #00aeff, #00e1ff">Heroes</sparkle>"""},
        {"Sparkle (Outline):", """<outline color="#d50000"><sparkle Freq="10" Colors="#d50000, #a04800, #570000">Villains</sparkle></outline> and <outline color="#00e1ff"><sparkle Freq="5" Colors="#000f84, #00aeff, #00e1ff">Heroes</sparkle></outline>"""},
        {"Wave:", "<wave>im waving wave back</wave>"},
        {"Everything:", """<rainbow Speed="0.5" Sat="0.2" Val="0.8"><wave><glow Strength="1.5">The Everything Text</glow></wave></rainbow>"""},
    };

    readonly List<RichText> TextObjects = [];

    public ExampleTextEffects() : base("ExampleTextEffects")
    {
        vp = new Viewport(1280, 720);

        Jersey = Raylib.LoadFontEx("Resources/fonts/jersey_10.ttf", 80, null, 0);

        LeftTextSettings = new TextSettings()
        {
            FontSize = 20,
            Font = Jersey,
            Color = Color.Gray,
            HorizontalAlignment = Alignment.End,
            VerticalAlignment = Alignment.Middle
        };
        RightTextSettings = LeftTextSettings with { Color = Color.White, HorizontalAlignment = Alignment.Start };

        int currentY = 30;

        int alignLeft = 150;
        int alignRight = 160;

        void Increment() => currentY += 25;
        Vector2 GetPosLeft() => new(alignLeft, currentY);
        Vector2 GetPosRight() => new(alignRight, currentY);

        foreach (KeyValuePair<string, string> effect in Items)
        {
            TextObjects.Add(new(effect.Key, GetPosLeft(), LeftTextSettings));
            TextObjects.Add(new(effect.Value, GetPosRight(), RightTextSettings));
            Increment();
        }
    }

    public override void Draw()
    {
        foreach (RichText textObject in TextObjects)
        {
            textObject.ViewportDraw();
        }

        vp.Begin();
        Raylib.ClearBackground(Color.Black);

        foreach (RichText textObject in TextObjects)
        {
            textObject.Draw();
            textObject.Lifetime %= TransitionDurations;
        }

        vp.End();
        vp.Draw();
    }

    public void DrawInspector()
    {

    }

    protected override void Update()
    {

    }
}