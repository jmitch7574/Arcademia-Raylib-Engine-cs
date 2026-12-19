using System.Numerics;
using System.Reflection.Metadata;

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
            cachedLines = null;   // add this
            Lifetime = 0;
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
    /// The tint that applies to every part of this text. Including alpha.
    /// </summary>
    public Color Modulate = Color.White;

    private List<List<RichChar>>? cachedLines;


    /// <summary>
    /// The Rich Characters split into Lines.
    /// </summary>
    List<List<RichChar>> Lines
    {
        get
        {
            if (cachedLines != null) return cachedLines;

            List<List<RichChar>> lines = [];
            List<RichChar> currentLine = [];
            foreach (var rc in richCharacters)
            {
                if (rc.Character == '\n') { lines.Add(currentLine); currentLine = []; }
                else currentLine.Add(rc);
            }
            if (currentLine.Count > 0) lines.Add(currentLine);

            cachedLines = lines;
            return cachedLines;
        }
    }

    /// <summary>
    /// Total Height of the text block.
    /// </summary>
    float TotalHeight => Lines.Count * Settings.FontSize + (Lines.Count - 1) * Spacing;

    public RichText(string text, Vector2 position, TextSettings settings)
    {
        Text = text;
        Position = position;
        Settings = settings;
    }

    ~RichText()
    {

    }

    /// <summary>
    /// Draws Rich Text to screen.
    /// </summary>
    public void Draw()
    {
        Lifetime += Time.DeltaTime;
        DrawPass();
    }

    /// <summary>
    /// Draw all characters.
    /// </summary>
    /// <param name="targetEffect">Target rich characters with this specific text effect, if null then draw every character.</param>
    private void DrawPass()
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
            float originX = Position.X;
            float originY = Position.Y;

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

                // Draw Character.
                if (fx.Visible)
                {
                    Vector2 drawPos = new Vector2(
                        (currentX + fx.Offset.X),
                        (currentY + fx.Offset.Y)
                    );

                    foreach (OutlineModifier om in richChar.ActiveEffects.OfType<OutlineModifier>())
                    {
                        Color col = om.GetColor();
                        Raylib.DrawTextEx(Settings.Font, singleCharStr, drawPos + new Vector2(-om.Size, 0), Settings.FontSize, Spacing, col);
                        Raylib.DrawTextEx(Settings.Font, singleCharStr, drawPos + new Vector2(+om.Size, 0), Settings.FontSize, Spacing, col);
                        Raylib.DrawTextEx(Settings.Font, singleCharStr, drawPos + new Vector2(0, -om.Size), Settings.FontSize, Spacing, col);
                        Raylib.DrawTextEx(Settings.Font, singleCharStr, drawPos + new Vector2(0, +om.Size), Settings.FontSize, Spacing, col);

                        Raylib.DrawTextEx(Settings.Font, singleCharStr, drawPos + new Vector2(-om.Size, -om.Size), Settings.FontSize, Spacing, col);
                        Raylib.DrawTextEx(Settings.Font, singleCharStr, drawPos + new Vector2(-om.Size, +om.Size), Settings.FontSize, Spacing, col);
                        Raylib.DrawTextEx(Settings.Font, singleCharStr, drawPos + new Vector2(+om.Size, -om.Size), Settings.FontSize, Spacing, col);
                        Raylib.DrawTextEx(Settings.Font, singleCharStr, drawPos + new Vector2(+om.Size, +om.Size), Settings.FontSize, Spacing, col);
                    }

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