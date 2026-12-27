using System.Globalization;

using Raylib_cs;

namespace ArcademiaEngine.Core;

using RlColor = Raylib_cs.Color;

/// <summary>
/// A re-implementation of Raylb's base Color Struct with the following changes.
/// <list type="number">
///     <item>The colour presets have been removed and are now accessible from <see cref="Palette.Raylib"/></item>
///     <item>Support's creation with hex codes and conversion to hex codes.</item>
/// </list>
/// 
/// With the GlobalUsings.cs file in the solution root and Directory.Build.Props. All projects except RayguiSharp should automatically use this as a drop in replacement.
/// </summary>
public record struct Color
{
    public byte R;

    public byte G;

    public byte B;

    public byte A;

    /// <summary>
    /// Constructor with transparency
    /// </summary>
    public Color(byte r, byte g, byte b, byte a)
    {
        R = r;
        G = g;
        B = b;
        A = a;
    }

    /// <summary>
    /// Constructor without transparency, the color is made opaque by setting <see cref="F:Raylib_cs.Color.A" /> to 255
    /// </summary>
    public Color(byte r, byte g, byte b)
    {
        R = r;
        G = g;
        B = b;
        A = byte.MaxValue;
    }

    /// <summary>
    /// <inheritdoc cref="M:Raylib_cs.Color.#ctor(System.Byte,System.Byte,System.Byte,System.Byte)" />.
    /// Accepts <see cref="T:System.Int32" />'s and converts them into <see cref="T:System.Byte" />'s by <see cref="M:System.Convert.ToByte(System.Int32)" />
    /// </summary>
    public Color(int r, int g, int b, int a)
    {
        R = Convert.ToByte(r);
        G = Convert.ToByte(g);
        B = Convert.ToByte(b);
        A = Convert.ToByte(a);
    }

    /// <summary>
    /// <inheritdoc cref="M:Raylib_cs.Color.#ctor(System.Byte,System.Byte,System.Byte)" />.
    /// Accepts <see cref="T:System.Int32" />'s and converts them into <see cref="T:System.Byte" />'s by <see cref="M:System.Convert.ToByte(System.Int32)" />
    /// </summary>
    public Color(int r, int g, int b)
    {
        R = Convert.ToByte(r);
        G = Convert.ToByte(g);
        B = Convert.ToByte(b);
        A = byte.MaxValue;
    }

    /// <summary>
    /// <inheritdoc cref="M:Raylib_cs.Color.#ctor(System.Byte,System.Byte,System.Byte,System.Byte)" />.
    /// Accepts <see cref="T:System.Single" />'s, upscales and clamps them to the range 0..255.
    /// Then they are converted to <see cref="T:System.Byte" />'s by rounding.
    /// </summary>
    public Color(float r, float g, float b, float a)
    {
        R = (byte)(Math.Clamp(r, 0f, 1f) * 255f);
        G = (byte)(Math.Clamp(g, 0f, 1f) * 255f);
        B = (byte)(Math.Clamp(b, 0f, 1f) * 255f);
        A = (byte)(Math.Clamp(a, 0f, 1f) * 255f);
    }

    /// <summary>
    /// <inheritdoc cref="M:Raylib_cs.Color.#ctor(System.Byte,System.Byte,System.Byte)" />.
    /// Accepts <see cref="T:System.Single" />'s, upscales and clamps them to the range 0...255.
    /// Then they are converted to <see cref="T:System.Byte" />'s by rounding.
    /// </summary>
    public Color(float r, float g, float b)
    {
        R = (byte)(Math.Clamp(r, 0f, 1f) * 255f);
        G = (byte)(Math.Clamp(g, 0f, 1f) * 255f);
        B = (byte)(Math.Clamp(b, 0f, 1f) * 255f);
        A = byte.MaxValue;
    }

    /// <summary>
    /// Construct a colour from a hex code in any of the following formats.
    /// <list>
    ///     <item>#RGB</item>
    ///     <item>#RGBA</item>
    ///     <item>#RRGGBB</item>
    ///     <item>#RRGGBBAA</item>
    /// </list>
    /// </summary>
    /// <param name="hex"></param>
    public Color(string hex)
    {
        ArgumentNullException.ThrowIfNull(hex);

        string clean = hex.StartsWith('#') ? hex[1..] : hex;
        if (clean.Length is not (3 or 4 or 6 or 8))
            throw new FormatException($"Hex color must be 3, 4, 6, or 8 digits: '{hex}'.");

        uint rgba = uint.Parse(clean, NumberStyles.HexNumber, CultureInfo.InvariantCulture);

        switch (clean.Length)
        {
            case 3: // RGB.
                R = (byte)(((rgba >> 8) & 0xF) * 17);
                G = (byte)(((rgba >> 4) & 0xF) * 17);
                B = (byte)((rgba & 0xF) * 17);
                A = 255;
                break;

            case 4: // RGBA.
                R = (byte)(((rgba >> 12) & 0xF) * 17);
                G = (byte)(((rgba >> 8) & 0xF) * 17);
                B = (byte)(((rgba >> 4) & 0xF) * 17);
                A = (byte)((rgba & 0xF) * 17);
                break;

            case 6: // RRGGBB.
                R = (byte)((rgba >> 16) & 0xFF);
                G = (byte)((rgba >> 8) & 0xFF);
                B = (byte)(rgba & 0xFF);
                A = 255;
                break;

            case 8: // RRGGBBAA.
                R = (byte)((rgba >> 24) & 0xFF);
                G = (byte)((rgba >> 16) & 0xFF);
                B = (byte)((rgba >> 8) & 0xFF);
                A = (byte)(rgba & 0xFF);
                break;
        }
    }

    /// <summary>
    /// Convert a Color into a hex code in the base format of #RRGGBB.
    /// </summary>
    /// <param name="includeAlpha">Include the alpha channel to make the format #RRGGBBAA.</param>
    /// <param name="includeHash">Include the hash at the start of the string. True by default.</param>
    /// <returns></returns>
    public string ToHex(bool includeAlpha = false, bool includeHash = true)
    {
        string prefix = includeHash ? "#" : string.Empty;

        return includeAlpha
            ? $"{prefix}{R:X2}{G:X2}{B:X2}{A:X2}"
            : $"{prefix}{R:X2}{G:X2}{B:X2}";
    }

    public void GetHSV(out float h, out float s, out float v)
    {
        float num = (float)(int)R / 255f;
        float num2 = (float)(int)G / 255f;
        float num3 = (float)(int)B / 255f;
        float num4 = MathF.Max(num, MathF.Max(num2, num3));
        float num5 = MathF.Min(num, MathF.Min(num2, num3));
        float num6 = num4 - num5;
        v = num4;
        s = ((num4 == 0f) ? 0f : (num6 / num4));
        if (num6 == 0f)
        {
            h = 0f;
        }
        else if (num4 == num)
        {
            h = 60f * ((num2 - num3) / num6 % 6f);
        }
        else if (num4 == num2)
        {
            h = 60f * ((num3 - num) / num6 + 2f);
        }
        else
        {
            h = 60f * ((num - num2) / num6 + 4f);
        }
        if (h < 0f)
        {
            h += 360f;
        }
    }

    public static Color FromHSV(float h, float s, float v)
    {
        float num = v * s;
        float num2 = num * (1f - MathF.Abs(h / 60f % 2f - 1f));
        float num3 = v - num;
        float num4;
        float num5;
        float num6;
        if (h < 60f)
        {
            num4 = num;
            num5 = num2;
            num6 = 0f;
        }
        else if (h < 120f)
        {
            num4 = num2;
            num5 = num;
            num6 = 0f;
        }
        else if (h < 180f)
        {
            num4 = 0f;
            num5 = num;
            num6 = num2;
        }
        else if (h < 240f)
        {
            num4 = 0f;
            num5 = num2;
            num6 = num;
        }
        else if (h < 300f)
        {
            num4 = num2;
            num5 = 0f;
            num6 = num;
        }
        else
        {
            num4 = num;
            num5 = 0f;
            num6 = num2;
        }
        byte r = (byte)((num4 + num3) * 255f + 0.5f);
        byte g = (byte)((num5 + num3) * 255f + 0.5f);
        byte b = (byte)((num6 + num3) * 255f + 0.5f);
        return new Color(r, g, b, byte.MaxValue);
    }

    public static Color Lerp(Color origin, Color target, float t)
    {
        byte r = LerpB(origin.R, target.R, t);
        byte g = LerpB(origin.G, target.G, t);
        byte b = LerpB(origin.B, target.B, t);
        byte a = LerpB(origin.A, target.A, t);
        return new Color(r, g, b, a);
    }

    private static byte LerpB(byte a, byte b, float t)
    {
        return (byte)((float)(int)a + (float)(b - a) * t);
    }

    public RlColor AsRaylib() => new(R, G, B, A);

    public static implicit operator RlColor(Color c) => new(c.R, c.G, c.B, c.A);
    public static implicit operator Color(RlColor c) => new(c.R, c.G, c.B, c.A);
}