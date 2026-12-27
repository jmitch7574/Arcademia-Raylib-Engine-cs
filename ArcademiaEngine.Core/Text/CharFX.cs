using System.Numerics;

using Raylib_cs;

namespace ArcademiaEngine.Core.Text;

/// <summary>
/// All properties available for TextEffects to edit.
/// </summary>
public struct CharFX
{
    /// <summary>
    /// The displayed character.
    /// </summary>
    public char Char;

    /// <summary>
    /// The colour of the character.
    /// </summary>
    public Color Color = Palette.White;

    /// <summary>
    /// The transparency value of the character.
    /// </summary>
    /// <remarks>This is tracked separately from <see cref="Color"/> so that any transparency effect doesn't have to edit the full value of Color.</remarks>
    public int Alpha = 255;

    /// <summary>
    /// Should the character be rendered.
    /// </summary>
    public bool Visible = true;

    /// <summary>
    /// How long has the character been alive.
    /// </summary>
    public float Time = 0;

    /// <summary>
    /// The font of the character.
    /// </summary>
    public Font Font = Raylib.GetFontDefault();

    /// <summary>
    /// The index of the character relative to the entire text body.
    /// </summary>
    public int GlyphIndex;

    /// <summary>
    /// How many characters are in the entire text body this character belongs to.
    /// </summary>
    public int GlyphCount;

    /// <summary>
    /// The index of the character relative to the current line.
    /// </summary>
    public int GlyphIndexLine;

    /// <summary>
    /// The offset position of the character.
    /// </summary>
    public Vector2 Offset;

    public CharFX()
    {
    }
}