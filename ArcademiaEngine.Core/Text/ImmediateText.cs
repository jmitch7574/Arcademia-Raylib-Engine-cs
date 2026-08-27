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

    public TextSettings()
    {
    }
}

/// <summary>
/// A static class for drawing basic text to the screen without the need of an object reference.
/// </summary>
public static class ImmediateText
{
    /// <summary>
    /// Draw basic text to the screen.
    /// </summary>
    /// <param name="text">Text to draw.</param>
    /// <param name="position">Where to draw the text.</param>
    /// <param name="settings">Settings to draw the text with.</param>
    public static void Draw(string text, Vector2 position, TextSettings settings)
    {
        // Set text filtering.
        if (settings.PixelPerfect) Raylib.SetTextureFilter(settings.Font.Texture, TextureFilter.Point);
        else Raylib.SetTextureFilter(settings.Font.Texture, TextureFilter.Bilinear);

        // Calculate spacing.
        float spacing = MathF.Floor(settings.FontSize / 10f);

        // Split text into lines.
        string[] lines = text.Split('\n');

        // Calculate the full text size for positioning.
        Vector2 fullTextSize = Raylib.MeasureTextEx(settings.Font, text, settings.FontSize, spacing);

        // Calculate the starting Y position based on line count.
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

            // Calculate the starting X based on the current line's width.
            Vector2 lineSize = Raylib.MeasureTextEx(settings.Font, line, settings.FontSize, spacing);

            float currentX = settings.HorizontalAlignment switch
            {
                Alignment.Start => position.X,
                Alignment.Middle => position.X - (lineSize.X / 2f),
                Alignment.End => position.X - lineSize.X,
                _ => position.X
            };

            float currentY = blockStartY + (i * (settings.FontSize + spacing));

            for (int c = 0; c < line.Length; c++)
            {
                // Draw each character.
                char letter = line[c];
                string singleCharStr = letter.ToString();

                float letterY = currentY;

                Raylib.DrawTextEx(
                    settings.Font,
                    singleCharStr,
                    new Vector2((int)currentX, (int)letterY),
                    settings.FontSize,
                    spacing,
                    settings.Color
                );

                float charWidth = Raylib.MeasureTextEx(settings.Font, singleCharStr, settings.FontSize, spacing).X;
                currentX += charWidth + spacing;
            }
        }
    }
}