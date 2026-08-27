using Raylib_cs;

namespace ArcademiaEngine.Core.Text.Modifiers;

/// <summary>
/// Highlight a text using the same cyan commonly used in games when referring to items.
/// </summary>
[TextTag("item")]
public class ItemModifier : TextEffect
{
    private static Color itemColor = Color.SkyBlue;

    public override void Modify(ref CharFX fx)
    {
        fx.Color = itemColor;
    }
}