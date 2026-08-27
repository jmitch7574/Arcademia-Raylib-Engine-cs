using Raylib_cs;

namespace ArcademiaEngine.Core.Text.Modifiers;

/// <summary>
/// Animates text between an array of colors.
/// </summary>
[TextTag("sparkle")]
public class SparkleModifier : TextEffect
{
    /// <summary>
    /// String representation of color hex codes.
    /// </summary>
    /// <value></value>
    public string Colors
    {
        get;
        set
        {
            field = value;
            colorsList = ParseColors(value);
        }
    } = "";

    /// <summary>
    /// Parsed list of colors.
    /// </summary>
    private List<Color> colorsList = [];

    /// <summary>
    /// How close the peaks (brightest) sparkles are together.
    /// </summary>
    /// <remarks>High values create the illusion of random sparkles, low values create a continuous strobe-like effect.</remarks>
    public float Freq { get; set; } = 1.0f;

    /// <summary>
    /// How fast the sparkles fade.
    /// </summary>
    public float Speed { get; set; } = 5.0f;

    public override void Modify(ref CharFX fx)
    {
        if (colorsList.Count < 1) return;

        float lerpValue = (float.Sin(fx.Time * Speed + fx.GlyphIndex * Freq) + 1) / 2 * (colorsList.Count - 1);

        int indexOne = (int)float.Floor(lerpValue);
        int indexTwo = (int)float.Ceiling(lerpValue);

        fx.Color = Color.Lerp(colorsList[indexOne], colorsList[indexTwo], (float)(lerpValue % 1.0));
    }

    private static List<Color> ParseColors(string input)
    {
        string[] hexCodes = input.Split(",");
        List<Color> colors = [];

        foreach (string code in hexCodes)
        {
            Color col = ColorModifier.ParseColor(code);
            colors.Add(col);
        }

        return colors;
    }
}