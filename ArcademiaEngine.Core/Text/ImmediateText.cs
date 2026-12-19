using System.Numerics;

using Raylib_cs;

namespace ArcademiaEngine.Core.Text;

/// <summary>
/// Ways text can be aligned along an axis.
/// </summary>
public enum Alignment
{
    /// <summary>
    /// The text starts at the given position on the given axis.
    /// </summary>
    Start,

    /// <summary>
    /// The text is centered around the given position on the given axis.
    /// </summary>
    Middle,

    /// <summary>
    /// The text ends at the given position on the given axis.
    /// </summary>
    End
}

/// <summary>
/// Settings for drawing text.
/// </summary>
public struct TextSettings
{
    /// <summary>
    /// Height of the font in pixels.
    /// </summary>
    /// <remarks>Ensure this value is a multiple of the font's base size, to ensure draws remain pixel perfect and don't introduce artefacts.</remarks>
    public int FontSize;

    /// <summary>
    /// The font to draw text with. Defaults to raylib's own font.
    /// </summary>
    /// <returns></returns>
    public Font Font = Raylib.GetFontDefault();

    /// <summary>
    /// Text Color.
    /// </summary>
    public Color Color;

    /// <summary>
    /// How text should be aligned along the x-axis.
    /// </summary>
    public Alignment HorizontalAlignment;

    /// <summary>
    /// How text should be aligned along the y-axis.
    /// </summary>
    public Alignment VerticalAlignment;

    /// <summary>
    /// Whether or not to enable point filtering on the text.
    /// </summary>
    public bool PixelPerfect = true;

    /// <summary>
    /// Force a value to use for line spacing isntead of font height.
    /// </summary>
    public float? OverrideLineSpacing = null;

    public float Rotation = 0;

    public TextSettings()
    {
    }
}

public static class ImmediateText
{
    /// <summary>
    /// Draw a single character to the screen with settings, alignment support, and outlines.
    /// </summary>
    public static void DrawCharacter(char character, Vector2 position, TextSettings settings, Color? outlineColor = null, float outlineSize = 1)
    {
        // Set text filtering.
        if (settings.PixelPerfect) Raylib.SetTextureFilter(settings.Font.Texture, TextureFilter.Point);
        else Raylib.SetTextureFilter(settings.Font.Texture, TextureFilter.Bilinear);

        string singleCharStr = character.ToString();
        float spacing = MathF.Floor(settings.FontSize / 10f);
        Vector2 charSize = Raylib.MeasureTextEx(settings.Font, singleCharStr, settings.FontSize, spacing);

        // Apply alignment adjustments relative to the target position for a single character
        float currentX = settings.HorizontalAlignment switch
        {
            Alignment.Start => position.X,
            Alignment.Middle => position.X - (charSize.X / 2f),
            Alignment.End => position.X - charSize.X,
            _ => position.X
        };

        float currentY = settings.VerticalAlignment switch
        {
            Alignment.Start => position.Y,
            Alignment.Middle => position.Y - (charSize.Y / 2f),
            Alignment.End => position.Y - charSize.Y,
            _ => position.Y
        };

        Vector2 basePos = new Vector2(currentX + charSize.X / 2, currentY + settings.FontSize / 2);
        Vector2 origin = new Vector2(charSize.X / 2, settings.FontSize / 2);

        if (outlineColor != null)
        {
            Color outlineCol = (Color)outlineColor;

            Raylib.DrawTextPro(settings.Font, singleCharStr, basePos + new Vector2(-outlineSize, 0), origin, settings.Rotation, settings.FontSize, spacing, outlineCol);
            Raylib.DrawTextPro(settings.Font, singleCharStr, basePos + new Vector2(outlineSize, 0), origin, settings.Rotation, settings.FontSize, spacing, outlineCol);
            Raylib.DrawTextPro(settings.Font, singleCharStr, basePos + new Vector2(0, -outlineSize), origin, settings.Rotation, settings.FontSize, spacing, outlineCol);
            Raylib.DrawTextPro(settings.Font, singleCharStr, basePos + new Vector2(0, outlineSize), origin, settings.Rotation, settings.FontSize, spacing, outlineCol);

            Raylib.DrawTextPro(settings.Font, singleCharStr, basePos + new Vector2(-outlineSize, -outlineSize), origin, settings.Rotation, settings.FontSize, spacing, outlineCol);
            Raylib.DrawTextPro(settings.Font, singleCharStr, basePos + new Vector2(-outlineSize, outlineSize), origin, settings.Rotation, settings.FontSize, spacing, outlineCol);
            Raylib.DrawTextPro(settings.Font, singleCharStr, basePos + new Vector2(outlineSize, -outlineSize), origin, settings.Rotation, settings.FontSize, spacing, outlineCol);
            Raylib.DrawTextPro(settings.Font, singleCharStr, basePos + new Vector2(outlineSize, outlineSize), origin, settings.Rotation, settings.FontSize, spacing, outlineCol);
        }

        Raylib.DrawTextPro(
            settings.Font,
            singleCharStr,
            basePos,
            origin,
            settings.Rotation,
            settings.FontSize,
            spacing,
            settings.Color
        );
    }

    /// <summary>
    /// Draw basic text to the screen.
    /// </summary>
    public static void Draw(string text, Vector2 position, TextSettings settings, Color? outlineColor = null, float outlineSize = 1)
    {
        if (settings.PixelPerfect) Raylib.SetTextureFilter(settings.Font.Texture, TextureFilter.Point);
        else Raylib.SetTextureFilter(settings.Font.Texture, TextureFilter.Bilinear);

        float spacing = MathF.Floor(settings.FontSize / 10f);
        string[] lines = text.Split('\n');
        Vector2 fullTextSize = Raylib.MeasureTextEx(settings.Font, text, settings.FontSize, spacing);

        float blockStartY = settings.VerticalAlignment switch
        {
            Alignment.Start => position.Y,
            Alignment.Middle => position.Y - (fullTextSize.Y / 2f),
            Alignment.End => position.Y - fullTextSize.Y,
            _ => position.Y
        };

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            Vector2 lineSize = Raylib.MeasureTextEx(settings.Font, line, settings.FontSize, spacing);

            float currentX = settings.HorizontalAlignment switch
            {
                Alignment.Start => position.X,
                Alignment.Middle => position.X - (lineSize.X / 2f),
                Alignment.End => position.X - lineSize.X,
                _ => position.X
            };

            float currentY = blockStartY + (i * (settings.OverrideLineSpacing ?? (settings.FontSize + spacing)));

            for (int c = 0; c < line.Length; c++)
            {
                char letter = line[c];

                TextSettings charSettings = settings;
                charSettings.HorizontalAlignment = Alignment.Start;
                charSettings.VerticalAlignment = Alignment.Start;

                DrawCharacter(letter, new Vector2(currentX, currentY), charSettings, outlineColor, outlineSize);

                string singleCharStr = letter.ToString();
                float charWidth = Raylib.MeasureTextEx(settings.Font, singleCharStr, settings.FontSize, spacing).X;
                currentX += charWidth + spacing;
            }
        }
    }
}