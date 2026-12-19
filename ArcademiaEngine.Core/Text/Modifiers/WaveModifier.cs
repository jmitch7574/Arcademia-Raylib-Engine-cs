namespace ArcademiaEngine.Core.Text.Modifiers;

/// <summary>
/// Moves characters up and down in a wave formation.
/// </summary>
[TextTag("wave")]
public class WaveModifier : TextEffect
{
    /// <summary>
    /// The height of the wave, or the max distance a character can move from its origin.
    /// </summary>
    /// <value></value>
    public float Amplitude { get; set; } = 5.0f;

    /// <summary>
    /// How close peaks of the wave are together.
    /// </summary>
    public float Frequency { get; set; } = 1.0f;

    /// <summary>
    /// How fast waves travel throughout the text.
    /// </summary>
    public float Speed { get; set; } = 5.0f;

    public override void Modify(ref CharFX fx)
    {
        float waveOffset = float.Sin((fx.Time * Speed) + (Frequency * ((float)fx.GlyphIndexLine * 0.5f)));
        fx.Offset.Y = waveOffset * Amplitude;
    }
}