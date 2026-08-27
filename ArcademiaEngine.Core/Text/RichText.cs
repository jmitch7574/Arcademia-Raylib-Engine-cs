using System.Numerics;

using ArcademiaEngine.Core;
using ArcademiaEngine.Core.Text.Modifiers;

using Raylib_cs;

namespace ArcademiaEngine.Core.Text;

/// <summary>
/// Text object that is able to make use of TextEffects to create dynamic text.
/// </summary>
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
            richCharacters = RichTextParser.Parse(value);
            Lifetime = 0;
            UpdatePassData();
        }
    }

    /// <summary>
    /// Position of the rich text object.
    /// </summary>
    public Vector2 Position;

    /// <summary>
    /// Settings used to draw rich text.
    /// </summary>
    public TextSettings Settings;

    /// <summary>
    /// The processed list of rich characters to be drawn.
    /// </summary>
    private List<RichChar> richCharacters = [];

    /// <summary>
    /// How long this rich text has been processing.
    /// </summary>
    public double Lifetime = 0.0f;

    /// <summary>
    /// The extra space between characters.
    /// </summary>
    float Spacing => Settings.FontSize / 10f;

    /// <summary>
    /// The Rich Characters split into Lines.
    /// </summary>
    List<List<RichChar>> Lines
    {
        // Return the current collection of rich characters split by new lines.
        get
        {
            List<List<RichChar>> lines = [];
            List<RichChar> currentLine = [];
            foreach (var rc in richCharacters)
            {
                if (rc.Character == '\n')
                {
                    lines.Add(currentLine);
                    currentLine = [];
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
    /// Total Height of the text block.
    /// </summary>
    float TotalHeight => Lines.Count * Settings.FontSize + (Lines.Count - 1) * Spacing;

    /// <summary>
    /// The Size of all the Viewports in this RichText.
    /// </summary>
    private Vector2 viewportSize;

    /// <summary>
    /// Shader used to create a glow effect around a piece of text.
    /// </summary>
    private Shader glowShader;

    /// <summary>
    /// A set of all unique glow effects in our rich text.
    /// </summary>
    private Dictionary<GlowModifier, Viewport> glowPasses = [];

    /// <summary>
    /// Shader used to create an outline around a piece of text.
    /// </summary>
    private Shader outlineShader;

    /// <summary>
    /// A set of all unique outline effects in our rich text.
    /// </summary>
    private Dictionary<OutlineModifier, Viewport> outlinePasses = [];

    /// <summary>
    /// Main scene viewport.
    /// </summary>
    private Viewport mainViewport;

    public RichText(string text, Vector2 position, TextSettings settings)
    {
        Text = text;
        Position = position;
        Settings = settings;

        glowShader = Raylib.LoadShader("", $"{Resources.GetResourcePath()}/shaders/text_glow.fs");
        outlineShader = Raylib.LoadShader("", $"{Resources.GetResourcePath()}/shaders/text_outline.fs");

        UpdatePassData();
    }

    ~RichText()
    {
        Raylib.UnloadShader(glowShader);
        Raylib.UnloadShader(outlineShader);
    }

    /// <summary>
    /// Create the viewports necessary for rendering all the passes required by TextEffects.
    /// </summary>
    private void UpdatePassData()
    {
        int viewportX = Raylib.GetScreenWidth();
        int viewportY = Raylib.GetScreenHeight();

        List<GlowModifier> uniqueGlowModifiers = richCharacters.SelectMany(rc => rc.ActiveEffects).OfType<GlowModifier>().Distinct().ToList();
        List<OutlineModifier> uniqueOutlineModifiers = richCharacters.SelectMany(rc => rc.ActiveEffects).OfType<OutlineModifier>().Distinct().ToList();

        glowPasses = [];
        outlinePasses = [];

        foreach (GlowModifier mod in uniqueGlowModifiers)
        {
            glowPasses[mod] = new(viewportX, viewportY);
        }

        foreach (OutlineModifier mod in uniqueOutlineModifiers)
        {
            outlinePasses[mod] = new(viewportX, viewportY);
        }

        mainViewport = new(viewportX, viewportY);

        viewportSize = new(viewportX, viewportY);
    }

    /// <summary>
    /// Draw all shader effects to their viewports before main drawing occurs.
    /// </summary>
    /// <remarks>This is required in order for rich text to work with in Cameras, as the viewports must be calculated beforehand, as viewports cannot be opened while in camera mode.</remarks>
    public void ViewportDraw()
    {
        Raylib.SetTextureFilter(Settings.Font.Texture, TextureFilter.Point);

        // Calculate Lifetime.
        Lifetime += Raylib.GetFrameTime();

        foreach (var glowPass in glowPasses)
        {
            glowPass.Value.Begin();
            DrawPass(glowPass.Key);
            glowPass.Value.End();
        }

        foreach (var outlinePass in outlinePasses)
        {
            outlinePass.Value.Begin();
            DrawPass(outlinePass.Key);
            outlinePass.Value.End();
        }

        mainViewport.Begin();
        DrawPass();
        mainViewport.End();
    }

    /// <summary>
    /// Draws Rich Text to screen.
    /// </summary>
    public void Draw()
    {
        Rectangle destRect = new(
            Position.X - viewportSize.X / 2f,
            Position.Y - viewportSize.Y / 2f,
            viewportSize.X,
            viewportSize.Y
        );

        // Render glow passes.
        foreach (var glowPass in glowPasses)
        {
            int glowRadiusLoc = Raylib.GetShaderLocation(glowShader, "glowRadius");
            Raylib.SetShaderValue(glowShader, glowRadiusLoc, glowPass.Key.Radius, ShaderUniformDataType.Float);

            int glowStrengthLoc = Raylib.GetShaderLocation(glowShader, "glowStrength");
            Raylib.SetShaderValue(glowShader, glowStrengthLoc, glowPass.Key.Strength, ShaderUniformDataType.Float);

            int renderSizeLoc = Raylib.GetShaderLocation(glowShader, "renderSize");
            Vector2 size = new(glowPass.Value.Width, glowPass.Value.Height);
            Raylib.SetShaderValue(glowShader, renderSizeLoc, size, ShaderUniformDataType.Vec2);

            Raylib.BeginShaderMode(glowShader);
            Viewport vp = glowPass.Value;
            Raylib.DrawTexturePro(vp.RenderTexture.Texture,
                new Rectangle(0, 0, vp.Width, -vp.Height),
                destRect, Vector2.Zero, 0, Color.White);
            Raylib.EndShaderMode();
        }

        // Render outlines on top of glows.
        foreach (var outlinePass in outlinePasses)
        {
            int outlineSizeLoc = Raylib.GetShaderLocation(outlineShader, "outlineSize");
            Raylib.SetShaderValue(outlineShader, outlineSizeLoc, outlinePass.Key.Size, ShaderUniformDataType.Float);

            int outlineColorLoc = Raylib.GetShaderLocation(outlineShader, "outlineColor");
            Raylib.SetShaderValue(outlineShader, outlineColorLoc, ColorModifier.ColorToVector4(outlinePass.Key.GetColor()), ShaderUniformDataType.Vec4);

            int renderSizeLoc = Raylib.GetShaderLocation(outlineShader, "renderSize");
            Vector2 size = new(outlinePass.Value.Width, outlinePass.Value.Height);
            Raylib.SetShaderValue(outlineShader, renderSizeLoc, size, ShaderUniformDataType.Vec2);

            Raylib.BeginShaderMode(outlineShader);
            Viewport vp = outlinePass.Value;
            Raylib.DrawTexturePro(vp.RenderTexture.Texture,
                new Rectangle(0, 0, vp.Width, -vp.Height),
                destRect, Vector2.Zero, 0, Color.White);
            Raylib.EndShaderMode();
        }

        // Render text on top of outlines.
        Raylib.DrawTexturePro(mainViewport.RenderTexture.Texture,
            new Rectangle(0, 0, mainViewport.Width, -mainViewport.Height),
            destRect, Vector2.Zero, 0, Color.White);
    }

    /// <summary>
    /// Draw all characters.
    /// </summary>
    /// <param name="targetEffect">Target rich characters with this specific text effect, if null then draw every character.</param>
    private void DrawPass(TextEffect? targetEffect = null)
    {
        // Index Tracking.
        int globalCharIndex = 0;
        int totalChars = richCharacters.Count;

        // Iterate through each line.
        for (int lineIndex = 0; lineIndex < Lines.Count; lineIndex++)
        {
            List<RichChar> line = Lines[lineIndex];

            // Measure line width.
            string lineText = new string(line.Select(c => c.Character).ToArray());
            Vector2 lineSize = Raylib.MeasureTextEx(Settings.Font, lineText, Settings.FontSize, Spacing);

            // Anchor is always the viewport's own center.
            float originX = viewportSize.X / 2f;
            float originY = viewportSize.Y / 2f;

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

            // Offset Y by line index.
            float currentY = blockStartY + (lineIndex * (Settings.FontSize + Spacing));

            // Iterate and draw characters.
            for (int c = 0; c < line.Count; c++)
            {
                RichChar richChar = line[c];
                char singleChar = richChar.Character;

                CharFX fx = new()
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

                // Apply all active effects for this character.
                foreach (var effect in richChar.ActiveEffects)
                {
                    effect.Modify(ref fx);
                }

                string singleCharStr = fx.Char.ToString();

                if (targetEffect != null)
                {
                    if (!richChar.ActiveEffects.Contains(targetEffect)) fx.Visible = false;
                }

                // Draw Character.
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

                // Move X along by character width.
                float charWidth = Raylib.MeasureTextEx(Settings.Font, singleCharStr, Settings.FontSize, Spacing).X;
                currentX += charWidth + Spacing;

                globalCharIndex++;
            }
        }

    }
}