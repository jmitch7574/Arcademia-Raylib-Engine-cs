using System;
using System.Numerics;

using Raylib_cs;

namespace ArcademiaEngine.Core;

public static class Arrows
{
    public static void DrawArrow(Vector2 baseOrigin, Vector2 direction, float length, float thickness, float fletchLength, float fletchAngle, Color color)
    {
        // Convert fletchAngle to radians: (180.0f - fletchAngle) * DEG2RAD
        float fletchAngleRad = (180.0f - fletchAngle) * (MathF.PI / 180.0f);

        Vector2 endPos = baseOrigin + (direction * length);

        // Main Length
        Raylib.DrawLineEx(baseOrigin, endPos, thickness, color);

        endPos -= direction * (thickness / 2.5f);

        float cosFletch = MathF.Cos(fletchAngleRad);
        float sinFletch = MathF.Sin(fletchAngleRad);

        // 2D Rotation matrix transformations
        Vector2 leftFletchDirection = new Vector2(
            (direction.X * cosFletch) - (direction.Y * sinFletch),
            (direction.X * sinFletch) + (direction.Y * cosFletch)
        );

        // cos(-x) = cos(x), sin(-x) = -sin(x)
        Vector2 rightFletchDirection = new Vector2(
            (direction.X * cosFletch) - (direction.Y * -sinFletch),
            (direction.X * -sinFletch) + (direction.Y * cosFletch)
        );

        // Draw fletches
        Raylib.DrawLineEx(endPos, endPos + (leftFletchDirection * fletchLength), thickness, color);
        Raylib.DrawLineEx(endPos, endPos + (rightFletchDirection * fletchLength), thickness, color);
    }
}