using Raylib_cs;

namespace ArcademiaEngine.Core.Text.Modifiers;

/// <summary>
/// 
/// </summary>
[TextTag("outline")]
public class OutlineModifier : TextEffect
{
    /// <summary>
    /// How large the outline is.
    /// </summary>
    public float Size { get; set; } = 1.0f;

    /// <summary>
    /// Color of the outline.
    /// </summary>
    public string Color { get; set; } = "#000000";

    public OutlineModifier() { }

    public override void Modify(ref CharFX fx)
    {

    }

    public Color GetColor() => ColorModifier.ParseColor(Color);
}