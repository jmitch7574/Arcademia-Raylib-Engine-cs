// Port of gui_curve_editor.h v1.0: a cubic Hermite editor for animation curves

using System;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using RayguiSharp.Internal;
using Raylib_cs;
using static RayguiSharp.Raygui;

namespace RayguiSharp.Components;

/// <summary>
/// One control point of a <see cref="GuiCurveEditorState"/> curve: a normalized position and its
/// left/right tangents, each optionally linearized against its neighbor.
/// </summary>
public struct GuiCurveEditorPoint
{
    /// <summary>Normalized position, both axes in <c>[0, 1]</c>.</summary>
    public Vector2 Position;

    /// <summary>Left and right derivatives of the 1D curve at this point.</summary>
    public Vector2 Tangents;

    /// <summary>When set, <see cref="GuiCurveEditorComponent.GuiCurveEditor"/> recomputes the left tangent to linearize the segment to the previous point.</summary>
    public bool LeftLinear;

    /// <summary>When set, <see cref="GuiCurveEditorComponent.GuiCurveEditor"/> recomputes the right tangent to linearize the segment to the next point.</summary>
    public bool RightLinear;
}

/// <remarks>
/// C: <c>GuiCurveEditorPoint points[GUI_CURVE_EDITOR_MAX_POINTS]</c>. A fixed buffer of a
/// non-primitive element type has no C# equivalent (<c>fixed</c> only allows unmanaged
/// primitives), so this inline array is the .NET 8+ substitute: the same contiguous, no
/// heap-indirection layout, indexed the same way.
/// </remarks>
[InlineArray(GuiCurveEditorComponent.MaxPoints)]
public struct GuiCurveEditorPointBuffer
{
    private GuiCurveEditorPoint element0;
}

/// <summary>
/// State for <see cref="GuiCurveEditorComponent.GuiCurveEditor"/>. Create with
/// <see cref="GuiCurveEditorComponent.InitGuiCurveEditor"/>.
/// </summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public struct GuiCurveEditorState
{
    /// <summary>Curve value at y = 0.</summary>
    public float Start;

    /// <summary>Curve value at y = 1.</summary>
    public float End;

    /// <summary>Index into <see cref="Points"/> of the point currently being edited.</summary>
    public int SelectedIndex;

    /// <summary>Unsorted control points, at least one. Only the first <see cref="NumPoints"/> entries are valid.</summary>
    public GuiCurveEditorPointBuffer Points;

    /// <summary>Number of valid entries in <see cref="Points"/>.</summary>
    public int NumPoints;

    /// <summary>Whether the selected point's left tangent handle is being dragged.</summary>
    public bool EditLeftTangent;

    /// <summary>Whether the selected point's right tangent handle is being dragged.</summary>
    public bool EditRightTangent;

    /// <summary>Offset between the mouse and the dragged point's position, set on pick-up so the point does not jump to the pointer.</summary>
    public Vector2 MouseOffset;

    private readonly string DebuggerDisplay => $"points={NumPoints} selected={SelectedIndex}";
}

/// <summary>
/// A cubic Hermite curve editor for making animation curves, ported from raygui's
/// <c>examples/animation_curve/gui_curve_editor.h</c>.
/// </summary>
/// <remarks>
/// Built-in interactions: left click to move or add a point or drag a tangent handle (hold
/// SHIFT while dragging a tangent to break its left/right symmetry); right click to remove a
/// point.
/// </remarks>
public static unsafe class GuiCurveEditorComponent
{
    /// <summary>C: <c>GUI_CURVE_EDITOR_MAX_POINTS</c>.</summary>
    public const int MaxPoints = 30;

    /// <summary>Creates a new curve editor state: a single point at (0.5, 0.5), output range [0, 1].</summary>
    public static GuiCurveEditorState InitGuiCurveEditor()
    {
        GuiCurveEditorState state = default;

        state.Start = 0;
        state.End = 1;
        state.SelectedIndex = 0;
        state.EditLeftTangent = false;
        state.EditRightTangent = false;
        state.MouseOffset = new Vector2(0.0f, 0.0f);

        state.NumPoints = 1;
        state.Points[0] = new GuiCurveEditorPoint
        {
            Position = new Vector2(0.5f, 0.5f),
            Tangents = new Vector2(0.0f, 0.0f),
            LeftLinear = false,
            RightLinear = false
        };

        return state;
    }

    /// <summary>
    /// Evaluates the curve at <paramref name="t"/> (normalized, <c>[0, 1]</c>), returning a value
    /// in <c>[state.Start, state.End]</c>.
    /// </summary>
    public static float GuiCurveEval(ref GuiCurveEditorState state, float t)
    {
        Span<int> sorted = stackalloc int[MaxPoints];
        SortPointIndices(ref state, sorted);

        if (state.NumPoints == 0)
        {
            return state.Start;
        }

        ref GuiCurveEditorPoint first = ref state.Points[sorted[0]];

        if (t <= first.Position.X)
        {
            return state.Start + ((state.End - state.Start) * first.Position.Y);
        }

        ref GuiCurveEditorPoint last = ref state.Points[sorted[state.NumPoints - 1]];

        if (t >= last.Position.X)
        {
            return state.Start + ((state.End - state.Start) * last.Position.Y);
        }

        for (int i = 0; i < state.NumPoints - 1; i++)
        {
            ref GuiCurveEditorPoint p1 = ref state.Points[sorted[i]];
            ref GuiCurveEditorPoint p2 = ref state.Points[sorted[i + 1]];

            if (!((t >= p1.Position.X) && (t < p2.Position.X)) || (p1.Position.X == p2.Position.X))
            {
                continue;
            }

            float scale = p2.Position.X - p1.Position.X;
            float localT = (t - p1.Position.X) / scale;
            float startTangent = scale * p1.Tangents.Y;
            float endTangent = scale * p2.Tangents.X;
            float t2 = localT * localT;
            float t3 = t2 * localT;

            return state.Start + ((state.End - state.Start) * (((2 * t3) - (3 * t2) + 1) * p1.Position.Y
                + (t3 - (2 * t2) + localT) * startTangent
                + ((3 * t2) - (2 * t3)) * p2.Position.Y
                + (t3 - t2) * endTangent));
        }

        return state.Start;
    }

    /// <summary>Updates and draws the curve editor.</summary>
    public static void GuiCurveEditor(ref GuiCurveEditorState state, Rectangle bounds)
    {
        const float pointSize = 10.0f;
        float fontSize = GuiGetStyle((int)GuiControl.Default, (int)GuiDefaultProperty.TextSize);
        float handleLength = pointSize * 2.5f;
        float handleSize = pointSize / 1.5f;

        Rectangle innerBounds = new Rectangle(bounds.X + fontSize, bounds.Y + fontSize, bounds.Width - (2 * fontSize), bounds.Height - (2 * fontSize));
        Vector2 mouse = GuiInput.PointerPosition;
        Vector2 mouseLocal = new Vector2((mouse.X - innerBounds.X) / innerBounds.Width, (innerBounds.Y + innerBounds.Height - mouse.Y) / innerBounds.Height);

        int hoveredPointIndex = -1;

        for (int i = 0; i < state.NumPoints; i++)
        {
            ref GuiCurveEditorPoint p = ref state.Points[i];
            Vector2 screenPos = new Vector2((p.Position.X * innerBounds.Width) + innerBounds.X, innerBounds.Y + innerBounds.Height - (p.Position.Y * innerBounds.Height));
            Rectangle pointRect = new Rectangle(screenPos.X - (pointSize / 2.0f), screenPos.Y - (pointSize / 2.0f), pointSize, pointSize);

            if (RaylibBackend.CheckCollisionPointRec(mouse, pointRect))
            {
                hoveredPointIndex = i;
                break;
            }
        }

        if (GuiInput.ButtonReleased)
        {
            state.EditLeftTangent = false;
            state.EditRightTangent = false;
        }

        if (GuiInput.ButtonPressed && (state.SelectedIndex != -1) && RaylibBackend.CheckCollisionPointRec(mouse, bounds))
        {
            ref GuiCurveEditorPoint p = ref state.Points[state.SelectedIndex];
            Vector2 screenPos = new Vector2((p.Position.X * innerBounds.Width) + innerBounds.X, innerBounds.Y + innerBounds.Height - (p.Position.Y * innerBounds.Height));

            Vector2 target = new Vector2(((p.Position.X - 1) * innerBounds.Width) + innerBounds.X, innerBounds.Y + innerBounds.Height - ((p.Position.Y - p.Tangents.X) * innerBounds.Height));
            Vector2 dir = new Vector2(target.X - screenPos.X, target.Y - screenPos.Y);
            float d = MathF.Sqrt((dir.X * dir.X) + (dir.Y * dir.Y));
            Vector2 control = new Vector2(screenPos.X + (dir.X / d * handleLength), screenPos.Y + (dir.Y / d * handleLength));
            Rectangle controlRect = new Rectangle(control.X - (handleSize / 2.0f), control.Y - (handleSize / 2.0f), handleSize, handleSize);

            if (RaylibBackend.CheckCollisionPointRec(mouse, controlRect))
            {
                state.EditLeftTangent = true;
            }

            target = new Vector2(((p.Position.X + 1) * innerBounds.Width) + innerBounds.X, innerBounds.Y + innerBounds.Height - ((p.Position.Y + p.Tangents.Y) * innerBounds.Height));
            dir = new Vector2(target.X - screenPos.X, target.Y - screenPos.Y);
            d = MathF.Sqrt((dir.X * dir.X) + (dir.Y * dir.Y));
            control = new Vector2(screenPos.X + (dir.X / d * handleLength), screenPos.Y + (dir.Y / d * handleLength));
            controlRect = new Rectangle(control.X - (handleSize / 2.0f), control.Y - (handleSize / 2.0f), handleSize, handleSize);

            if (RaylibBackend.CheckCollisionPointRec(mouse, controlRect))
            {
                state.EditRightTangent = true;
            }
        }

        bool shiftDown = RaylibBackend.IsKeyDown((int)KeyboardKey.LeftShift) || RaylibBackend.IsKeyDown((int)KeyboardKey.RightShift);

        if (GuiInput.ButtonDown && state.EditRightTangent)
        {
            ref GuiCurveEditorPoint p = ref state.Points[state.SelectedIndex];
            Vector2 dir = new Vector2(mouseLocal.X - p.Position.X, mouseLocal.Y - p.Position.Y);

            p.Tangents.Y = dir.X < 0.001f ? dir.Y / 0.001f : dir.Y / dir.X;
            p.RightLinear = false;

            if (!shiftDown)
            {
                p.Tangents.X = p.Tangents.Y;
                p.LeftLinear = false;
            }
        }
        else if (GuiInput.ButtonDown && state.EditLeftTangent)
        {
            ref GuiCurveEditorPoint p = ref state.Points[state.SelectedIndex];
            Vector2 dir = new Vector2(mouseLocal.X - p.Position.X, mouseLocal.Y - p.Position.Y);

            p.Tangents.X = dir.X > -0.001f ? dir.Y / -0.001f : dir.Y / dir.X;
            p.LeftLinear = false;

            if (!shiftDown)
            {
                p.Tangents.Y = p.Tangents.X;
                p.RightLinear = false;
            }
        }
        else if (GuiInput.ButtonPressed && (hoveredPointIndex != -1) && RaylibBackend.CheckCollisionPointRec(mouse, bounds))
        {
            state.SelectedIndex = hoveredPointIndex;
            ref GuiCurveEditorPoint p = ref state.Points[state.SelectedIndex];
            state.MouseOffset = new Vector2(p.Position.X - mouseLocal.X, p.Position.Y - mouseLocal.Y);
        }
        else if (RaylibBackend.IsMouseButtonPressed((int)MouseButton.Right) && (hoveredPointIndex != -1) && RaylibBackend.CheckCollisionPointRec(mouse, bounds) && (state.NumPoints > 1))
        {
            state.SelectedIndex = 0;
            state.EditLeftTangent = false;
            state.EditRightTangent = false;

            state.NumPoints -= 1;

            for (int i = hoveredPointIndex; i < state.NumPoints; i++)
            {
                state.Points[i] = state.Points[i + 1];
            }
        }
        else if (GuiInput.ButtonPressed && RaylibBackend.CheckCollisionPointRec(mouse, innerBounds) && (state.NumPoints < MaxPoints))
        {
            state.EditLeftTangent = false;
            state.EditRightTangent = false;

            state.Points[state.NumPoints] = new GuiCurveEditorPoint
            {
                Tangents = new Vector2(0.0f, 0.0f),
                Position = mouseLocal,
                LeftLinear = false,
                RightLinear = false
            };

            state.SelectedIndex = state.NumPoints;
            state.NumPoints += 1;

            state.MouseOffset = new Vector2(0, 0);
        }
        else if ((state.SelectedIndex != -1) && GuiInput.ButtonDown && RaylibBackend.CheckCollisionPointRec(mouse, bounds))
        {
            ref GuiCurveEditorPoint p = ref state.Points[state.SelectedIndex];
            Vector2 newLocalPos = new Vector2(mouseLocal.X + state.MouseOffset.X, mouseLocal.Y + state.MouseOffset.Y);

            p.Position.X = newLocalPos.X < 0 ? 0 : newLocalPos.X > 1 ? 1 : newLocalPos.X;
            p.Position.Y = newLocalPos.Y < 0 ? 0 : newLocalPos.Y > 1 ? 1 : newLocalPos.Y;
        }

        Span<int> sorted = stackalloc int[MaxPoints];
        SortPointIndices(ref state, sorted);

        for (int i = 0; i < state.NumPoints; i++)
        {
            ref GuiCurveEditorPoint p = ref state.Points[sorted[i]];

            if ((i > 0) && p.LeftLinear)
            {
                ref GuiCurveEditorPoint p2 = ref state.Points[sorted[i - 1]];
                Vector2 dir = new Vector2(p2.Position.X - p.Position.X, p2.Position.Y - p.Position.Y);
                p.Tangents.X = dir.X == 0 ? 0 : dir.Y / dir.X;
            }

            if ((i < state.NumPoints - 1) && p.RightLinear)
            {
                ref GuiCurveEditorPoint p2 = ref state.Points[sorted[i + 1]];
                Vector2 dir = new Vector2(p2.Position.X - p.Position.X, p2.Position.Y - p.Position.Y);
                p.Tangents.Y = dir.X == 0 ? 0 : dir.Y / dir.X;
            }
        }

        DrawCurveEditor(ref state, bounds, innerBounds, mouse, sorted, hoveredPointIndex, fontSize, pointSize, handleLength, handleSize);
    }

    private static void DrawCurveEditor(ref GuiCurveEditorState state, Rectangle bounds, Rectangle innerBounds, Vector2 mouse, Span<int> sorted, int hoveredPointIndex, float fontSize, float pointSize, float handleLength, float handleSize)
    {
        RaylibBackend.DrawRectangle((int)bounds.X, (int)bounds.Y, (int)bounds.Width, (int)bounds.Height, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Default, (int)GuiDefaultProperty.BackgroundColor)));

        Color lineColor = RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Default, (int)GuiControlProperty.BorderColorNormal));

        RaylibBackend.DrawLine((int)bounds.X, (int)innerBounds.Y, (int)(bounds.X + bounds.Width), (int)innerBounds.Y, lineColor);
        RaylibBackend.DrawLine((int)bounds.X, (int)(innerBounds.Y + (innerBounds.Height / 2)), (int)(bounds.X + bounds.Width), (int)(innerBounds.Y + (innerBounds.Height / 2)), lineColor);
        RaylibBackend.DrawLine((int)bounds.X, (int)(innerBounds.Y + innerBounds.Height), (int)(bounds.X + bounds.Width), (int)(innerBounds.Y + innerBounds.Height), lineColor);

        RaylibBackend.DrawLine((int)innerBounds.X, (int)bounds.Y, (int)innerBounds.X, (int)(bounds.Y + bounds.Height), lineColor);
        RaylibBackend.DrawLine((int)(innerBounds.X + (innerBounds.Width / 4)), (int)bounds.Y, (int)(innerBounds.X + (innerBounds.Width / 4)), (int)(bounds.Y + bounds.Height), lineColor);
        RaylibBackend.DrawLine((int)(innerBounds.X + (innerBounds.Width / 2)), (int)bounds.Y, (int)(innerBounds.X + (innerBounds.Width / 2)), (int)(bounds.Y + bounds.Height), lineColor);
        RaylibBackend.DrawLine((int)(innerBounds.X + (3 * innerBounds.Width / 4)), (int)bounds.Y, (int)(innerBounds.X + (3 * innerBounds.Width / 4)), (int)(bounds.Y + bounds.Height), lineColor);
        RaylibBackend.DrawLine((int)(innerBounds.X + innerBounds.Width), (int)bounds.Y, (int)(innerBounds.X + innerBounds.Width), (int)(bounds.Y + bounds.Height), lineColor);

        Font font = GuiGetFont();
        float textSpacing = GuiGetStyle((int)GuiControl.Default, (int)GuiDefaultProperty.TextSpacing);

        DrawLiteral(font, "0"u8, new Vector2(innerBounds.X, bounds.Y + bounds.Height - fontSize), fontSize, textSpacing, lineColor);
        DrawLiteral(font, "0.25"u8, new Vector2(innerBounds.X + (innerBounds.Width / 4.0f), bounds.Y + bounds.Height - fontSize), fontSize, textSpacing, lineColor);
        DrawLiteral(font, "0.5"u8, new Vector2(innerBounds.X + (innerBounds.Width / 2.0f), bounds.Y + bounds.Height - fontSize), fontSize, textSpacing, lineColor);
        DrawLiteral(font, "0.75"u8, new Vector2(innerBounds.X + (3.0f * innerBounds.Width / 4.0f), bounds.Y + bounds.Height - fontSize), fontSize, textSpacing, lineColor);
        DrawLiteral(font, "1"u8, new Vector2(innerBounds.X + innerBounds.Width, bounds.Y + bounds.Height - fontSize), fontSize, textSpacing, lineColor);

        DrawFloat(font, state.Start, new Vector2(innerBounds.X, innerBounds.Y - fontSize + innerBounds.Height), fontSize, textSpacing, lineColor);
        DrawFloat(font, state.Start + ((state.End - state.Start) / 2.0f), new Vector2(innerBounds.X, innerBounds.Y - fontSize + (innerBounds.Height / 2.0f)), fontSize, textSpacing, lineColor);
        DrawFloat(font, state.End, new Vector2(innerBounds.X, innerBounds.Y), fontSize, textSpacing, lineColor);

        if (RaylibBackend.CheckCollisionPointRec(mouse, bounds))
        {
            RaylibBackend.DrawRectangleLines((int)bounds.X, (int)bounds.Y, (int)bounds.Width, (int)bounds.Height, RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Default, (int)GuiControlProperty.BorderColorFocused)));
        }
        else
        {
            RaylibBackend.DrawRectangleLines((int)bounds.X, (int)bounds.Y, (int)bounds.Width, (int)bounds.Height, lineColor);
        }

        for (int i = 0; i < state.NumPoints; i++)
        {
            ref GuiCurveEditorPoint p = ref state.Points[sorted[i]];

            Vector2 screenPos = new Vector2((p.Position.X * innerBounds.Width) + innerBounds.X, innerBounds.Y + innerBounds.Height - (p.Position.Y * innerBounds.Height));
            Rectangle pointRect = new Rectangle(screenPos.X - (pointSize / 2.0f), screenPos.Y - (pointSize / 2.0f), pointSize, pointSize);

            Color pointColor;
            Color pointBorderColor;

            if (sorted[i] == state.SelectedIndex)
            {
                if (i > 0)
                {
                    DrawTangentHandle(ref p, screenPos, new Vector2(-1, -p.Tangents.X), innerBounds, mouse, handleLength, handleSize, state.EditLeftTangent);
                }

                if (i < state.NumPoints - 1)
                {
                    DrawTangentHandle(ref p, screenPos, new Vector2(1, p.Tangents.Y), innerBounds, mouse, handleLength, handleSize, state.EditRightTangent);
                }

                pointColor = RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Default, (int)GuiControlProperty.BaseColorPressed));
                pointBorderColor = RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Default, (int)GuiControlProperty.BorderColorNormal));
            }
            else if ((hoveredPointIndex != -1) && (sorted[i] == hoveredPointIndex))
            {
                pointColor = RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Default, (int)GuiControlProperty.BaseColorFocused));
                pointBorderColor = RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Default, (int)GuiControlProperty.BorderColorNormal));
            }
            else
            {
                pointColor = RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Button, (int)GuiControlProperty.BaseColorNormal));
                pointBorderColor = RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Button, (int)GuiControlProperty.BorderColorNormal));
            }

            RaylibBackend.DrawRectangle((int)pointRect.X, (int)pointRect.Y, (int)pointRect.Width, (int)pointRect.Height, pointColor);
            RaylibBackend.DrawRectangleLines((int)pointRect.X, (int)pointRect.Y, (int)pointRect.Width, (int)pointRect.Height, pointBorderColor);
        }

        Color curveColor = RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Label, (int)GuiControlProperty.TextColorFocused));

        if (state.NumPoints == 1)
        {
            ref GuiCurveEditorPoint p = ref state.Points[sorted[0]];
            Vector2 screenPos = new Vector2((p.Position.X * innerBounds.Width) + innerBounds.X, innerBounds.Y + innerBounds.Height - (p.Position.Y * innerBounds.Height));
            RaylibBackend.DrawLine((int)innerBounds.X, (int)screenPos.Y, (int)(innerBounds.X + innerBounds.Width), (int)screenPos.Y, curveColor);
        }
        else
        {
            for (int i = 0; i < state.NumPoints - 1; i++)
            {
                ref GuiCurveEditorPoint p1 = ref state.Points[sorted[i]];
                ref GuiCurveEditorPoint p2 = ref state.Points[sorted[i + 1]];
                Vector2 screenPos1 = new Vector2((p1.Position.X * innerBounds.Width) + innerBounds.X, innerBounds.Y + innerBounds.Height - (p1.Position.Y * innerBounds.Height));
                Vector2 screenPos2 = new Vector2((p2.Position.X * innerBounds.Width) + innerBounds.X, innerBounds.Y + innerBounds.Height - (p2.Position.Y * innerBounds.Height));

                if ((screenPos1.X > innerBounds.X) && (i == 0))
                {
                    RaylibBackend.DrawLine((int)innerBounds.X, (int)screenPos1.Y, (int)screenPos1.X, (int)screenPos1.Y, curveColor);
                }

                if ((screenPos2.X < innerBounds.X + innerBounds.Width) && (i == state.NumPoints - 2))
                {
                    RaylibBackend.DrawLine((int)screenPos2.X, (int)screenPos2.Y, (int)(innerBounds.X + innerBounds.Width), (int)screenPos2.Y, curveColor);
                }

                float scale = (p2.Position.X - p1.Position.X) / 3.0f;
                Vector2 offset1 = new Vector2(scale, scale * p1.Tangents.Y);
                Vector2 offset2 = new Vector2(-scale, -scale * p2.Tangents.X);

                Vector2 c1 = new Vector2(p1.Position.X + offset1.X, p1.Position.Y + offset1.Y);
                Vector2 c2 = new Vector2(p2.Position.X + offset2.X, p2.Position.Y + offset2.Y);

                Vector2 screenC1 = new Vector2((c1.X * innerBounds.Width) + innerBounds.X, innerBounds.Y + innerBounds.Height - (c1.Y * innerBounds.Height));
                Vector2 screenC2 = new Vector2((c2.X * innerBounds.Width) + innerBounds.X, innerBounds.Y + innerBounds.Height - (c2.Y * innerBounds.Height));

                RaylibBackend.DrawSplineSegmentBezierCubic(screenPos1, screenC1, screenC2, screenPos2, 1, curveColor);
            }
        }
    }

    private static void DrawTangentHandle(ref GuiCurveEditorPoint p, Vector2 screenPos, Vector2 targetOffset, Rectangle innerBounds, Vector2 mouse, float handleLength, float handleSize, bool editing)
    {
        Vector2 target = new Vector2(((p.Position.X + targetOffset.X) * innerBounds.Width) + innerBounds.X, innerBounds.Y + innerBounds.Height - ((p.Position.Y + targetOffset.Y) * innerBounds.Height));
        Vector2 dir = new Vector2(target.X - screenPos.X, target.Y - screenPos.Y);
        float d = MathF.Sqrt((dir.X * dir.X) + (dir.Y * dir.Y));
        Vector2 control = new Vector2(screenPos.X + (dir.X / d * handleLength), screenPos.Y + (dir.Y / d * handleLength));
        Rectangle controlRect = new Rectangle(control.X - (handleSize / 2.0f), control.Y - (handleSize / 2.0f), handleSize, handleSize);

        Color controlColor;

        if (editing)
        {
            controlColor = RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Default, (int)GuiControlProperty.BaseColorPressed));
        }
        else if (RaylibBackend.CheckCollisionPointRec(mouse, controlRect))
        {
            controlColor = RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Default, (int)GuiControlProperty.BaseColorFocused));
        }
        else
        {
            controlColor = RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.Button, (int)GuiControlProperty.BaseColorNormal));
        }

        RaylibBackend.DrawLine((int)screenPos.X, (int)screenPos.Y, (int)control.X, (int)control.Y, controlColor);
        RaylibBackend.DrawRectangle((int)controlRect.X, (int)controlRect.Y, (int)controlRect.Width, (int)controlRect.Height, controlColor);
        RaylibBackend.DrawRectangleLines((int)controlRect.X, (int)controlRect.Y, (int)controlRect.Width, (int)controlRect.Height, controlColor);
    }

    private static void DrawLiteral(Font font, ReadOnlySpan<byte> literalUtf8, Vector2 position, float fontSize, float spacing, Color color)
    {
        fixed (byte* text = literalUtf8)
        {
            RaylibBackend.DrawTextEx(font, (sbyte*)text, position, fontSize, spacing, color);
        }
    }

    private static void DrawFloat(Font font, float value, Vector2 position, float fontSize, float spacing, Color color)
    {
        Span<byte> buffer = stackalloc byte[32];
        Utf8Format.FormatFloat2(buffer, value);

        fixed (byte* text = buffer)
        {
            RaylibBackend.DrawTextEx(font, (sbyte*)text, position, fontSize, spacing, color);
        }
    }

    // C: qsort over a `GuiCurveEditorPoint*` array. A fixed buffer of non-primitive elements has
    // no C# equivalent, so this sorts point indices instead of pointers, and mutates through
    // `ref state.Points[sorted[i]]` wherever C dereferences a sorted pointer. Plain insertion
    // sort, not a direct qsort port: with at most 30 points the difference is unobservable except
    // for equal-x ties, which no scenario or example exercises.
    private static void SortPointIndices(ref GuiCurveEditorState state, Span<int> sorted)
    {
        for (int i = 0; i < state.NumPoints; i++)
        {
            sorted[i] = i;
        }

        for (int i = 1; i < state.NumPoints; i++)
        {
            int key = sorted[i];
            float keyX = state.Points[key].Position.X;
            int j = i - 1;

            while ((j >= 0) && (state.Points[sorted[j]].Position.X > keyX))
            {
                sorted[j + 1] = sorted[j];
                j--;
            }

            sorted[j + 1] = key;
        }
    }
}
