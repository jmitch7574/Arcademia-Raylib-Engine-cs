using System.Numerics;

using ArcademiaEngine.Core;
using ArcademiaEngine.Core.Text;

using ImGuiNET;

using Raylib_cs;

namespace ArcademiaEngine.Examples.Text;

/// <summary>
/// Example scene showing immediate-mode text draws and alignments.
/// </summary>
public class ExampleTextPlayground : Scene, ISceneInspector
{
    /// <summary>
    /// Scene viewport.
    /// </summary>
    readonly Viewport viewport = new(640, 360);

    /// <summary>
    /// The font used in this example scene.
    /// </summary>
    Font jersey;

    /// <summary>
    /// Text settings including font, size, and alignments.
    /// </summary>
    TextSettings textSettings;

    public ExampleTextPlayground() : base("ExampleTextPlayground")
    {
    }


    public override void SceneEnd()
    {
        // Load font at a large size to make scaling down sharp.
        jersey = Raylib.LoadFontEx("Resources/fonts/jersey_10.ttf", 80, null, 0);

        // Initialise default text settings.
        textSettings = new TextSettings()
        {
            FontSize = 20,
            Font = jersey,
            Color = Palette.White,
            HorizontalAlignment = Alignment.Start,
            VerticalAlignment = Alignment.Middle
        };
    }

    public override void SceneStart()
    {
        Raylib.UnloadFont(jersey);
    }


    public override void Draw()
    {
        viewport.Begin();
        Raylib.ClearBackground(Palette.Black);
        string message = "This\nis\ntext";

        // Draw Alignment Grid.
        Raylib.DrawLine(320, 0, 320, 360, Palette.Gray);
        Raylib.DrawLine(0, 180, 640, 180, Palette.Gray);

        // Draw Text.
        var combinations = Enum.GetValues<Alignment>()
            .SelectMany(c => Enum.GetValues<Alignment>(), (vertical, horizontal) => (Horizontal: horizontal, Vertical: vertical));

        int currentX = 0;
        int currentY = 0;
        foreach (var (horizontal, vertical) in combinations)
        {
            // Draw with the current alignment.
            ImmediateText.Draw(message, new Vector2(currentX, currentY), textSettings with { HorizontalAlignment = horizontal, VerticalAlignment = vertical });

            currentX += 320;

            if (currentX > 640)
            {
                currentX = 0;
                currentY += 180;
            }
        }

        viewport.End();
        viewport.Draw();
    }

    public void DrawInspector()
    {

        ImGui.SeparatorText("Text Settings");
        ImGui.InputInt("Font Size", ref textSettings.FontSize);
    }

    protected override void Update()
    {

    }
}