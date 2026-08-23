namespace ArcademiaEngine.Core.Engine.Text.Modifiers;

[TextTag("glow")]
public class GlowModifier : TextEffect
{
    public float Radius { get; set; } = 8.0f;
    public float Strength { get; set; } = 1.0f;

    public override void Modify(ref CharFX fx)
    {

    }
}