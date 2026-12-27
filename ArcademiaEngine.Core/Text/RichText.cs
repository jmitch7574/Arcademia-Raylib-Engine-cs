using System.Numerics;

using ArcademiaEngine.Core;
using ArcademiaEngine.Core.Text.Modifiers;

using Raylib_cs;

namespace ArcademiaEngine.Core.Text;

/// <summary>
/// Dynamic text. Pipeline: parse (text changes), layout (text/font/size changes),
/// effects (once per glyph per frame), draw (outlines, then fills).
/// </summary>
public class RichText
{
    private readonly record struct Glyph(RichChar Source, Vector2 Offset, int Column);

    private List<RichChar> characters = [];
    private readonly List<Glyph> glyphs = [];
    private CharFX[] frame = [];
    private Color?[] glowColorsMemory = [];
    private bool dirty = true;
    private (uint, float, Alignment, Alignment) layoutKey;

    private string richString = "";

    public Vector2 Position;
    public TextSettings Settings;
    public double Lifetime;
    public Color Modulate = Palette.White;

    private static Texture2D glowTexture;

    /// <summary>Wrap width in pixels. 0 disables wrapping.</summary>
    public float MaxWidth
    {
        get;
        set { field = value; dirty = true; }
    }

    /// <summary>How many characters to show (typewriter effect). -1 shows all.</summary>
    public int VisibleCharacters = -1;

    public RichText(string text, Vector2 position, TextSettings settings)
    {
        Position = position;
        Settings = settings;
        SetText(text);
    }

    public void Restart() => Lifetime = 0;

    public void SetText(string text, bool restart = false)
    {
        if (restart) Lifetime = 0;
        if (text == richString) return;
        richString = text;
        characters = RichTextParser.Parse(text);
        dirty = true;
    }

    public void Draw()
    {
        Lifetime += Time.DeltaTime;

        var key = (Settings.Font.Texture.Id, (float)Settings.FontSize,
                   Settings.HorizontalAlignment, Settings.VerticalAlignment);
        if (dirty || key != layoutKey)
        {
            Layout();
            layoutKey = key;
            dirty = false;
        }

        int count = VisibleCharacters < 0 ? glyphs.Count : Math.Min(VisibleCharacters, glyphs.Count);
        ApplyEffects(count);
        DrawGlows(count);
        DrawHightlights(count);
        DrawOutlines(count);
        DrawFills(count);
    }

    private void Layout()
    {
        glyphs.Clear();

        float size = Settings.FontSize;
        float spacing = size / 10f;
        float scale = size / Settings.Font.BaseSize;

        var advances = new float[characters.Count];
        for (int i = 0; i < advances.Length; i++)
        {
            char c = characters[i].Character;
            if (c == '\n') continue;

            GlyphInfo info = Raylib.GetGlyphInfo(Settings.Font, c);
            float width = info.AdvanceX != 0
                ? info.AdvanceX
                : Raylib.GetGlyphAtlasRec(Settings.Font, c).Width + info.OffsetX;
            advances[i] = width * scale;
        }

        // Split into lines on newlines and, optionally, word wrap.
        var lines = new List<(int Start, int End)>();
        int start = 0, lastSpace = -1;
        float x = 0;

        for (int i = 0; i < characters.Count; i++)
        {
            char c = characters[i].Character;
            if (c == '\n')
            {
                lines.Add((start, i));
                start = i + 1;
                lastSpace = -1;
                x = 0;
                continue;
            }

            if (MaxWidth > 0 && c != ' ' && i > start && x + advances[i] > MaxWidth)
            {
                // Break at the last space, or mid-word if there isn't one.
                int end = lastSpace >= start ? lastSpace : i;
                lines.Add((start, end));
                start = lastSpace >= start ? lastSpace + 1 : i;
                lastSpace = -1;

                x = 0;
                for (int j = start; j < i; j++) x += advances[j] + spacing;
            }

            if (c == ' ') lastSpace = i;
            x += advances[i] + spacing;
        }
        if (start < characters.Count) lines.Add((start, characters.Count));

        // Position every glyph relative to Position, so moving text is free.
        float height = lines.Count * size + Math.Max(0, lines.Count - 1) * spacing;
        float y = Settings.VerticalAlignment switch
        {
            Alignment.Middle => -height / 2f,
            Alignment.End => -height,
            _ => 0
        };

        foreach (var (from, to) in lines)
        {
            float width = 0;
            for (int i = from; i < to; i++) width += advances[i] + (i > from ? spacing : 0);

            float penX = Settings.HorizontalAlignment switch
            {
                Alignment.Middle => -width / 2f,
                Alignment.End => -width,
                _ => 0
            };

            for (int i = from; i < to; i++)
            {
                glyphs.Add(new Glyph(characters[i], new Vector2(penX, y), i - from));
                penX += advances[i] + spacing;
            }

            y += size + spacing;
        }

        if (frame.Length < glyphs.Count) frame = new CharFX[glyphs.Count];
        if (glowColorsMemory.Length < glyphs.Count) glowColorsMemory = new Color?[glyphs.Count];
    }

    private void ApplyEffects(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Glyph glyph = glyphs[i];

            CharFX fx = new()
            {
                Char = glyph.Source.Character,
                GlyphIndexLine = glyph.Column,
                GlyphIndex = i,
                GlyphCount = glyphs.Count,
                Time = (float)Lifetime,
                Offset = Vector2.Zero,
                Color = Settings.Color,
                Alpha = 255,
                Visible = true
            };

            foreach (TextEffect effect in glyph.Source.Effects)
            {
                effect.Modify(ref fx);
                if (effect is GlowModifier { Inherit: true }) glowColorsMemory[i] = fx.Color;
            }

            frame[i] = fx;
        }
    }

    // All outlines go first so they never cover a neighbouring letter.
    private void DrawOutlines(int count)
    {
        for (int i = 0; i < count; i++)
        {
            CharFX fx = frame[i];
            if (!fx.Visible || fx.Char == ' ') continue;

            Vector2 pos = Position + glyphs[i].Offset + fx.Offset;

            foreach (OutlineModifier outline in glyphs[i].Source.Outlines)
            {
                Color color = outline.GetColor();
                color.A = (byte)(color.A * Math.Clamp((int)fx.Alpha, 0, 255) / 255);
                color = Raylib.ColorTint(color, Modulate);

                for (int dx = -1; dx <= 1; dx++)
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        if (dx == 0 && dy == 0) continue;
                        Raylib.DrawTextCodepoint(Settings.Font, fx.Char,
                            pos + new Vector2(dx, dy) * outline.Size, Settings.FontSize, color);
                    }
            }
        }
    }

    private void DrawHightlights(int count)
    {
        for (int i = 0; i < count; i++)
        {
            CharFX fx = frame[i];
            if (!fx.Visible || fx.Char == ' ') continue;

            Vector2 pos = Position + glyphs[i].Offset + fx.Offset;

            foreach (TextEffect effect in glyphs[i].Source.Effects)
            {
                if (effect is not HighlightModifier highlight) continue;

                Color color = highlight.GetColor();
                color.A = (byte)(color.A * Math.Clamp((int)fx.Alpha, 0, 255) / 255);
                color = Raylib.ColorTint(color, Modulate);

                Raylib.DrawRectangleRec(new Rectangle(pos + new Vector2(-Settings.FontSize / 3, 0), new Vector2(Settings.FontSize)), color);
            }
        }
    }


    private void GuaranteeGlowTexture()
    {
        if (glowTexture.Id != 0) return;

        Image image = Raylib.GenImageGradientRadial(64, 64, 0f, Palette.White, new Color(255, 255, 255, 0));
        glowTexture = Raylib.LoadTextureFromImage(image);
        Raylib.UnloadImage(image);
        Raylib.SetTextureFilter(glowTexture, TextureFilter.Bilinear);
    }

    private void DrawGlows(int count)
    {
        GuaranteeGlowTexture();

        bool blending = false;
        var source = new Rectangle(0, 0, glowTexture.Width, glowTexture.Height);
        float scale = (float)Settings.FontSize / Settings.Font.BaseSize;
        float size = Settings.FontSize;

        for (int i = 0; i < count; i++)
        {
            CharFX fx = frame[i];
            if (!fx.Visible || fx.Char == ' ') continue;

            foreach (TextEffect effect in glyphs[i].Source.Effects)
            {
                if (effect is not GlowModifier glow) continue;

                size = Settings.FontSize * glow.Radius;

                // Only switch blend mode if something actually glows
                if (!blending) { Raylib.BeginBlendMode(BlendMode.Additive); blending = true; }

                float width = Raylib.GetGlyphAtlasRec(Settings.Font, fx.Char).Width * scale;
                Vector2 centre = Position + glyphs[i].Offset + fx.Offset
                                 + new Vector2(width, Settings.FontSize) / 2f;

                Color color = Raylib.ColorTint(glowColorsMemory[i] ?? fx.Color, Modulate);
                float alpha = fx.Alpha * (Modulate.A / 255f) * 0.25f * glow.Strength / 2;
                color.A = (byte)Math.Clamp(alpha, 0, 255);

                Raylib.DrawTexturePro(glowTexture, source,
                    new Rectangle(centre.X - size, centre.Y - size / 2, size * 2, size),
                    Vector2.Zero, 0, color);
            }
        }

        if (blending) Raylib.EndBlendMode();
    }

    private void DrawFills(int count)
    {
        for (int i = 0; i < count; i++)
        {
            CharFX fx = frame[i];
            if (!fx.Visible || fx.Char == ' ') continue;

            Color color = fx.Color;
            color.A = (byte)Math.Clamp((int)fx.Alpha, 0, 255);

            Raylib.DrawTextCodepoint(Settings.Font, fx.Char,
                Position + glyphs[i].Offset + fx.Offset, Settings.FontSize,
                Raylib.ColorTint(color, Modulate));
        }
    }
}
