using Raylib_cs;
namespace ArcademiaEngine.Core.Text.Modifiers;

/// <summary>
/// Colors the text with a continuous rainbow.
/// </summary>
[TextTag("rainbow")]
public class RainbowModifier : TextEffect
{
    /// <summary>
    /// Frequency of the spectrum. Higher values put colors closer together.
    /// </summary>
    public float Freq { get; set; } = 1.0f;

    /// <summary>
    /// Saturation of the calculated color.
    /// </summary>
    public float Sat { get; set; } = 0.8f;

    /// <summary>
    /// Value of the calculated color.
    /// </summary>
    public float Val { get; set; } = 0.8f;

    /// <summary>
    /// How fast the rainbow travels.
    /// </summary>
    public float Speed { get; set; } = 1.0f;

    public override void Modify(ref CharFX fx)
    {
        // Frequency values have to be really small, so we use a scale to give users' more natural control (using values like 1 or 2 instead of 0.05 and 0.1).
        float internalFreq = Freq * 0.05f;

        float hue = ((fx.Time * Speed) + (fx.GlyphIndexLine * internalFreq)) % 1.0f;

        if (hue < 0) hue += 1.0f;

        Color c = Color.FromHSV(hue * 360, Sat, Val);
        fx.Color = c;
    }
}