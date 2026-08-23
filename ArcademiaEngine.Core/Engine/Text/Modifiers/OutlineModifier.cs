using Raylib_cs;

namespace ArcademiaEngine.Core.Engine.Text.Modifiers;

[TextTag("outline")]
public class OutlineModifier : TextEffect
{
    public float Size { get; set; } = 1.0f;
    public string Color { get; set; }

    public override void Modify(ref CharFX fx)
    {

    }

    public Color GetColor() => ColorModifier.ParseColor(Color);
}