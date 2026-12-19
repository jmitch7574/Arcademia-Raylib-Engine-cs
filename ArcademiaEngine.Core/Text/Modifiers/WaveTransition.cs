namespace ArcademiaEngine.Core.Text.Modifiers;

/// <summary>
/// Moves characters up and down in a wave formation.
/// </summary>
[TextTag("wavetrans")]
public class WaveTransition : TextEffect
{
    /// <summary>
    /// The Y offset that the text starts at.
    /// </summary>
    /// <value></value>
    public float Start { get; set; } = -360f;

    /// <summary>
    /// Relative time between each character transitioning.
    /// </summary>
    public float Frequency { get; set; } = 5.0f;

    /// <summary>
    /// How fast waves travel throughout the text.
    /// </summary>
    public float Speed { get; set; } = 1f;

    /// <summary>
    /// Time before the first letter transitions.
    /// </summary>
    /// <value></value>
    public float Delay { get; set; } = 0f;

    public override void Modify(ref CharFX fx)
    {
        float t = 1 - ((fx.Time - Delay) * Speed - fx.GlyphIndexLine / Frequency);
        float offsetMult = Easings.InOutBack(float.Clamp(t, 0, 1));
        fx.Offset.Y += offsetMult * Start;
    }
}