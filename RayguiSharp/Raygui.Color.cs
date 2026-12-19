// Port of raygui.h 5.0: Module Internal Functions Definition, color conversion

using System.Numerics;

namespace RayguiSharp;

public static unsafe partial class Raygui
{
    // Convert color data from RGB to HSV
    // NOTE: Color data should be passed normalized
    private static Vector3 ConvertRGBtoHSV(Vector3 rgb)
    {
        Vector3 hsv = default;
        float min = 0.0f;
        float max = 0.0f;
        float delta = 0.0f;

        min = (rgb.X < rgb.Y) ? rgb.X : rgb.Y;
        min = (min < rgb.Z) ? min : rgb.Z;

        max = (rgb.X > rgb.Y) ? rgb.X : rgb.Y;
        max = (max > rgb.Z) ? max : rgb.Z;

        hsv.Z = max;            // Value
        delta = max - min;

        if (delta < 0.00001f)
        {
            hsv.Y = 0.0f;
            hsv.X = 0.0f;           // Undefined, maybe NAN?
            return hsv;
        }

        if (max > 0.0f)
        {
            // NOTE: If max is 0, this divide would cause a crash
            hsv.Y = delta / max;    // Saturation
        }
        else
        {
            // NOTE: If max is 0, then r = g = b = 0, s = 0, h is undefined
            hsv.Y = 0.0f;
            hsv.X = 0.0f;           // Undefined, maybe NAN?
            return hsv;
        }

        // NOTE: Comparing float values could not work properly
        if (rgb.X >= max)
        {
            hsv.X = (rgb.Y - rgb.Z) / delta;    // Between yellow & magenta
        }
        else
        {
            if (rgb.Y >= max) hsv.X = 2.0f + ((rgb.Z - rgb.X) / delta);  // Between cyan & yellow
            else hsv.X = 4.0f + ((rgb.X - rgb.Y) / delta);      // Between magenta & cyan
        }

        hsv.X *= 60.0f;     // Convert to degrees

        if (hsv.X < 0.0f) hsv.X += 360.0f;

        return hsv;
    }

    // Convert color data from HSV to RGB
    // NOTE: Color data should be passed normalized
    private static Vector3 ConvertHSVtoRGB(Vector3 hsv)
    {
        Vector3 rgb = default;
        float hh = 0.0f, p = 0.0f, q = 0.0f, t = 0.0f, ff = 0.0f;
        long i = 0;

        // NOTE: Comparing float values could not work properly
        if (hsv.Y <= 0.0f)
        {
            rgb.X = hsv.Z;
            rgb.Y = hsv.Z;
            rgb.Z = hsv.Z;
            return rgb;
        }

        hh = hsv.X;
        if (hh >= 360.0f) hh = 0.0f;
        hh /= 60.0f;

        i = (long)hh;
        ff = hh - i;
        p = hsv.Z * (1.0f - hsv.Y);
        q = hsv.Z * (1.0f - (hsv.Y * ff));
        t = hsv.Z * (1.0f - (hsv.Y * (1.0f - ff)));

        switch (i)
        {
            case 0:
                rgb.X = hsv.Z;
                rgb.Y = t;
                rgb.Z = p;
                break;
            case 1:
                rgb.X = q;
                rgb.Y = hsv.Z;
                rgb.Z = p;
                break;
            case 2:
                rgb.X = p;
                rgb.Y = hsv.Z;
                rgb.Z = t;
                break;
            case 3:
                rgb.X = p;
                rgb.Y = q;
                rgb.Z = hsv.Z;
                break;
            case 4:
                rgb.X = t;
                rgb.Y = p;
                rgb.Z = hsv.Z;
                break;
            case 5:
            default:
                rgb.X = hsv.Z;
                rgb.Y = p;
                rgb.Z = q;
                break;
        }

        return rgb;
    }
}
