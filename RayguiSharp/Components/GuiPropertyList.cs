// Port of dm_property_list.h v1.0.1: a custom control that displays a set of properties as a list

using System;
using System.Diagnostics;
using System.IO;
using System.Numerics;
using System.Runtime.InteropServices;
using RayguiSharp.Internal;
using Raylib_cs;
using static RayguiSharp.Raygui;

namespace RayguiSharp.Components;

/// <summary>Kind of value a <see cref="GuiDMProperty"/> holds. C: <c>enum GuiDMPropertyTypes</c>.</summary>
public enum GuiDMPropertyType : short
{
    /// <summary>A checkbox, backed by <see cref="GuiDMPropertyValue.Bool"/>.</summary>
    Bool = 0,

    /// <summary>An integer spinner, backed by <see cref="GuiDMPropertyValue.Int"/>.</summary>
    Int,

    /// <summary>A float spinner, backed by <see cref="GuiDMPropertyValue.Float"/>.</summary>
    Float,

    /// <summary>A collapsible text box, backed by <see cref="GuiDMPropertyValue.Text"/>.</summary>
    Text,

    /// <summary>A combo box, backed by <see cref="GuiDMPropertyValue.Select"/>.</summary>
    Select,

    /// <summary>A collapsible 2D vector, backed by <see cref="GuiDMPropertyValue.Vector2"/>.</summary>
    Vector2,

    /// <summary>A collapsible 3D vector, backed by <see cref="GuiDMPropertyValue.Vector3"/>.</summary>
    Vector3,

    /// <summary>A collapsible 4D vector, backed by <see cref="GuiDMPropertyValue.Vector4"/>.</summary>
    Vector4,

    /// <summary>A collapsible rectangle, backed by <see cref="GuiDMPropertyValue.Rect"/>.</summary>
    Rect,

    /// <summary>A collapsible RGBA color, backed by <see cref="GuiDMPropertyValue.Color"/>.</summary>
    Color,

    /// <summary>A collapsible group of the next <see cref="GuiDMPropertyValue.Section"/> properties.</summary>
    Section
}

/// <summary>C: <c>enum GuiDMPropertyFlags</c>.</summary>
[Flags]
public enum GuiDMPropertyFlags : short
{
    /// <summary>No flags set.</summary>
    None = 0,

    /// <summary>Whether the property is expanded or collapsed.</summary>
    Collapsed = 1 << 0,

    /// <summary>Whether the property is disabled or enabled.</summary>
    Disabled = 1 << 1
}

/// <summary>C: <c>struct { int val; int min; int max; int step; }</c> (the <c>vint</c> union member).</summary>
public struct GuiDMPropertyIntValue
{
    /// <summary>Current value.</summary>
    public int Val;

    /// <summary>Minimum value; a range only applies when <see cref="Min"/> differs from <see cref="Max"/>.</summary>
    public int Min;

    /// <summary>Maximum value.</summary>
    public int Max;

    /// <summary>Amount the spinner buttons add or subtract per click.</summary>
    public int Step;
}

/// <summary>C: <c>struct { float val; float min; float max; float step; int precision; }</c> (the <c>vfloat</c> union member).</summary>
public struct GuiDMPropertyFloatValue
{
    /// <summary>Current value.</summary>
    public float Val;

    /// <summary>Minimum value; a range only applies when <see cref="Min"/> differs from <see cref="Max"/>.</summary>
    public float Min;

    /// <summary>Maximum value.</summary>
    public float Max;

    /// <summary>Amount the spinner buttons add or subtract per click.</summary>
    public float Step;

    /// <summary>Decimal digits to display, 1-7.</summary>
    public int Precision;
}

/// <summary>C: <c>struct { char* val; int size; }</c> (the <c>vtext</c> union member).</summary>
public unsafe struct GuiDMPropertyTextValue
{
    /// <summary>The editable buffer, owned by the caller (matches raygui's own text controls).</summary>
    public sbyte* Val;

    /// <summary>Buffer capacity including the terminator.</summary>
    public int Size;
}

/// <summary>C: <c>struct { char* val; int active; }</c> (the <c>vselect</c> union member).</summary>
public unsafe struct GuiDMPropertySelectValue
{
    /// <summary>Semicolon separated option list, owned by the caller.</summary>
    public sbyte* Val;

    /// <summary>Index of the selected option.</summary>
    public int Active;
}

/// <remarks>
/// C: <c>union { bool vbool; struct {...} vint; ...; } value</c>. A fixed buffer only allows
/// unmanaged primitives, so a true C union needs explicit layout instead — every field aliases
/// the same bytes, exactly like the C union does.
/// </remarks>
[StructLayout(LayoutKind.Explicit)]
public unsafe struct GuiDMPropertyValue
{
    /// <summary>Valid when <see cref="GuiDMProperty.Type"/> is <see cref="GuiDMPropertyType.Bool"/>.</summary>
    [FieldOffset(0)]
    public bool Bool;

    /// <summary>Valid when <see cref="GuiDMProperty.Type"/> is <see cref="GuiDMPropertyType.Int"/>.</summary>
    [FieldOffset(0)]
    public GuiDMPropertyIntValue Int;

    /// <summary>Valid when <see cref="GuiDMProperty.Type"/> is <see cref="GuiDMPropertyType.Float"/>.</summary>
    [FieldOffset(0)]
    public GuiDMPropertyFloatValue Float;

    /// <summary>Valid when <see cref="GuiDMProperty.Type"/> is <see cref="GuiDMPropertyType.Text"/>.</summary>
    [FieldOffset(0)]
    public GuiDMPropertyTextValue Text;

    /// <summary>Valid when <see cref="GuiDMProperty.Type"/> is <see cref="GuiDMPropertyType.Select"/>.</summary>
    [FieldOffset(0)]
    public GuiDMPropertySelectValue Select;

    /// <summary>Number of properties this section groups (collapsing it skips that many slots).</summary>
    [FieldOffset(0)]
    public int Section;

    /// <summary>Valid when <see cref="GuiDMProperty.Type"/> is <see cref="GuiDMPropertyType.Vector2"/>.</summary>
    [FieldOffset(0)]
    public Vector2 Vector2;

    /// <summary>Valid when <see cref="GuiDMProperty.Type"/> is <see cref="GuiDMPropertyType.Vector3"/>.</summary>
    [FieldOffset(0)]
    public Vector3 Vector3;

    /// <summary>Valid when <see cref="GuiDMProperty.Type"/> is <see cref="GuiDMPropertyType.Vector4"/>.</summary>
    [FieldOffset(0)]
    public Vector4 Vector4;

    /// <summary>Valid when <see cref="GuiDMProperty.Type"/> is <see cref="GuiDMPropertyType.Rect"/>.</summary>
    [FieldOffset(0)]
    public Rectangle Rect;

    /// <summary>Valid when <see cref="GuiDMProperty.Type"/> is <see cref="GuiDMPropertyType.Color"/>.</summary>
    [FieldOffset(0)]
    public Color Color;
}

/// <summary>
/// One entry of a <see cref="GuiDMPropertyListComponent.GuiDMPropertyList(Rectangle, Span{GuiDMProperty}, ref int, ref int)"/>.
/// Build with the
/// <c>P*</c> factory methods (<see cref="GuiDMPropertyListComponent.PBool"/> and so on), matching
/// the pinned header's <c>PBOOL</c>/<c>PINT</c>/... macros.
/// </summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public unsafe struct GuiDMProperty
{
    /// <summary>Display name, owned by the caller. May carry a leading <c>"#iconId#"</c> prefix.</summary>
    public sbyte* Name;

    /// <summary>Which member of <see cref="Value"/> is active.</summary>
    public GuiDMPropertyType Type;

    /// <summary>Collapsed/disabled state.</summary>
    public GuiDMPropertyFlags Flags;

    /// <summary>The property's value, interpreted according to <see cref="Type"/>.</summary>
    public GuiDMPropertyValue Value;

    /// <summary>Decodes <see cref="Name"/>, or <c>null</c> if it's a null pointer.</summary>
    public readonly string? GetName() => Name == null ? null : new string(Name, 0, GuiPropertyListText.Utf8Length(Name), System.Text.Encoding.UTF8);

    private readonly string DebuggerDisplay => $"{GetName() ?? "(null)"} : {Type}";
}

/// <summary>
/// A property list control that displays a set of typed, editable properties, ported from
/// raygui's <c>examples/property_list/dm_property_list.h</c>.
/// </summary>
/// <remarks>
/// Two exceptions to a literal, line-for-line port exist where one would crash instead of
/// misbehave (Span&lt;byte&gt; has no equivalent of C's tolerated out-of-bounds pointer
/// arithmetic): see <see cref="GuiDMValueBox"/>'s remarks.
/// </remarks>
public static unsafe class GuiDMPropertyListComponent
{
    // C: propSlots[], indexed by GuiDMPropertyType; how many LIST_ITEMS_HEIGHT-tall slots each
    // property type occupies.
    private static readonly int[] PropertySlots = { 1, 1, 1, 2, 1, 3, 4, 5, 5, 5, 1 };

    private const int PropertyPadding = 6;
    private const int PropertyIconSize = 16;
    private const int PropertyDecimalDigits = 3;

    // C: static int framesCounter/cursor inside GuiDMValueBox, module statics shared by every
    // call (the header's own comment: "only for a single active valuebox").
    private static int valueBoxFramesCounter;
    private static int valueBoxCursor;

    private const int ValueBoxCursorTimer = 6;
    private const int ValueBoxMaxChars = 31;
    private const int ValueBoxTextPadding = 2;

    /// <summary>
    /// Resets <see cref="GuiDMValueBox"/>'s shared cursor/blink state. Not part of the pinned
    /// header (which never needs it: a real application only ever has one property list active
    /// at a time); needed here because the pixel harness renders many independent scenarios in
    /// one process and this state would otherwise leak between them.
    /// </summary>
    public static void ResetEditState()
    {
        valueBoxFramesCounter = 0;
        valueBoxCursor = 0;
    }

    /// <summary>
    /// Reinterprets a UTF-8 string literal (<c>"text"u8</c>) as an <see cref="sbyte"/> pointer,
    /// for the <c>P*</c> factory methods' <c>name</c> and <see cref="PSelect"/>'s option-list
    /// parameters.
    /// </summary>
    /// <remarks>
    /// Only safe for an actual <c>u8</c> literal, never for a runtime-computed
    /// <see cref="ReadOnlySpan{T}"/>: a <see cref="GuiDMProperty"/> stores this pointer and
    /// keeps reading it on every later frame, and a `u8` literal is the one kind of UTF-8 byte
    /// span whose storage is guaranteed to outlive the call (it's compiled into the assembly,
    /// never moved or collected) — see the "Property list" section of <c>Guide/GUIDE.md</c> for
    /// why a converted <see cref="string"/> would dangle instead.
    /// </remarks>
    public static sbyte* Literal(ReadOnlySpan<byte> utf8)
    {
        fixed (byte* pointer = utf8)
        {
            return (sbyte*)pointer;
        }
    }

    #region Factory methods (C: the PBOOL/PINT/.../PSECTION macros)

    /// <summary>Creates a bool property.</summary>
    public static GuiDMProperty PBool(sbyte* name, GuiDMPropertyFlags flags, bool value)
    {
        return new GuiDMProperty { Name = name, Type = GuiDMPropertyType.Bool, Flags = flags, Value = new GuiDMPropertyValue { Bool = value } };
    }

    /// <summary>Creates an int property with no range (the spinner buttons step by 1).</summary>
    public static GuiDMProperty PInt(sbyte* name, GuiDMPropertyFlags flags, int value)
    {
        return PIntRange(name, flags, value, 1, 0, 0);
    }

    /// <summary>Creates an int property clamped to <paramref name="min"/>-<paramref name="max"/>, stepping by <paramref name="step"/>.</summary>
    public static GuiDMProperty PIntRange(sbyte* name, GuiDMPropertyFlags flags, int value, int step, int min, int max)
    {
        return new GuiDMProperty { Name = name, Type = GuiDMPropertyType.Int, Flags = flags, Value = new GuiDMPropertyValue { Int = new GuiDMPropertyIntValue { Val = value, Min = min, Max = max, Step = step } } };
    }

    /// <summary>Creates a float property with no range, 3 decimal digits, stepping by 1.</summary>
    public static GuiDMProperty PFloat(sbyte* name, GuiDMPropertyFlags flags, float value)
    {
        return PFloatRange(name, flags, value, 1.0f, 3, 0.0f, 0.0f);
    }

    /// <summary>Creates a float property clamped to <paramref name="min"/>-<paramref name="max"/>, stepping by <paramref name="step"/>, showing <paramref name="precision"/> decimal digits.</summary>
    public static GuiDMProperty PFloatRange(sbyte* name, GuiDMPropertyFlags flags, float value, float step, int precision, float min, float max)
    {
        return new GuiDMProperty { Name = name, Type = GuiDMPropertyType.Float, Flags = flags, Value = new GuiDMPropertyValue { Float = new GuiDMPropertyFloatValue { Val = value, Min = min, Max = max, Step = step, Precision = precision } } };
    }

    /// <summary>Creates a text property editing <paramref name="value"/> in place, up to <paramref name="size"/> bytes.</summary>
    public static GuiDMProperty PText(sbyte* name, GuiDMPropertyFlags flags, sbyte* value, int size)
    {
        return new GuiDMProperty { Name = name, Type = GuiDMPropertyType.Text, Flags = flags, Value = new GuiDMPropertyValue { Text = new GuiDMPropertyTextValue { Val = value, Size = size } } };
    }

    /// <summary>Creates a combo box property over the semicolon separated <paramref name="value"/> list.</summary>
    public static GuiDMProperty PSelect(sbyte* name, GuiDMPropertyFlags flags, sbyte* value, int active)
    {
        return new GuiDMProperty { Name = name, Type = GuiDMPropertyType.Select, Flags = flags, Value = new GuiDMPropertyValue { Select = new GuiDMPropertySelectValue { Val = value, Active = active } } };
    }

    /// <summary>Creates a 2D vector property.</summary>
    public static GuiDMProperty PVec2(sbyte* name, GuiDMPropertyFlags flags, float x, float y)
    {
        return new GuiDMProperty { Name = name, Type = GuiDMPropertyType.Vector2, Flags = flags, Value = new GuiDMPropertyValue { Vector2 = new Vector2(x, y) } };
    }

    /// <summary>Creates a 3D vector property.</summary>
    public static GuiDMProperty PVec3(sbyte* name, GuiDMPropertyFlags flags, float x, float y, float z)
    {
        return new GuiDMProperty { Name = name, Type = GuiDMPropertyType.Vector3, Flags = flags, Value = new GuiDMPropertyValue { Vector3 = new Vector3(x, y, z) } };
    }

    /// <summary>Creates a 4D vector property.</summary>
    public static GuiDMProperty PVec4(sbyte* name, GuiDMPropertyFlags flags, float x, float y, float z, float w)
    {
        return new GuiDMProperty { Name = name, Type = GuiDMPropertyType.Vector4, Flags = flags, Value = new GuiDMPropertyValue { Vector4 = new Vector4(x, y, z, w) } };
    }

    /// <summary>Creates a rectangle property.</summary>
    public static GuiDMProperty PRect(sbyte* name, GuiDMPropertyFlags flags, float x, float y, float w, float h)
    {
        return new GuiDMProperty { Name = name, Type = GuiDMPropertyType.Rect, Flags = flags, Value = new GuiDMPropertyValue { Rect = new Rectangle(x, y, w, h) } };
    }

    /// <summary>Creates an RGBA color property.</summary>
    public static GuiDMProperty PColor(sbyte* name, GuiDMPropertyFlags flags, byte r, byte g, byte b, byte a)
    {
        return new GuiDMProperty { Name = name, Type = GuiDMPropertyType.Color, Flags = flags, Value = new GuiDMPropertyValue { Color = new Color(r, g, b, a) } };
    }

    /// <summary>A collapsible section grouping the next <paramref name="childCount"/> properties.</summary>
    public static GuiDMProperty PSection(sbyte* name, GuiDMPropertyFlags flags, int childCount)
    {
        return new GuiDMProperty { Name = name, Type = GuiDMPropertyType.Section, Flags = flags, Value = new GuiDMPropertyValue { Section = childCount } };
    }

    #endregion

    private static bool HasFlag(ref GuiDMProperty property, GuiDMPropertyFlags flag) => (property.Flags & flag) != 0;

    private static void ToggleFlag(ref GuiDMProperty property, GuiDMPropertyFlags flag) => property.Flags ^= flag;

    /// <summary>
    /// A more advanced <c>GuiValueBox</c> supporting float/int values with a specified
    /// <paramref name="precision"/>, cursor movement, cut/copy/paste and other keyboard
    /// shortcuts. <paramref name="precision"/> should be 1-7 for float values and 0 for int
    /// values. The bounds should be big enough, or the text will overflow.
    /// </summary>
    /// <remarks>
    /// Two of the pinned header's <c>memmove()</c> calls index one byte before the cursor
    /// (<c>&amp;textValue[cursor-1]</c>) when inserting a character at <c>cursor == 0</c>: an
    /// out-of-bounds read in C, harmless there only because the byte is immediately overwritten
    /// by the typed key and never observed. <see cref="Span{T}"/> has no such tolerance — it
    /// throws. This port shifts from <c>cursor</c> instead, which produces the identical result
    /// for every reachable case (traced by hand against the original: the byte the C version
    /// reads from <c>cursor-1</c> is always overwritten by the key press one line later) and
    /// additionally works at <c>cursor == 0</c>. The int-precision branch also writes its
    /// terminator at <c>textValue[len+1]</c> after already incrementing <c>len</c> — one byte
    /// past where it needs to be, harmless everywhere the buffer's own zero-initialization
    /// already supplies a terminator there, except at the buffer's maximum length, where it is a
    /// genuine one-byte stack overflow. This port writes the terminator at the correct index.
    /// </remarks>
    public static double GuiDMValueBox(Rectangle bounds, double value, double minValue, double maxValue, int precision, bool editMode)
    {
        GuiState state = GuiGetState();

        if (maxValue != minValue)
        {
            if (value < minValue)
            {
                value = minValue;
            }

            if (value > maxValue)
            {
                value = maxValue;
            }
        }

        Span<byte> textValue = stackalloc byte[ValueBoxMaxChars + 1];
        int len = Utf8Format.FormatFloatPrecision(textValue, value, precision);

        bool valueHasChanged = false;

        if ((state != GuiState.Disabled) && !GuiIsLocked())
        {
            if (editMode)
            {
                if (valueBoxCursor > len)
                {
                    valueBoxCursor = len;
                }

                if (valueBoxCursor < 0)
                {
                    valueBoxCursor = 0;
                }

                state = GuiState.Pressed;
                valueBoxFramesCounter++;

                if (RaylibBackend.IsKeyPressed((int)KeyboardKey.Right) || (RaylibBackend.IsKeyDown((int)KeyboardKey.Right) && (valueBoxFramesCounter % ValueBoxCursorTimer == 0)))
                {
                    valueBoxCursor++;
                    valueBoxFramesCounter = 0;
                }
                else if (RaylibBackend.IsKeyPressed((int)KeyboardKey.Left) || (RaylibBackend.IsKeyDown((int)KeyboardKey.Left) && (valueBoxFramesCounter % ValueBoxCursorTimer == 0)))
                {
                    valueBoxCursor--;
                    valueBoxFramesCounter = 0;
                }
                else if (RaylibBackend.IsKeyPressed((int)KeyboardKey.Backspace) || (RaylibBackend.IsKeyDown((int)KeyboardKey.Backspace) && (valueBoxFramesCounter % ValueBoxCursorTimer) == 0))
                {
                    if (valueBoxCursor > 0)
                    {
                        if (textValue[valueBoxCursor - 1] != (byte)'.')
                        {
                            if (valueBoxCursor < len)
                            {
                                textValue.Slice(valueBoxCursor, len - valueBoxCursor).CopyTo(textValue.Slice(valueBoxCursor - 1));
                            }

                            textValue[len - 1] = 0;
                            valueHasChanged = true;
                        }

                        valueBoxCursor--;
                    }

                    valueBoxFramesCounter = 0;
                }
                else if (RaylibBackend.IsKeyPressed((int)KeyboardKey.Delete) || (RaylibBackend.IsKeyDown((int)KeyboardKey.Delete) && (valueBoxFramesCounter % ValueBoxCursorTimer) == 0))
                {
                    if ((len > 0) && (valueBoxCursor < len) && (textValue[valueBoxCursor] != (byte)'.'))
                    {
                        textValue.Slice(valueBoxCursor + 1, len - valueBoxCursor).CopyTo(textValue.Slice(valueBoxCursor));
                        textValue[len] = 0;
                        len -= 1;
                        valueHasChanged = true;
                    }
                }
                else if (RaylibBackend.IsKeyPressed((int)KeyboardKey.Home))
                {
                    valueBoxCursor = 0;
                }
                else if (RaylibBackend.IsKeyPressed((int)KeyboardKey.End))
                {
                    valueBoxCursor = len;
                }
                else if (RaylibBackend.IsKeyDown((int)KeyboardKey.LeftControl) && RaylibBackend.IsKeyPressed((int)KeyboardKey.C))
                {
                    fixed (byte* clip = textValue)
                    {
                        RaylibBackend.SetClipboardText((sbyte*)clip);
                    }
                }
                else if (RaylibBackend.IsKeyDown((int)KeyboardKey.LeftControl) && RaylibBackend.IsKeyPressed((int)KeyboardKey.X))
                {
                    fixed (byte* clip = textValue)
                    {
                        RaylibBackend.SetClipboardText((sbyte*)clip);
                    }

                    textValue[0] = 0;
                    valueBoxCursor = 0;
                    len = 0;
                    value = 0.0;
                }
                else if (RaylibBackend.IsKeyDown((int)KeyboardKey.LeftControl) && RaylibBackend.IsKeyPressed((int)KeyboardKey.V))
                {
                    sbyte* clip = RaylibBackend.GetClipboardText();
                    int clipLen = GuiPropertyListText.Utf8Length(clip);
                    clipLen = clipLen > ValueBoxMaxChars ? ValueBoxMaxChars : clipLen;
                    new ReadOnlySpan<byte>(clip, clipLen).CopyTo(textValue);
                    len = clipLen;
                    textValue[len] = 0;
                    valueHasChanged = true;
                }
                else
                {
                    int key = RaylibBackend.GetKeyPressed();
                    bool digit = (key >= 48) && (key <= 57);

                    if (((len < ValueBoxMaxChars) && digit) || (key == 46) || (key == 45))
                    {
                        if ((precision != 0) && (valueBoxCursor < len))
                        {
                            textValue.Slice(valueBoxCursor, len - valueBoxCursor).CopyTo(textValue.Slice(valueBoxCursor + 1));
                            textValue[valueBoxCursor] = (byte)key;
                            textValue[len + 1] = 0;
                            valueBoxCursor++;
                            valueHasChanged = true;
                        }
                        else if (precision == 0)
                        {
                            if (valueBoxCursor < len)
                            {
                                textValue.Slice(valueBoxCursor, len - valueBoxCursor).CopyTo(textValue.Slice(valueBoxCursor + 1));
                            }

                            len += 1;
                            textValue[valueBoxCursor] = (byte)key;
                            textValue[len] = 0;
                            valueBoxCursor++;
                            valueHasChanged = true;
                        }
                    }
                }

                if (valueBoxCursor > len)
                {
                    valueBoxCursor = len;
                }

                if (valueBoxCursor < 0)
                {
                    valueBoxCursor = 0;
                }
            }
            else
            {
                if (RaylibBackend.CheckCollisionPointRec(GuiInput.PointerPosition, bounds))
                {
                    state = GuiState.Focused;

                    if (GuiInput.ButtonPressed)
                    {
                        valueBoxFramesCounter = 0;
                    }
                }
            }
        }

        int borderWidth = GuiGetStyle(GuiControl.ValueBox, GuiControlProperty.BorderWidth);
        RaylibBackend.DrawRectangleLinesEx(bounds, borderWidth, RaylibBackend.Fade(RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.BorderColorNormal + ((int)state * 3))), guiAlpha));

        Rectangle textBounds = new Rectangle(bounds.X + borderWidth + ValueBoxTextPadding, bounds.Y + borderWidth, bounds.Width - (2 * (borderWidth + ValueBoxTextPadding)), bounds.Height - (2 * borderWidth));

        int textWidth;
        fixed (byte* textPointer = textValue)
        {
            textWidth = GuiGetTextWidth((sbyte*)textPointer);
        }

        if (textWidth > textBounds.Width)
        {
            textBounds.Width = textWidth;
        }

        if (state == GuiState.Pressed)
        {
            RaylibBackend.DrawRectangle((int)(bounds.X + borderWidth), (int)(bounds.Y + borderWidth), (int)(bounds.Width - (2 * borderWidth)), (int)(bounds.Height - (2 * borderWidth)), RaylibBackend.Fade(RaylibBackend.GetColor(GuiGetStyle(GuiControl.ValueBox, GuiControlProperty.BaseColorPressed)), guiAlpha));

            if (editMode && (((valueBoxFramesCounter / 20) % 2) == 0))
            {
                int textWidthCursor = -2;

                if (valueBoxCursor > 0)
                {
                    byte saved = textValue[valueBoxCursor];
                    textValue[valueBoxCursor] = 0;

                    fixed (byte* textPointer = textValue)
                    {
                        textWidthCursor = GuiGetTextWidth((sbyte*)textPointer);
                    }

                    textValue[valueBoxCursor] = saved;
                }

                RaylibBackend.DrawRectangle((int)(bounds.X + textWidthCursor + ((bounds.Width - textWidth - ValueBoxTextPadding) / 2.0f) + 2), (int)(bounds.Y + (2 * borderWidth)), 1, (int)(bounds.Height - (4 * borderWidth)), RaylibBackend.Fade(RaylibBackend.GetColor(GuiGetStyle(GuiControl.ValueBox, GuiControlProperty.BorderColorPressed)), guiAlpha));
            }
        }
        else if (state == GuiState.Disabled)
        {
            RaylibBackend.DrawRectangle((int)(bounds.X + borderWidth), (int)(bounds.Y + borderWidth), (int)(bounds.Width - (2 * borderWidth)), (int)(bounds.Height - (2 * borderWidth)), RaylibBackend.Fade(RaylibBackend.GetColor(GuiGetStyle(GuiControl.ValueBox, GuiControlProperty.BaseColorDisabled)), guiAlpha));
        }

        fixed (byte* textPointer = textValue)
        {
            GuiDrawText((sbyte*)textPointer, textBounds, (int)GuiTextAlignment.Center, RaylibBackend.Fade(RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ValueBox, (int)GuiControlProperty.TextColorNormal + ((int)state * 3))), guiAlpha));
        }

        if (valueHasChanged)
        {
            fixed (byte* textPointer = textValue)
            {
                value = GuiPropertyListText.ParseDoubleOrZero((sbyte*)textPointer);
            }
        }

        if (maxValue != minValue)
        {
            if (value < minValue)
            {
                value = minValue;
            }

            if (value > maxValue)
            {
                value = maxValue;
            }
        }

        return value;
    }

    /// <summary>
    /// A more advanced <c>GuiSpinner</c> using <see cref="GuiDMValueBox"/> for displaying float
    /// values.
    /// </summary>
    public static double GuiDMSpinner(Rectangle bounds, double value, double minValue, double maxValue, double step, int precision, bool editMode)
    {
        int spinnerButtonWidth = GuiGetStyle(GuiControl.ValueBox, GuiValueBoxProperty.Width);
        int spinnerButtonSpacing = GuiGetStyle(GuiControl.ValueBox, GuiValueBoxProperty.Spacing);

        Rectangle spinner = new Rectangle(bounds.X + spinnerButtonWidth + spinnerButtonSpacing, bounds.Y, bounds.Width - (2 * (spinnerButtonWidth + spinnerButtonSpacing)), bounds.Height);
        Rectangle leftButtonBound = new Rectangle(bounds.X, bounds.Y, spinnerButtonWidth, bounds.Height);
        Rectangle rightButtonBound = new Rectangle(bounds.X + bounds.Width - spinnerButtonWidth, bounds.Y, spinnerButtonWidth, bounds.Height);

        int tempBorderWidth = GuiGetStyle(GuiControl.Button, GuiControlProperty.BorderWidth);
        int tempTextAlign = GuiGetStyle(GuiControl.Button, GuiControlProperty.TextAlignment);
        GuiSetStyle(GuiControl.Button, GuiControlProperty.BorderWidth, GuiGetStyle(GuiControl.ValueBox, GuiControlProperty.BorderWidth));
        GuiSetStyle(GuiControl.Button, GuiControlProperty.TextAlignment, (int)GuiTextAlignment.Center);

        fixed (byte* left = "<"u8)
        fixed (byte* right = ">"u8)
        {
            if (GuiButton(leftButtonBound, (sbyte*)left) != 0)
            {
                value -= step;
            }

            if (GuiButton(rightButtonBound, (sbyte*)right) != 0)
            {
                value += step;
            }
        }

        GuiSetStyle(GuiControl.Button, GuiControlProperty.TextAlignment, tempTextAlign);
        GuiSetStyle(GuiControl.Button, GuiControlProperty.BorderWidth, tempBorderWidth);

        return GuiDMValueBox(spinner, value, minValue, maxValue, precision, editMode);
    }

    /// <summary>Works like <c>GuiListViewEx</c>, but with an array of properties instead of text.</summary>
    public static void GuiDMPropertyList(Rectangle bounds, GuiDMProperty* props, int count, int* focus, int* scrollIndex)
    {
        GuiState state = GuiGetState();
        int propFocused = focus == null ? -1 : *focus;
        int scroll = *scrollIndex > 0 ? 0 : *scrollIndex;

        int listItemsHeight = GuiGetStyle(GuiControl.ListView, GuiListViewProperty.ListItemsHeight);
        int borderWidth = GuiGetStyle(GuiControl.ListView, GuiControlProperty.BorderWidth);

        Rectangle absoluteBounds = default;

        for (int p = 0; p < count; p++)
        {
            int height = listItemsHeight;

            if (props[p].Type < (GuiDMPropertyType)PropertySlots.Length)
            {
                if (!HasFlag(ref props[p], GuiDMPropertyFlags.Collapsed))
                {
                    height = PropertySlots[(int)props[p].Type] * listItemsHeight;
                }

                if ((props[p].Type == GuiDMPropertyType.Section) && HasFlag(ref props[p], GuiDMPropertyFlags.Collapsed))
                {
                    p += props[p].Value.Section;
                }
            }

            absoluteBounds.Height += height + 1;
        }

        bool useScrollBar = absoluteBounds.Height > bounds.Height - (2 * borderWidth);

        if (!useScrollBar && (scroll != 0))
        {
            scroll = 0;
        }

        Rectangle scrollBarBounds = new Rectangle(bounds.X + borderWidth, bounds.Y + borderWidth, GuiGetStyle(GuiControl.ListView, GuiListViewProperty.ScrollbarWidth), bounds.Height - (2 * borderWidth));

        absoluteBounds.X = bounds.X + GuiGetStyle(GuiControl.ListView, GuiListViewProperty.ListItemsSpacing) + borderWidth;
        absoluteBounds.Y = bounds.Y + GuiGetStyle(GuiControl.ListView, GuiListViewProperty.ListItemsSpacing) + borderWidth + scroll;
        absoluteBounds.Width = bounds.Width - (2 * (GuiGetStyle(GuiControl.ListView, GuiListViewProperty.ListItemsSpacing) + borderWidth));

        if (useScrollBar)
        {
            if (GuiGetStyle(GuiControl.ListView, GuiListViewProperty.ScrollbarSide) == SCROLLBAR_LEFT_SIDE)
            {
                absoluteBounds.X += GuiGetStyle(GuiControl.ListView, GuiListViewProperty.ScrollbarWidth);
            }
            else
            {
                scrollBarBounds.X = bounds.X + bounds.Width - borderWidth - GuiGetStyle(GuiControl.ListView, GuiListViewProperty.ScrollbarWidth);
            }

            absoluteBounds.Width -= GuiGetStyle(GuiControl.ListView, GuiListViewProperty.ScrollbarWidth);
        }

        int maxScroll = (int)(absoluteBounds.Height + (2 * (GuiGetStyle(GuiControl.ListView, GuiListViewProperty.ListItemsSpacing) + borderWidth)) - bounds.Height);

        Vector2 mousePos = GuiInput.PointerPosition;

        if ((state != GuiState.Disabled) && !GuiIsLocked())
        {
            if (!RaylibBackend.CheckCollisionPointRec(mousePos, bounds))
            {
                propFocused = -1;
            }

            if (useScrollBar)
            {
                int wheelMove = (int)RaylibBackend.GetMouseWheelMove();
                scroll += wheelMove * count;

                if (-scroll > maxScroll)
                {
                    scroll = -maxScroll;
                }
            }
        }

        RaylibBackend.DrawRectangleRec(bounds, RaylibBackend.Fade(RaylibBackend.GetColor(GuiGetStyle(GuiControl.Default, GuiDefaultProperty.BackgroundColor)), guiAlpha));
        RaylibBackend.DrawRectangleLinesEx(bounds, GuiGetStyle(GuiControl.Default, GuiControlProperty.BorderWidth), RaylibBackend.Fade(RaylibBackend.GetColor(GuiGetStyle((int)GuiControl.ListView, (int)GuiControlProperty.BorderColorNormal + ((int)state * 3))), guiAlpha));

        RaylibBackend.BeginScissorMode((int)absoluteBounds.X, (int)(bounds.Y + borderWidth), (int)absoluteBounds.Width, (int)(bounds.Height - (2 * borderWidth)));

        int currentHeight = 0;

        for (int p = 0; p < count; p++)
        {
            int height = listItemsHeight;

            if ((props[p].Type < (GuiDMPropertyType)PropertySlots.Length) && !HasFlag(ref props[p], GuiDMPropertyFlags.Collapsed))
            {
                height = PropertySlots[(int)props[p].Type] * listItemsHeight;
            }

            if ((absoluteBounds.Y + currentHeight + height >= bounds.Y) && (absoluteBounds.Y + currentHeight <= bounds.Y + bounds.Height))
            {
                Rectangle propBounds = new Rectangle(absoluteBounds.X, absoluteBounds.Y + currentHeight, absoluteBounds.Width, height);
                Color textColor = RaylibBackend.Fade(RaylibBackend.GetColor(GuiGetStyle(GuiControl.ListView, GuiControlProperty.TextColorNormal)), guiAlpha);
                GuiState propState = GuiState.Normal;

                if (HasFlag(ref props[p], GuiDMPropertyFlags.Disabled))
                {
                    propState = GuiState.Disabled;
                    propBounds.Height += 1;
                    RaylibBackend.DrawRectangleRec(propBounds, RaylibBackend.Fade(RaylibBackend.GetColor(GuiGetStyle(GuiControl.ListView, GuiControlProperty.BaseColorDisabled)), guiAlpha));
                    propBounds.Height -= 1;
                    textColor = RaylibBackend.Fade(RaylibBackend.GetColor(GuiGetStyle(GuiControl.ListView, GuiControlProperty.TextColorDisabled)), guiAlpha);
                }
                else
                {
                    if (RaylibBackend.CheckCollisionPointRec(mousePos, propBounds) && !GuiIsLocked())
                    {
                        if (GuiInput.ButtonPressed)
                        {
                            propState = GuiState.Pressed;
                            textColor = RaylibBackend.Fade(RaylibBackend.GetColor(GuiGetStyle(GuiControl.ListView, GuiControlProperty.TextColorPressed)), guiAlpha);
                        }
                        else
                        {
                            propState = GuiState.Focused;
                            propFocused = p;
                            textColor = RaylibBackend.Fade(RaylibBackend.GetColor(GuiGetStyle(GuiControl.ListView, GuiControlProperty.TextColorFocused)), guiAlpha);
                        }
                    }
                    else
                    {
                        propState = GuiState.Normal;
                    }
                }

                if (propState == GuiState.Disabled)
                {
                    GuiSetState((int)propState);
                }

                DrawProperty(ref props[p], propBounds, propState, textColor, height, mousePos);

                GuiSetState((int)state);
            }

            currentHeight += height + 1;

            if ((props[p].Type == GuiDMPropertyType.Section) && HasFlag(ref props[p], GuiDMPropertyFlags.Collapsed))
            {
                p += props[p].Value.Section;
            }
        }

        RaylibBackend.EndScissorMode();

        if (useScrollBar)
        {
            scroll = -GuiScrollBar(scrollBarBounds, -scroll, 0, maxScroll);
            *scrollIndex = scroll;
        }

        if (focus != null)
        {
            *focus = propFocused;
        }
    }

    /// <summary>Works like <c>GuiListViewEx</c>, but with an array of properties instead of text.</summary>
    public static void GuiDMPropertyList(Rectangle bounds, Span<GuiDMProperty> props, ref int focus, ref int scrollIndex)
    {
        fixed (GuiDMProperty* propsPointer = props)
        fixed (int* focusPointer = &focus)
        fixed (int* scrollIndexPointer = &scrollIndex)
        {
            GuiDMPropertyList(bounds, propsPointer, props.Length, focusPointer, scrollIndexPointer);
        }
    }

    private static void DrawProperty(ref GuiDMProperty property, Rectangle propBounds, GuiState propState, Color textColor, int height, Vector2 mousePos)
    {
        int listItemsHeight = GuiGetStyle(GuiControl.ListView, GuiListViewProperty.ListItemsHeight);
        Rectangle nameBounds = new Rectangle(propBounds.X + PropertyPadding, propBounds.Y, (propBounds.Width / 2) - PropertyPadding, listItemsHeight);
        Rectangle valueBounds = new Rectangle(propBounds.X + (propBounds.Width / 2), propBounds.Y + 1, propBounds.Width / 2, listItemsHeight - 2);

        switch (property.Type)
        {
            case GuiDMPropertyType.Bool:
                GuiDrawText(property.Name, nameBounds, (int)GuiTextAlignment.Left, textColor);

                if (propState == GuiState.Pressed)
                {
                    property.Value.Bool = !property.Value.Bool;
                }

                bool wasLocked = GuiIsLocked();
                GuiLock();

                fixed (byte* yes = "Yes"u8)
                fixed (byte* no = "No"u8)
                {
                    bool boolValue = property.Value.Bool;
                    GuiCheckBox(new Rectangle(propBounds.X + (propBounds.Width / 2), propBounds.Y + (height / 4), height / 2, height / 2), boolValue ? (sbyte*)yes : (sbyte*)no, &boolValue);
                    property.Value.Bool = boolValue;
                }

                if (!wasLocked)
                {
                    GuiUnlock();
                }

                break;

            case GuiDMPropertyType.Int:
                GuiDrawText(property.Name, nameBounds, (int)GuiTextAlignment.Left, textColor);
                property.Value.Int.Val = (int)GuiDMSpinner(new Rectangle(propBounds.X + (propBounds.Width / 2), propBounds.Y + 1, propBounds.Width / 2, listItemsHeight - 2), property.Value.Int.Val, property.Value.Int.Min, property.Value.Int.Max, property.Value.Int.Step, 0, propState == GuiState.Focused);
                break;

            case GuiDMPropertyType.Float:
                GuiDrawText(property.Name, nameBounds, (int)GuiTextAlignment.Left, textColor);
                property.Value.Float.Val = (float)GuiDMSpinner(new Rectangle(propBounds.X + (propBounds.Width / 2), propBounds.Y + 1, propBounds.Width / 2, listItemsHeight - 2), property.Value.Float.Val, property.Value.Float.Min, property.Value.Float.Max, property.Value.Float.Step, property.Value.Float.Precision, propState == GuiState.Focused);
                break;

            case GuiDMPropertyType.Text:
                DrawTextProperty(ref property, propBounds, propState, textColor, mousePos);
                break;

            case GuiDMPropertyType.Select:
                GuiDrawText(property.Name, nameBounds, (int)GuiTextAlignment.Left, textColor);
                int selectActive = property.Value.Select.Active;
                GuiComboBox(new Rectangle(propBounds.X + (propBounds.Width / 2), propBounds.Y + 1, propBounds.Width / 2, listItemsHeight - 2), property.Value.Select.Val, &selectActive);
                property.Value.Select.Active = selectActive;
                break;

            case GuiDMPropertyType.Vector2:
            case GuiDMPropertyType.Vector3:
            case GuiDMPropertyType.Vector4:
                DrawVectorProperty(ref property, propBounds, propState, textColor, mousePos);
                break;

            case GuiDMPropertyType.Rect:
                DrawRectProperty(ref property, propBounds, propState, textColor, mousePos);
                break;

            case GuiDMPropertyType.Color:
                DrawColorProperty(ref property, propBounds, propState, textColor, mousePos);
                break;

            case GuiDMPropertyType.Section:
                DrawSectionProperty(ref property, propBounds, propState, textColor, mousePos);
                break;

            default:
                GuiDrawText(property.Name, nameBounds, (int)GuiTextAlignment.Left, textColor);

                Span<byte> typeLabel = stackalloc byte[24];
                "TYPE "u8.CopyTo(typeLabel);
                Utf8Format.FormatInt(typeLabel.Slice(5), (int)property.Type);

                fixed (byte* typeLabelPointer = typeLabel)
                {
                    GuiDrawText((sbyte*)typeLabelPointer, valueBounds, (int)GuiTextAlignment.Left, textColor);
                }

                break;
        }
    }

    private static void DrawTextProperty(ref GuiDMProperty property, Rectangle propBounds, GuiState propState, Color textColor, Vector2 mousePos)
    {
        int listItemsHeight = GuiGetStyle(GuiControl.ListView, GuiListViewProperty.ListItemsHeight);
        Rectangle titleBounds = new Rectangle(propBounds.X, propBounds.Y, propBounds.Width, listItemsHeight);

        if ((propState == GuiState.Pressed) && RaylibBackend.CheckCollisionPointRec(mousePos, titleBounds))
        {
            ToggleFlag(ref property, GuiDMPropertyFlags.Collapsed);
        }

        bool collapsed = HasFlag(ref property, GuiDMPropertyFlags.Collapsed);
        GuiPropertyListText.DrawCollapseIcon(titleBounds, collapsed, textColor);
        GuiDrawText(property.Name, new Rectangle(propBounds.X + PropertyIconSize + PropertyPadding, propBounds.Y, propBounds.Width - PropertyIconSize - PropertyPadding, listItemsHeight), (int)GuiTextAlignment.Left, textColor);

        Span<byte> lengthLabel = stackalloc byte[Utf8Format.MaxIntPairLength];
        Utf8Format.FormatIntPair(lengthLabel, GuiPropertyListText.Utf8Length(property.Value.Text.Val), property.Value.Text.Size);

        fixed (byte* lengthLabelPointer = lengthLabel)
        {
            GuiDrawText((sbyte*)lengthLabelPointer, new Rectangle(propBounds.X + (propBounds.Width / 2), propBounds.Y + 1, propBounds.Width / 2, listItemsHeight - 2), (int)GuiTextAlignment.Left, textColor);
        }

        if (!collapsed)
        {
            GuiTextBox(new Rectangle(propBounds.X, propBounds.Y + listItemsHeight + 1, propBounds.Width, listItemsHeight - 2), property.Value.Text.Val, property.Value.Text.Size, propState == GuiState.Focused);
        }
    }

    private static void DrawVectorProperty(ref GuiDMProperty property, Rectangle propBounds, GuiState propState, Color textColor, Vector2 mousePos)
    {
        int listItemsHeight = GuiGetStyle(GuiControl.ListView, GuiListViewProperty.ListItemsHeight);
        Rectangle titleBounds = new Rectangle(propBounds.X, propBounds.Y, propBounds.Width, listItemsHeight);

        if ((propState == GuiState.Pressed) && RaylibBackend.CheckCollisionPointRec(mousePos, titleBounds))
        {
            ToggleFlag(ref property, GuiDMPropertyFlags.Collapsed);
        }

        bool collapsed = HasFlag(ref property, GuiDMPropertyFlags.Collapsed);
        GuiPropertyListText.DrawCollapseIcon(titleBounds, collapsed, textColor);
        GuiDrawText(property.Name, new Rectangle(propBounds.X + PropertyIconSize + PropertyPadding, propBounds.Y, propBounds.Width - PropertyIconSize - PropertyPadding, listItemsHeight), (int)GuiTextAlignment.Left, textColor);

        int componentCount = property.Type == GuiDMPropertyType.Vector2 ? 2 : property.Type == GuiDMPropertyType.Vector3 ? 3 : 4;
        Span<float> components = stackalloc float[4];
        components[0] = property.Value.Vector2.X;
        components[1] = property.Value.Vector2.Y;

        if (componentCount >= 3)
        {
            components[2] = property.Value.Vector3.Z;
        }

        if (componentCount >= 4)
        {
            components[3] = property.Value.Vector4.W;
        }

        GuiPropertyListText.DrawBracketedFloats(new Rectangle(propBounds.X + (propBounds.Width / 2), propBounds.Y + 1, propBounds.Width / 2, listItemsHeight - 2), components.Slice(0, componentCount), textColor);

        if (!collapsed)
        {
            Rectangle slotBounds = new Rectangle(propBounds.X, propBounds.Y + listItemsHeight + 1, propBounds.Width, listItemsHeight - 2);

            for (int c = 0; c < componentCount; c++)
            {
                Rectangle lblBounds = new Rectangle(propBounds.X + PropertyPadding, slotBounds.Y, GuiGetTextWidth("A"), slotBounds.Height);
                Rectangle valBounds = new Rectangle(lblBounds.X + lblBounds.Width + PropertyPadding, slotBounds.Y, propBounds.Width - lblBounds.Width - (2 * PropertyPadding), slotBounds.Height);

                // Each label is its own literal (not a slice of a combined "XYZW"u8): slicing a
                // multi-character literal loses the guaranteed null terminator for every
                // character but the last, since that terminator sits after the whole literal,
                // not after each byte within it.
                fixed (byte* labelPointer = c == 0 ? "X"u8 : c == 1 ? "Y"u8 : c == 2 ? "Z"u8 : "W"u8)
                {
                    GuiDrawText((sbyte*)labelPointer, lblBounds, (int)GuiTextAlignment.Left, textColor);
                }

                bool editingSlot = (propState == GuiState.Focused) && RaylibBackend.CheckCollisionPointRec(mousePos, slotBounds);
                components[c] = (float)GuiDMSpinner(valBounds, components[c], 0.0, 0.0, 1.0, PropertyDecimalDigits, editingSlot);

                slotBounds.Y += listItemsHeight;
            }
        }

        property.Value.Vector2.X = components[0];
        property.Value.Vector2.Y = components[1];

        if (componentCount >= 3)
        {
            property.Value.Vector3.Z = components[2];
        }

        if (componentCount >= 4)
        {
            property.Value.Vector4.W = components[3];
        }
    }

    private static void DrawRectProperty(ref GuiDMProperty property, Rectangle propBounds, GuiState propState, Color textColor, Vector2 mousePos)
    {
        int listItemsHeight = GuiGetStyle(GuiControl.ListView, GuiListViewProperty.ListItemsHeight);
        Rectangle titleBounds = new Rectangle(propBounds.X, propBounds.Y, propBounds.Width, listItemsHeight);

        if ((propState == GuiState.Pressed) && RaylibBackend.CheckCollisionPointRec(mousePos, titleBounds))
        {
            ToggleFlag(ref property, GuiDMPropertyFlags.Collapsed);
        }

        bool collapsed = HasFlag(ref property, GuiDMPropertyFlags.Collapsed);
        GuiPropertyListText.DrawCollapseIcon(titleBounds, collapsed, textColor);
        GuiDrawText(property.Name, new Rectangle(propBounds.X + PropertyIconSize + PropertyPadding, propBounds.Y, propBounds.Width - PropertyIconSize - PropertyPadding, listItemsHeight), (int)GuiTextAlignment.Left, textColor);

        Span<float> components = stackalloc float[4] { property.Value.Rect.X, property.Value.Rect.Y, property.Value.Rect.Width, property.Value.Rect.Height };
        GuiPropertyListText.DrawBracketedFloats(new Rectangle(propBounds.X + (propBounds.Width / 2), propBounds.Y + 1, propBounds.Width / 2, listItemsHeight - 2), components, textColor);

        if (!collapsed)
        {
            Rectangle slotBounds = new Rectangle(propBounds.X, propBounds.Y + listItemsHeight + 1, propBounds.Width, listItemsHeight - 2);
            int widestLabel = GuiGetTextWidth("Height");

            for (int c = 0; c < 4; c++)
            {
                Rectangle lblBounds = new Rectangle(propBounds.X + PropertyPadding, slotBounds.Y, widestLabel, slotBounds.Height);
                Rectangle valBounds = new Rectangle(lblBounds.X + lblBounds.Width + PropertyPadding, slotBounds.Y, propBounds.Width - lblBounds.Width - (2 * PropertyPadding), slotBounds.Height);

                fixed (byte* labelPointer = c == 0 ? "X"u8 : c == 1 ? "Y"u8 : c == 2 ? "Width"u8 : "Height"u8)
                {
                    GuiDrawText((sbyte*)labelPointer, lblBounds, (int)GuiTextAlignment.Left, textColor);
                }

                bool editingSlot = (propState == GuiState.Focused) && RaylibBackend.CheckCollisionPointRec(mousePos, slotBounds);
                components[c] = (float)GuiDMSpinner(valBounds, components[c], 0.0, 0.0, 1.0, 0, editingSlot);

                slotBounds.Y += listItemsHeight;
            }
        }

        property.Value.Rect = new Rectangle(components[0], components[1], components[2], components[3]);
    }

    private static void DrawColorProperty(ref GuiDMProperty property, Rectangle propBounds, GuiState propState, Color textColor, Vector2 mousePos)
    {
        int listItemsHeight = GuiGetStyle(GuiControl.ListView, GuiListViewProperty.ListItemsHeight);
        Rectangle titleBounds = new Rectangle(propBounds.X, propBounds.Y, propBounds.Width, listItemsHeight);

        if ((propState == GuiState.Pressed) && RaylibBackend.CheckCollisionPointRec(mousePos, titleBounds))
        {
            ToggleFlag(ref property, GuiDMPropertyFlags.Collapsed);
        }

        bool collapsed = HasFlag(ref property, GuiDMPropertyFlags.Collapsed);
        GuiPropertyListText.DrawCollapseIcon(titleBounds, collapsed, textColor);
        GuiDrawText(property.Name, new Rectangle(propBounds.X + PropertyIconSize + PropertyPadding, propBounds.Y + 1, propBounds.Width - PropertyIconSize - PropertyPadding, listItemsHeight - 2), (int)GuiTextAlignment.Left, textColor);
        RaylibBackend.DrawLineEx(new Vector2(propBounds.X + (propBounds.Width / 2), propBounds.Y + listItemsHeight - 5), new Vector2(propBounds.X + propBounds.Width, propBounds.Y + listItemsHeight - 5), 6.0f, property.Value.Color);

        Span<byte> hex = stackalloc byte[10];
        Utf8Format.FormatHexColor(hex, property.Value.Color.R, property.Value.Color.G, property.Value.Color.B, property.Value.Color.A);

        fixed (byte* hexPointer = hex)
        {
            GuiDrawText((sbyte*)hexPointer, new Rectangle(propBounds.X + (propBounds.Width / 2), propBounds.Y + 1, propBounds.Width / 2, listItemsHeight - 2), (int)GuiTextAlignment.Left, textColor);
        }

        if (!collapsed)
        {
            Rectangle slotBounds = new Rectangle(propBounds.X, propBounds.Y + listItemsHeight + 1, propBounds.Width, listItemsHeight - 2);
            int labelWidth = GuiGetTextWidth("A");
            Rectangle lblBounds = new Rectangle(propBounds.X + PropertyPadding, slotBounds.Y, labelWidth, slotBounds.Height);
            Rectangle valBounds = new Rectangle(lblBounds.X + lblBounds.Width + PropertyPadding, slotBounds.Y, GuiGetTextWidth("000000"), slotBounds.Height);
            Rectangle sbarBounds = new Rectangle(valBounds.X + valBounds.Width + PropertyPadding, slotBounds.Y, slotBounds.Width - (3 * PropertyPadding) - lblBounds.Width - valBounds.Width, slotBounds.Height);

            if (sbarBounds.Width <= listItemsHeight - 2)
            {
                valBounds.Width = propBounds.Width - lblBounds.Width - (2 * PropertyPadding);
            }

            int tmpSliderPadding = GuiGetStyle(GuiControl.ScrollBar, GuiScrollBarProperty.ScrollSliderPadding);
            int tmpPadding = GuiGetStyle(GuiControl.ScrollBar, GuiScrollBarProperty.ScrollPadding);
            int tmpBorder = GuiGetStyle(GuiControl.ScrollBar, GuiControlProperty.BorderWidth);
            int tmpSliderSize = GuiGetStyle(GuiControl.ScrollBar, GuiScrollBarProperty.ScrollSliderSize);
            int tmpArrows = GuiGetStyle(GuiControl.ScrollBar, GuiScrollBarProperty.ArrowsVisible);
            int tmpBorderColorDisabled = GuiGetStyle(GuiControl.Default, GuiControlProperty.BorderColorDisabled);

            GuiSetStyle(GuiControl.ScrollBar, GuiScrollBarProperty.ScrollSliderPadding, 3);
            GuiSetStyle(GuiControl.ScrollBar, GuiScrollBarProperty.ScrollPadding, 10);
            GuiSetStyle(GuiControl.ScrollBar, GuiControlProperty.BorderWidth, 0);
            GuiSetStyle(GuiControl.ScrollBar, GuiScrollBarProperty.ScrollSliderSize, 6);
            GuiSetStyle(GuiControl.ScrollBar, GuiScrollBarProperty.ArrowsVisible, 0);
            GuiSetStyle(GuiControl.Default, GuiControlProperty.BorderColorDisabled, GuiGetStyle(GuiControl.Default, GuiDefaultProperty.BackgroundColor));

            bool useScrollBars = sbarBounds.Width > listItemsHeight - 2;

            byte r = property.Value.Color.R;
            byte g = property.Value.Color.G;
            byte b = property.Value.Color.B;
            byte a = property.Value.Color.A;

            DrawColorChannel(ref r, "R"u8, lblBounds, valBounds, sbarBounds, useScrollBars, propState, mousePos, ref slotBounds, listItemsHeight, textColor);
            DrawColorChannel(ref g, "G"u8, lblBounds, valBounds, sbarBounds, useScrollBars, propState, mousePos, ref slotBounds, listItemsHeight, textColor);
            DrawColorChannel(ref b, "B"u8, lblBounds, valBounds, sbarBounds, useScrollBars, propState, mousePos, ref slotBounds, listItemsHeight, textColor);
            DrawColorChannel(ref a, "A"u8, lblBounds, valBounds, sbarBounds, useScrollBars, propState, mousePos, ref slotBounds, listItemsHeight, textColor);

            property.Value.Color = new Color(r, g, b, a);

            GuiSetStyle(GuiControl.ScrollBar, GuiScrollBarProperty.ScrollSliderPadding, tmpSliderPadding);
            GuiSetStyle(GuiControl.ScrollBar, GuiScrollBarProperty.ScrollPadding, tmpPadding);
            GuiSetStyle(GuiControl.ScrollBar, GuiControlProperty.BorderWidth, tmpBorder);
            GuiSetStyle(GuiControl.ScrollBar, GuiScrollBarProperty.ScrollSliderSize, tmpSliderSize);
            GuiSetStyle(GuiControl.ScrollBar, GuiScrollBarProperty.ArrowsVisible, tmpArrows);
            GuiSetStyle(GuiControl.Default, GuiControlProperty.BorderColorDisabled, tmpBorderColorDisabled);
        }

        // Clipboard copy/paste is intentionally not ported: it needs the OS clipboard, which is
        // both untestable deterministically and, unlike every value edited above, would be the
        // only place in this component reading the real environment instead of raygui state.
    }

    private static void DrawColorChannel(ref byte channel, ReadOnlySpan<byte> label, Rectangle lblBounds, Rectangle valBounds, Rectangle sbarBounds, bool useScrollBars, GuiState propState, Vector2 mousePos, ref Rectangle slotBounds, int listItemsHeight, Color textColor)
    {
        lblBounds.Y = valBounds.Y = sbarBounds.Y = slotBounds.Y;

        fixed (byte* labelPointer = label)
        {
            GuiDrawText((sbyte*)labelPointer, lblBounds, (int)GuiTextAlignment.Left, textColor);
        }

        bool editingSlot = (propState == GuiState.Focused) && RaylibBackend.CheckCollisionPointRec(mousePos, slotBounds);
        channel = (byte)GuiDMValueBox(valBounds, channel, 0.0, 255.0, 0, editingSlot);

        if (useScrollBars)
        {
            channel = (byte)GuiScrollBar(sbarBounds, channel, 0, 255);
        }

        slotBounds.Y += listItemsHeight;
    }

    private static void DrawSectionProperty(ref GuiDMProperty property, Rectangle propBounds, GuiState propState, Color textColor, Vector2 mousePos)
    {
        int listItemsHeight = GuiGetStyle(GuiControl.ListView, GuiListViewProperty.ListItemsHeight);
        Rectangle titleBounds = new Rectangle(propBounds.X, propBounds.Y, propBounds.Width, listItemsHeight);

        if ((propState == GuiState.Pressed) && RaylibBackend.CheckCollisionPointRec(mousePos, titleBounds))
        {
            ToggleFlag(ref property, GuiDMPropertyFlags.Collapsed);
        }

        bool collapsed = HasFlag(ref property, GuiDMPropertyFlags.Collapsed);

        if (!collapsed)
        {
            fixed (byte* expanded = "-"u8)
            {
                GuiDrawText((sbyte*)expanded, titleBounds, (int)GuiTextAlignment.Left, textColor);
            }

            GuiDrawText(property.Name, new Rectangle(propBounds.X + PropertyIconSize + PropertyPadding, propBounds.Y, propBounds.Width - PropertyIconSize - PropertyPadding, listItemsHeight), (int)GuiTextAlignment.Center, textColor);
        }
        else
        {
            fixed (byte* collapsedIcon = "+"u8)
            {
                GuiDrawText((sbyte*)collapsedIcon, titleBounds, (int)GuiTextAlignment.Left, textColor);
            }

            Span<byte> label = stackalloc byte[Utf8Format.MaxTextBufferLength];
            int nameLength = GuiPropertyListText.Utf8Length(property.Name);
            new ReadOnlySpan<byte>(property.Name, nameLength).CopyTo(label);
            label[nameLength] = (byte)' ';
            label[nameLength + 1] = (byte)'[';
            int written = nameLength + 2 + Utf8Format.FormatInt(label.Slice(nameLength + 2), property.Value.Section);
            label[written] = (byte)']';
            label[written + 1] = 0;

            fixed (byte* labelPointer = label)
            {
                GuiDrawText((sbyte*)labelPointer, new Rectangle(propBounds.X + PropertyIconSize + PropertyPadding, propBounds.Y, propBounds.Width - PropertyIconSize - PropertyPadding, listItemsHeight), (int)GuiTextAlignment.Center, textColor);
            }
        }
    }

    /// <summary>Saves <paramref name="props"/> to <paramref name="file"/> in the pinned header's own text format.</summary>
    public static bool GuiDMSaveProperties(string? file, GuiDMProperty* props, int count)
    {
        if ((file == null) || (props == null))
        {
            return false;
        }

        if (count == 0)
        {
            return true;
        }

        using StreamWriter writer = new StreamWriter(file, append: false);
        writer.NewLine = "\n";

        writer.Write("#\n# Property types:\n" +
            "#   b  <name> <flags> <value>                                    // Bool\n" +
            "#   i  <name> <flags> <value> <min> <max> <step>                 // Int\n" +
            "#   f  <name> <flags> <value> <min> <max> <step> <precision>     // Float\n" +
            "#   t  <name> <flags> <value> <edit_length>                      // Text\n" +
            "#   l  <name> <flags> <value> <active>                           // Select\n" +
            "#   g  <name> <flags> <value>                                    // Section (Group)\n" +
            "#   v2 <name> <flags> <x> <y>                                    // Vector 2D\n" +
            "#   v3 <name> <flags> <x> <y> <z>                                // Vector 3D\n" +
            "#   v4 <name> <flags> <x> <y> <z> <w>                            // Vector 4D\n" +
            "#   r  <name> <flags> <x> <y> <width> <height>                   // Rectangle\n" +
            "#   c  <name> <flags> <r> <g> <b> <a>                            // Color\n" +
            "#\n\n");

        for (int p = 0; p < count; p++)
        {
            ref GuiDMProperty property = ref props[p];
            string name = GuiPropertyListText.ToManagedString(property.Name);
            int flags = (int)property.Flags;

            switch (property.Type)
            {
                case GuiDMPropertyType.Bool:
                    writer.Write($"b  {name} {flags} {(property.Value.Bool ? 1 : 0)}\n");
                    break;

                case GuiDMPropertyType.Int:
                    writer.Write($"i  {name} {flags} {property.Value.Int.Val} {property.Value.Int.Min} {property.Value.Int.Max} {property.Value.Int.Step}\n");
                    break;

                case GuiDMPropertyType.Float:
                    writer.Write($"f  {name} {flags} {property.Value.Float.Val:F6} {property.Value.Float.Min:F6} {property.Value.Float.Max:F6} {property.Value.Float.Step:F6} {property.Value.Float.Precision}\n");
                    break;

                case GuiDMPropertyType.Text:
                    writer.Write($"t  {name} {flags} {GuiPropertyListText.ToManagedString(property.Value.Text.Val)} {property.Value.Text.Size}\n");
                    break;

                case GuiDMPropertyType.Select:
                    writer.Write($"l  {name} {flags} {GuiPropertyListText.ToManagedString(property.Value.Select.Val)} {property.Value.Select.Active}\n");
                    break;

                case GuiDMPropertyType.Section:
                    writer.Write($"g  {name} {flags} {property.Value.Section}\n");
                    break;

                case GuiDMPropertyType.Vector2:
                    writer.Write($"v2 {name} {flags} {property.Value.Vector2.X:F6} {property.Value.Vector2.Y:F6}\n");
                    break;

                case GuiDMPropertyType.Vector3:
                    writer.Write($"v3 {name} {flags} {property.Value.Vector3.X:F6} {property.Value.Vector3.Y:F6} {property.Value.Vector3.Z:F6}\n");
                    break;

                case GuiDMPropertyType.Vector4:
                    writer.Write($"v4 {name} {flags} {property.Value.Vector4.X:F6} {property.Value.Vector4.Y:F6} {property.Value.Vector4.Z:F6} {property.Value.Vector4.W:F6}\n");
                    break;

                case GuiDMPropertyType.Rect:
                    writer.Write($"r  {name} {flags} {(int)property.Value.Rect.X} {(int)property.Value.Rect.Y} {(int)property.Value.Rect.Width} {(int)property.Value.Rect.Height}\n");
                    break;

                case GuiDMPropertyType.Color:
                    writer.Write($"c  {name} {flags} {property.Value.Color.R} {property.Value.Color.G} {property.Value.Color.B} {property.Value.Color.A}\n");
                    break;
            }
        }

        return true;
    }

    /// <summary>Saves <paramref name="props"/> to <paramref name="file"/> in the pinned header's own text format.</summary>
    public static bool GuiDMSaveProperties(string? file, ReadOnlySpan<GuiDMProperty> props)
    {
        fixed (GuiDMProperty* propsPointer = props)
        {
            return GuiDMSaveProperties(file, propsPointer, props.Length);
        }
    }
}
