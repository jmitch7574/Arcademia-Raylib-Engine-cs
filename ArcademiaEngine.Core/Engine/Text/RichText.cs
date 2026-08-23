using System;
using System.Numerics;
using System.Timers;
using ArcademiaEngine.Core.Engine.Text.Modifiers;
using Raylib_cs;

namespace ArcademiaEngine.Core.Engine.Text;

public class RichText
{
    /// <summary>
    /// The rich text to be displayed. 
    /// </summary>
    public string Text
    {
        get;
        set
        {
            field = value;
            RichCharacters = RichTextParser.Parse(value);
            Lifetime = 0;
            UpdatePassData();
        }
    }

    /// <summary>
    /// Position of the rich text object
    /// </summary>
    public Vector2 Position;

    /// <summary>
    /// Settings used to draw rich text
    /// </summary>
    public TextSettings Settings;

    /// <summary>
    /// The processed list of rich characters to be drawn
    /// </summary>
    private List<RichChar> RichCharacters = [];

    private Vector2? ParentViewportSize;

    /// <summary>
    /// How long this rich text has been processing.
    /// </summary>
    public double Lifetime = 0.0f;

    /// <summary>
    /// The different passes required to draw certain text effects. Each pass draws the text to a custom render texture with a different Vertex Color encoded for the given shader to use.
    /// </summary>
    private enum DrawPassType
    {
        DEFAULT,    // Core Text Colour
        OUTLINE,    // Outline Text Colour
        GLOW        // Glow Text Colour
    }

    // Text Glow Pass Variables
    private Shader GlowShader;
    private Dictionary<GlowModifier, Viewport> GlowPasses = [];

    // Outline Pass Variables
    private Shader OutlineShader;
    private Dictionary<OutlineModifier, Viewport> OutlinePasses = [];

    public RichText(string text, Vector2 position, TextSettings settings, Vector2? parentViewportSize = null)
    {
        Text = text;
        Position = position;
        Settings = settings;
        ParentViewportSize = parentViewportSize;

        GlowShader = Raylib.LoadShader("", $"{Resources.GetResourcePath()}/shaders/text_glow.fs");
        OutlineShader = Raylib.LoadShader("", $"{Resources.GetResourcePath()}/shaders/text_outline.fs");

        UpdatePassData();
    }

    ~RichText()
    {
        Raylib.UnloadShader(GlowShader);
        Raylib.UnloadShader(OutlineShader);
    }

    /// <summary>
    /// Create the viewports necessary for rendering all the passes required by TextEffects
    /// </summary>
    private void UpdatePassData()
    {
        if (ParentViewportSize == null) return;

        int viewportX = (int)ParentViewportSize.Value.X;
        int viewportY = (int)ParentViewportSize.Value.Y;

        List<GlowModifier> UniqueGlowModifiers = RichCharacters.SelectMany(rc => rc.ActiveEffects).OfType<GlowModifier>().Distinct().ToList();
        List<OutlineModifier> UniqueOutlineModifiers = RichCharacters.SelectMany(rc => rc.ActiveEffects).OfType<OutlineModifier>().Distinct().ToList();

        GlowPasses = [];
        OutlinePasses = [];

        foreach (GlowModifier mod in UniqueGlowModifiers)
        {
            GlowPasses[mod] = new Viewport(viewportX, viewportY);
        }

        foreach (OutlineModifier mod in UniqueOutlineModifiers)
        {
            OutlinePasses[mod] = new Viewport(viewportX, viewportY);
        }
    }

    /// <summary>
    /// Draws Rich Text to screen
    /// </summary>
    public void Draw()
    {
        Raylib.SetTextureFilter(Settings.Font.Texture, TextureFilter.Point);
        float spacing = MathF.Floor(Settings.FontSize / 10f);

        // Split Rich Characters into lines
        List<List<RichChar>> lines = new();
        List<RichChar> currentLine = new();

        // Calculate Lifetime
        Lifetime += Raylib.GetFrameTime();

        foreach (var rc in RichCharacters)
        {
            if (rc.Character == '\n')
            {
                lines.Add(currentLine);
                currentLine = new();
            }
            else
            {
                currentLine.Add(rc);
            }
        }
        if (currentLine.Count > 0) lines.Add(currentLine);

        // Calculate the top Y position of the text block
        float totalHeight = lines.Count * Settings.FontSize + (lines.Count - 1) * spacing;
        float blockStartY = Settings.VerticalAlignment switch
        {
            Alignment.Start => Position.Y,
            Alignment.Middle => Position.Y - (totalHeight / 2f),
            Alignment.End => Position.Y - totalHeight,
            _ => Position.Y
        };


        foreach (var glowPass in GlowPasses)
        {
            glowPass.Value.Begin();
            DrawPass(lines, totalHeight, blockStartY, spacing, glowPass.Key);
            glowPass.Value.End();

            int glowRadiusLoc = Raylib.GetShaderLocation(GlowShader, "glowRadius");
            Raylib.SetShaderValue(GlowShader, glowRadiusLoc, glowPass.Key.Radius, ShaderUniformDataType.Float);

            int glowStrengthLoc = Raylib.GetShaderLocation(GlowShader, "glowStrength");
            Raylib.SetShaderValue(GlowShader, glowStrengthLoc, glowPass.Key.Strength, ShaderUniformDataType.Float);

            int renderSizeLoc = Raylib.GetShaderLocation(GlowShader, "renderSize");
            Vector2 size = new(glowPass.Value.Width, glowPass.Value.Height);
            Raylib.SetShaderValue(GlowShader, renderSizeLoc, size, ShaderUniformDataType.Vec2);

            Raylib.BeginShaderMode(GlowShader);
            glowPass.Value.Draw();
            Raylib.EndShaderMode();
        }

        foreach (var outlinePass in OutlinePasses)
        {
            outlinePass.Value.Begin();
            DrawPass(lines, totalHeight, blockStartY, spacing, outlinePass.Key);
            outlinePass.Value.End();

            int outlineSizeLoc = Raylib.GetShaderLocation(OutlineShader, "outlineSize");
            Raylib.SetShaderValue(OutlineShader, outlineSizeLoc, outlinePass.Key.Size, ShaderUniformDataType.Float);

            int outlineColorLoc = Raylib.GetShaderLocation(OutlineShader, "outlineColor");
            Raylib.SetShaderValue(OutlineShader, outlineColorLoc, ColorModifier.ColorToVector4(outlinePass.Key.GetColor()), ShaderUniformDataType.Vec4);

            int renderSizeLoc = Raylib.GetShaderLocation(OutlineShader, "renderSize");
            Vector2 size = new(outlinePass.Value.Width, outlinePass.Value.Height);
            Raylib.SetShaderValue(OutlineShader, renderSizeLoc, size, ShaderUniformDataType.Vec2);

            Raylib.BeginShaderMode(OutlineShader);
            outlinePass.Value.Draw();
            Raylib.EndShaderMode();
        }

        DrawPass(lines, totalHeight, blockStartY, spacing);
    }

    /// <summary>
    /// Draw all characters.
    /// </summary>
    /// <param name="lines">Rich Character lines to draw.</param>
    /// <param name="totalHeight">Total height of the body.</param>
    /// <param name="blockStartY">Y position the pass starts at.</param>
    /// <param name="spacing">Text Spacing.</param>
    /// <param name="targetEffect">Target rich characters with this specific text effect, if null then draw every character.</param>
    private void DrawPass(List<List<RichChar>> lines, float totalHeight, float blockStartY, float spacing, TextEffect? targetEffect = null)
    {
        // Index Tracking
        int globalCharIndex = 0;
        int totalChars = RichCharacters.Count;

        // Iterate through each line
        for (int lineIndex = 0; lineIndex < lines.Count; lineIndex++)
        {
            List<RichChar> line = lines[lineIndex];

            // Measure line width
            string lineText = new string(line.Select(c => c.Character).ToArray());
            Vector2 lineSize = Raylib.MeasureTextEx(Settings.Font, lineText, Settings.FontSize, spacing);

            // Calculate Line Position
            float currentX = Settings.HorizontalAlignment switch
            {
                Alignment.Start => Position.X,
                Alignment.Middle => Position.X - (lineSize.X / 2f),
                Alignment.End => Position.X - lineSize.X,
                _ => Position.X
            };

            // Offset Y by line index
            float currentY = blockStartY + (lineIndex * (Settings.FontSize + spacing));

            // Iterate and draw characters
            for (int c = 0; c < line.Count; c++)
            {
                RichChar richChar = line[c];
                char singleChar = richChar.Character;

                CharFX fx = new CharFX
                {
                    Char = singleChar,
                    GlyphIndexLine = c,
                    GlyphIndex = globalCharIndex,
                    GlyphCount = totalChars,
                    Time = (float)Lifetime,
                    Offset = Vector2.Zero,
                    Color = Settings.Color,
                    Alpha = 255,
                    Visible = true
                };

                // Apply all active effects for this character
                foreach (var effect in richChar.ActiveEffects)
                {
                    effect.Modify(ref fx);
                }

                string singleCharStr = fx.Char.ToString();

                if (targetEffect != null)
                {
                    if (!richChar.ActiveEffects.Contains(targetEffect)) fx.Visible = false;
                }

                // Draw Character
                if (fx.Visible)
                {
                    Vector2 drawPos = new Vector2(
                        (int)(currentX + fx.Offset.X),
                        (int)(currentY + fx.Offset.Y)
                    );


                    Raylib.DrawTextEx(
                        Settings.Font,
                        singleCharStr,
                        drawPos,
                        Settings.FontSize,
                        spacing,
                        fx.Color with { A = (byte)fx.Alpha }
                    );
                }

                // Move X along by character width
                float charWidth = Raylib.MeasureTextEx(Settings.Font, singleCharStr, Settings.FontSize, spacing).X;
                currentX += charWidth + spacing;

                globalCharIndex++;
            }
        }

    }
}