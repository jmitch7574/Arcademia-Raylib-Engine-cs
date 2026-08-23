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

    // Text Info

    /// <summary>
    /// The extra space between characters
    /// </summary>
    float Spacing => Settings.FontSize / 10f;

    /// <summary>
    /// The Rich Characters split into Lines
    /// </summary>
    List<List<RichChar>> Lines
    {
        get
        {
            List<List<RichChar>> lines = new();
            List<RichChar> currentLine = new();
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

            return lines;
        }
    }

    /// <summary>
    /// Total Height of the text block
    /// </summary>
    float TotalHeight => Lines.Count * Settings.FontSize + (Lines.Count - 1) * Spacing;

    /// <summary>
    /// The Size of all the Viewports in this RichText
    /// </summary>
    private Vector2 ViewportSize;

    // Text Glow Pass Variables
    private Shader GlowShader;
    private Dictionary<GlowModifier, Viewport> GlowPasses = [];

    // Outline Pass Variables
    private Shader OutlineShader;
    private Dictionary<OutlineModifier, Viewport> OutlinePasses = [];

    // Main Drawing Viewport
    private Viewport MainViewport;

    public RichText(string text, Vector2 position, TextSettings settings)
    {
        Text = text;
        Position = position;
        Settings = settings;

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
        int viewportX = Raylib.GetScreenWidth();
        int viewportY = Raylib.GetScreenHeight();

        List<GlowModifier> UniqueGlowModifiers = RichCharacters.SelectMany(rc => rc.ActiveEffects).OfType<GlowModifier>().Distinct().ToList();
        List<OutlineModifier> UniqueOutlineModifiers = RichCharacters.SelectMany(rc => rc.ActiveEffects).OfType<OutlineModifier>().Distinct().ToList();

        GlowPasses = [];
        OutlinePasses = [];

        foreach (GlowModifier mod in UniqueGlowModifiers)
        {
            GlowPasses[mod] = new(viewportX, viewportY);
        }

        foreach (OutlineModifier mod in UniqueOutlineModifiers)
        {
            OutlinePasses[mod] = new(viewportX, viewportY);
        }

        MainViewport = new(viewportX, viewportY);

        ViewportSize = new(viewportX, viewportY);
    }

    /// <summary>
    /// Draw to all necessary viewports before 
    /// </summary>
    public void ViewportDraw()
    {
        Raylib.SetTextureFilter(Settings.Font.Texture, TextureFilter.Point);

        // Calculate Lifetime
        Lifetime += Raylib.GetFrameTime();

        foreach (var glowPass in GlowPasses)
        {
            glowPass.Value.Begin();
            DrawPass(glowPass.Key);
            glowPass.Value.End();


        }

        foreach (var outlinePass in OutlinePasses)
        {
            outlinePass.Value.Begin();
            DrawPass(outlinePass.Key);
            outlinePass.Value.End();
        }

        MainViewport.Begin();
        DrawPass();
        MainViewport.End();
    }

    /// <summary>
    /// Draws Rich Text to screen
    /// </summary>
    public void Draw()
    {
        Rectangle destRect = new Rectangle(
            Position.X - ViewportSize.X / 2f,
            Position.Y - ViewportSize.Y / 2f,
            ViewportSize.X,
            ViewportSize.Y
        );

        foreach (var glowPass in GlowPasses)
        {
            int glowRadiusLoc = Raylib.GetShaderLocation(GlowShader, "glowRadius");
            Raylib.SetShaderValue(GlowShader, glowRadiusLoc, glowPass.Key.Radius, ShaderUniformDataType.Float);

            int glowStrengthLoc = Raylib.GetShaderLocation(GlowShader, "glowStrength");
            Raylib.SetShaderValue(GlowShader, glowStrengthLoc, glowPass.Key.Strength, ShaderUniformDataType.Float);

            int renderSizeLoc = Raylib.GetShaderLocation(GlowShader, "renderSize");
            Vector2 size = new(glowPass.Value.Width, glowPass.Value.Height);
            Raylib.SetShaderValue(GlowShader, renderSizeLoc, size, ShaderUniformDataType.Vec2);

            Raylib.BeginShaderMode(GlowShader);
            Viewport vp = glowPass.Value;
            Raylib.DrawTexturePro(vp.RenderTexture.Texture,
                new Rectangle(0, 0, vp.Width, -vp.Height),
                destRect, Vector2.Zero, 0, Color.White);
            Raylib.EndShaderMode();
        }

        foreach (var outlinePass in OutlinePasses)
        {
            int outlineSizeLoc = Raylib.GetShaderLocation(OutlineShader, "outlineSize");
            Raylib.SetShaderValue(OutlineShader, outlineSizeLoc, outlinePass.Key.Size, ShaderUniformDataType.Float);

            int outlineColorLoc = Raylib.GetShaderLocation(OutlineShader, "outlineColor");
            Raylib.SetShaderValue(OutlineShader, outlineColorLoc, ColorModifier.ColorToVector4(outlinePass.Key.GetColor()), ShaderUniformDataType.Vec4);

            int renderSizeLoc = Raylib.GetShaderLocation(OutlineShader, "renderSize");
            Vector2 size = new(outlinePass.Value.Width, outlinePass.Value.Height);
            Raylib.SetShaderValue(OutlineShader, renderSizeLoc, size, ShaderUniformDataType.Vec2);

            Raylib.BeginShaderMode(OutlineShader);
            Viewport vp = outlinePass.Value;
            Raylib.DrawTexturePro(vp.RenderTexture.Texture,
                new Rectangle(0, 0, vp.Width, -vp.Height),
                destRect, Vector2.Zero, 0, Color.White);
            Raylib.EndShaderMode();
        }

        Raylib.DrawTexturePro(MainViewport.RenderTexture.Texture,
            new Rectangle(0, 0, MainViewport.Width, -MainViewport.Height),
            destRect, Vector2.Zero, 0, Color.White);
    }

    /// <summary>
    /// Draw all characters.
    /// </summary>
    /// <param name="targetEffect">Target rich characters with this specific text effect, if null then draw every character.</param>
    private void DrawPass(TextEffect? targetEffect = null)
    {
        // Index Tracking
        int globalCharIndex = 0;
        int totalChars = RichCharacters.Count;

        // Iterate through each line
        for (int lineIndex = 0; lineIndex < Lines.Count; lineIndex++)
        {
            List<RichChar> line = Lines[lineIndex];

            // Measure line width
            string lineText = new string(line.Select(c => c.Character).ToArray());
            Vector2 lineSize = Raylib.MeasureTextEx(Settings.Font, lineText, Settings.FontSize, Spacing);

            // Anchor is always the viewport's own center — never Position
            float originX = ViewportSize.X / 2f;
            float originY = ViewportSize.Y / 2f;

            float currentX = Settings.HorizontalAlignment switch
            {
                Alignment.Start => originX,
                Alignment.Middle => originX - (lineSize.X / 2f),
                Alignment.End => originX - lineSize.X,
                _ => originX
            };

            float blockStartY = Settings.VerticalAlignment switch
            {
                Alignment.Start => originY,
                Alignment.Middle => originY - (TotalHeight / 2f),
                Alignment.End => originY - TotalHeight,
                _ => originY
            };

            // Offset Y by line index
            float currentY = blockStartY + (lineIndex * (Settings.FontSize + Spacing));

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
                        Spacing,
                        fx.Color with { A = (byte)fx.Alpha }
                    );
                }

                // Move X along by character width
                float charWidth = Raylib.MeasureTextEx(Settings.Font, singleCharStr, Settings.FontSize, Spacing).X;
                currentX += charWidth + Spacing;

                globalCharIndex++;
            }
        }

    }
}