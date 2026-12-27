using System.Globalization;
using System.Numerics;

using Raylib_cs;

namespace ArcademiaEngine.Core.Text.Modifiers;

/// <summary>
/// Changes the colour of text.
/// </summary>
[TextTag("color")]
public class ColorModifier : TextEffect
{
    /// <summary>
    /// Parsed color value.
    /// </summary>
    private Color color = Palette.White;

    /// <summary>
    /// String hex code of the color.
    /// </summary>
    /// <value></value>
    public string Value
    {
        get;
        set
        {
            field = value;
            color = ParseColor(value);
        }
    } = "#000000";

    public override void Modify(ref CharFX fx)
    {
        fx.Color = color;
    }

    /// <summary>
    /// Convert a string hex code into a Color value.
    /// </summary>
    /// <param name="input">String hex code.</param>
    public static Color ParseColor(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return Palette.White;

        input = input.Trim();
        input = input.TrimStart('#');

        // Expand short hex #rgb -> #rrggbb
        if (input.Length == 3)
        {
            input = $"{input[0]}{input[0]}{input[1]}{input[1]}{input[2]}{input[2]}";
        }

        if (input.Length >= 6)
        {
            try
            {
                byte r = byte.Parse(input.AsSpan(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                byte g = byte.Parse(input.AsSpan(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                byte b = byte.Parse(input.AsSpan(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);

                return new Color(r, g, b, (byte)255);
            }
            catch
            {
                Inspector.Error($"[TEXT] Failed to parse color: {input}");
            }
        }

        return new Color(255, 255, 255);
    }

    public static Vector4 ColorToVector4(Color color)
    {
        return new Vector4(
            color.R / 255.0f,
            color.G / 255.0f,
            color.B / 255.0f,
            color.A / 255.0f
        );
    }
}