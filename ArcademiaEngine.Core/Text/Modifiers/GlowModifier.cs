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
    public float Radius { get; set; } = 8.0f;

    /// <summary>
    /// The strength of the glow light.
    /// </summary>
    public float Strength { get; set; } = 1.0f;

    public override void Modify(ref CharFX fx)
    {

    }
}