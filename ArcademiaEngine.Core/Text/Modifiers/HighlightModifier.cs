using Raylib_cs;

namespace ArcademiaEngine.Core.Text.Modifiers;

/// <summary>
/// 
/// </summary>
[TextTag("highlight")]
public class HighlightModifier : TextEffect
{
    /// <summary>
    /// Color of the outline.
    /// </summary>
    public string Color { get; set; } = "#000000";

    public HighlightModifier() { }

    public override void Modify(ref CharFX fx)
    {

    }

    public Color GetColor() => ColorModifier.ParseColor(Color);
}