namespace ArcademiaEngine.Core.Text.Modifiers;

/// <summary>
/// Add a glowing effect around text.
/// </summary>
[TextTag("glow")]
public class GlowModifier : TextEffect
{
    /// <summary>
    /// Size of the glow.
    /// </summary>
    public float Radius { get; set; } = 1.0f;

    /// <summary>
    /// The strength of the glow light.
    /// </summary>
    public float Strength { get; set; } = 1.0f;

    /// <summary>
    /// Use the colour that is active at the glows point in the effect chain. Not the final text colour.
    /// </summary>
    public bool Inherit { get; set; }

    public override void Modify(ref CharFX fx)
    {

    }
}