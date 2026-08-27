namespace ArcademiaEngine.Core.Text.Modifiers;

/// <summary>
/// Creates a transition animation where text fades in and fades out.
/// </summary>
[TextTag("fade")]
public class FadeModifier : TextEffect
{
    /// <summary>
    /// At what fx.Time does the text begin fading in.
    /// </summary>
    public float InTime { get; set; } = 0.0f;

    /// <summary>
    /// At what fx.Time does the text finish fading out (-1 to disable).
    /// </summary>
    public float OutTime { get; set; } = -1.0f;

    /// <summary>
    /// Characters per second.
    /// </summary>
    public float Speed { get; set; } = 5.0f;

    /// <summary>
    /// How long each individual glyph takes to fade.
    /// </summary>
    private const float FadeDuration = 1.0f;

    public override void Modify(ref CharFX fx)
    {
        float safeSpeed = Speed <= 0f ? 0.001f : Speed;

        // Fade-In: cascade starting at InTime.
        float fadeIn = fx.Time - InTime - (fx.GlyphIndex / safeSpeed);
        fadeIn = float.Clamp(fadeIn, 0f, 1f);

        float fadeOut = 0f;
        if (OutTime >= 0f)
        {
            float fadeDuration = (float)fx.GlyphCount / Speed;

            // Start early enough that glyph (GlyphCount - 1) finishes right at OutTime.
            float fadeOutStart = OutTime - (fadeDuration + FadeDuration);

            fadeOut = fx.Time - fadeOutStart - (fx.GlyphIndex / safeSpeed);
            fadeOut = float.Clamp(fadeOut, 0f, 1f);
        }

        float alphaProgress = fadeIn - fadeOut;
        fx.Alpha = (int)(float.Clamp(alphaProgress, 0f, 1f) * 255f);
    }
}