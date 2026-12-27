using System.Numerics;

using ArcademiaEngine.Core.Text;

using Raylib_cs;

namespace ArcademiaEngine.Core;

/// <summary>
/// Class for drawing Input Icons in an immediate context.
/// </summary>
public static class InputGraphics
{
    /// <summary>
    /// Texture for a keyboard key.
    /// </summary>
    private static Texture2D keyTex;

    /// <summary>
    /// Nine-patch render info for the key texture.
    /// </summary>
    private static NPatchInfo keyInfo;

    /// <summary>
    /// Shader that alters the colours of the key texture with the provided draw colours.
    /// </summary>
    private static Shader keyShader;

    /// <summary>
    /// Settings for drawing text on inputs.
    /// </summary>
    /// <returns></returns>
    private static TextSettings textSettings = new()
    {
        FontSize = 0,
        Color = Palette.White,
        HorizontalAlignment = Alignment.Middle,
        VerticalAlignment = Alignment.Middle
    };

    /// <summary>
    /// Settings that apply to all inputs drawn.
    /// </summary>
    public struct GlobalOptions
    {
        public int Height;
        public bool Reactive;
        public int? ControllerId;
        public Color OutlineColor;              // Outlines
        public Color FillColor;                 // Fills
        public Color IconColor = Palette.White; // Appendages like arrows
        public Color TextColor = Palette.White; // Text
        public Color SpecialColor;              // Active Presses for Face buttons and Dpad

        public GlobalOptions()
        {

        }
    }

    /// <summary>
    /// Settings for drawing keyboard keys.
    /// </summary>
    public struct KeyboardKeyOptions
    {
        public GlobalOptions Base;
    };

    /// <summary>
    /// Settings for drawing gamepad face buttons.
    /// </summary>
    public struct GamepadFaceOptions
    {
        public GlobalOptions Base;
        public AxisDirections Directions;
    };

    /// <summary>
    /// Settings for drawing gamepad joysticks.
    /// </summary>
    public struct GamepadStickOptions
    {
        public GlobalOptions Base;
        public AxisDirections Directions;
        public GamepadAxis? HorizontalAxis;
        public GamepadAxis? VerticalAxis;
        public GamepadButton? StickPressButton;
        public char StickLabel;
        public bool StickPress;
    };

    /// <summary>
    /// Settings for drawing gamepad shoulder buttons.
    /// </summary>
    public struct GamepadShoulderOptions
    {
        public GlobalOptions Base;
        public GamepadButton Button;
    };

    /// <summary>
    /// Settings for drawing gamepad triggers.
    /// </summary>
    public struct GamepadTriggerOptions
    {
        public GlobalOptions Base;
        public GamepadButton? Button;
        public GamepadAxis? Axis;
    };

    /// <summary>
    /// Settings for drawing the central gamepad buttons (start, select, home).
    /// </summary>
    public struct GamepadMenuOptions
    {
        public GlobalOptions Base;
        public GamepadButton Button;
    }

    /// <summary>
    /// Settings for drawing arcademia joystick.
    /// </summary>
    public struct ArcademiaStickOptions
    {
        public GlobalOptions Base;
        public AxisDirections Directions;
    }

    /// <summary>
    /// Settings for drawing arcademia buttons.
    /// </summary>
    public struct ArcademiaButtonOptions
    {
        public GlobalOptions Base;
        public ArcademiaKeybind Button;
    }

    /// <summary>
    /// Flags enum for describing which directions should be highlighted when drawing face buttons, dpads, joysticks.
    /// </summary>
    [Flags]
    public enum AxisDirections
    {
        UP = 1,
        DOWN = 2,
        LEFT = 4,
        RIGHT = 8,
    }

    /// <summary>
    /// Convert a GamepadButton to an AxisDirection.
    /// </summary>
    public static AxisDirections GamepadToAxisDirections(GamepadButton btn) => btn switch
    {
        GamepadButton.LeftFaceUp or GamepadButton.RightFaceUp => AxisDirections.UP,
        GamepadButton.LeftFaceDown or GamepadButton.RightFaceDown => AxisDirections.DOWN,
        GamepadButton.LeftFaceLeft or GamepadButton.RightFaceLeft => AxisDirections.LEFT,
        GamepadButton.LeftFaceRight or GamepadButton.RightFaceRight => AxisDirections.RIGHT,
        _ => throw new NotImplementedException()
    };

    public static void Init()
    {
        keyTex = Raylib.LoadTexture(Resources.GetPath("engine/control-icons/key_background.png"));

        // KeyInfo (16x16 texture)
        keyInfo = new NPatchInfo
        {
            Source = new Rectangle(0, 0, 16, 16),
            Left = 3,
            Right = 3,
            Top = 3,
            Bottom = 5,
            Layout = NPatchLayout.NinePatch
        };

        // Web build requires different shader.
        if (Engine.IsWeb()) keyShader = Raylib.LoadShader(null, Resources.GetPath("engine/shaders/KeyShaderWeb.fs"));
        else keyShader = Raylib.LoadShader(null, Resources.GetPath("engine/shaders/KeyShaderDesktop.fs"));
    }

    /// <summary>
    /// Calculate the total pixel width that will be used when drawing a key.
    /// </summary>
    public static int CalculateKeyWidth(KeyboardKey key, KeyboardKeyOptions options)
    {
        string text = GetKeyDisplayName(key);
        int fontSize = options.Base.Height;

        Vector2 size = Raylib.MeasureTextEx(Raylib.GetFontDefault(), text, fontSize, MathF.Floor(fontSize / 10));


        int width = (int)size.X + fontSize;
        int boxHeight = (int)size.Y + fontSize;

        width = Math.Max(width, boxHeight);

        return width;
    }

    /// <summary>
    /// Draw a keyboard key.
    /// </summary>
    /// <param name="center">Center position of the key.</param>
    /// <param name="key">The key to be drawn.</param>
    /// <param name="width">The final width used by the key.</param>
    /// <param name="options">Key settings.</param>
    public static void DrawKeyboardKey(Vector2 center, KeyboardKey key, out int width, KeyboardKeyOptions options)
    {
        if (options.Base.Reactive && Raylib.IsKeyDown(key)) options.Base.OutlineColor = Raylib.ColorBrightness(options.Base.OutlineColor, 0.25f);

        // Update Shader Info.
        int replaceLoc0 = Raylib.GetShaderLocation(keyShader, "replaceColor0");
        int replaceLoc1 = Raylib.GetShaderLocation(keyShader, "replaceColor1");
        int replaceLoc2 = Raylib.GetShaderLocation(keyShader, "replaceColor2");
        int tolLoc = Raylib.GetShaderLocation(keyShader, "tolerance");

        Vector4 repColor0 = Raylib.ColorNormalize(Raylib.ColorBrightness(options.Base.FillColor, -0.5f));
        Vector4 repColor1 = Raylib.ColorNormalize(Raylib.ColorBrightness(options.Base.FillColor, -0.2f));
        Vector4 repColor2 = Raylib.ColorNormalize(options.Base.FillColor);

        Raylib.SetShaderValue(keyShader, replaceLoc0, repColor0, ShaderUniformDataType.Vec4);
        Raylib.SetShaderValue(keyShader, replaceLoc1, repColor1, ShaderUniformDataType.Vec4);
        Raylib.SetShaderValue(keyShader, replaceLoc2, repColor2, ShaderUniformDataType.Vec4);
        Raylib.SetShaderValue(keyShader, tolLoc, 0.1f, ShaderUniformDataType.Float);

        string text = GetKeyDisplayName(key);
        int fontSize = options.Base.Height;

        Vector2 size;
        if (key == KeyboardKey.Left || key == KeyboardKey.Right || key == KeyboardKey.Up || key == KeyboardKey.Down)
        {
            size = Raylib.MeasureTextEx(Raylib.GetFontDefault(), "W", fontSize, MathF.Floor(fontSize / 10));
        }
        else
        {
            size = Raylib.MeasureTextEx(Raylib.GetFontDefault(), text, fontSize, MathF.Floor(fontSize / 10));
        }

        // Give the box width some padding.
        float _width = size.X + fontSize;

        // Give the box height some padding.
        float boxHeight = size.Y + fontSize;

        _width = Math.Max(_width, boxHeight);

        float topLeftX = (center.X - _width / 2);
        float topLeftY = (center.Y - fontSize / 2);

        float additionalHeight = boxHeight - fontSize;


        Raylib.BeginShaderMode(keyShader);
        Raylib.DrawTextureNPatch(keyTex, keyInfo, new Rectangle(topLeftX, topLeftY - additionalHeight / 2.0f, _width, boxHeight), new Vector2(0, 0), 0, Palette.White);
        Raylib.EndShaderMode();

        width = (int)_width;

        if (key == KeyboardKey.Left || key == KeyboardKey.Right || key == KeyboardKey.Up || key == KeyboardKey.Down)
        {
            Vector2 direction = key switch
            {
                KeyboardKey.Up => new Vector2(0, -1),
                KeyboardKey.Down => new Vector2(0, 1),
                KeyboardKey.Left => new Vector2(-1, 0),
                KeyboardKey.Right => new Vector2(1, 0),
            };

            Arrows.DrawArrow(center + -(direction * size.X / 2f) + new Vector2(0, -boxHeight / 10), direction, size.X, 1, 2, 35, Palette.White);
        }
        else
        {
            ImmediateText.Draw(text, new Vector2(center.X, center.Y), textSettings with { FontSize = fontSize, Color = options.Base.TextColor });
        }
    }

    /// <summary>
    /// Convert a keyboard key to a display string.
    /// </summary>
    public static string GetKeyDisplayName(KeyboardKey key) => key switch
    {
        KeyboardKey.Null => "",
        KeyboardKey.Space => "Space",
        KeyboardKey.KpEnter => "Enter",
        KeyboardKey.Backspace => "Back Space",
        KeyboardKey.Escape => "Esc",
        KeyboardKey.CapsLock => "Caps",
        KeyboardKey.PrintScreen => "PrtScn",
        KeyboardKey.ScrollLock => "ScrLck",
        KeyboardKey.NumLock => "NumLck",
        KeyboardKey.PageUp => "Page Up",
        KeyboardKey.PageDown => "Page Down",
        KeyboardKey.KeyboardMenu => "Menu",

        // Modifiers & Navigation.
        KeyboardKey.LeftShift => "L Shift",
        KeyboardKey.RightShift => "R Shift",
        KeyboardKey.LeftControl => "L Ctrl",
        KeyboardKey.RightControl => "R Ctrl",
        KeyboardKey.LeftAlt => "L Alt",
        KeyboardKey.RightAlt => "R Alt",
        KeyboardKey.LeftSuper => "L Super",
        KeyboardKey.RightSuper => "R Super",
        KeyboardKey.Up => "Up Arrow",
        KeyboardKey.Down => "Down Arrow",
        KeyboardKey.Left => "Left Arrow",
        KeyboardKey.Right => "Right Arrow",

        // Punctuation & Symbols.
        KeyboardKey.Apostrophe => "'",
        KeyboardKey.Comma => ",",
        KeyboardKey.Minus => "-",
        KeyboardKey.Period => ".",
        KeyboardKey.Slash => "/",
        KeyboardKey.Semicolon => ";",
        KeyboardKey.Equal => "=",
        KeyboardKey.LeftBracket => "[",
        KeyboardKey.Backslash => "\\",
        KeyboardKey.RightBracket => "]",
        KeyboardKey.Grave => "`",

        // Numpad Keys.
        KeyboardKey.Kp0 => "Npd 0",
        KeyboardKey.Kp1 => "Npd 1",
        KeyboardKey.Kp2 => "Npd 2",
        KeyboardKey.Kp3 => "Npd 3",
        KeyboardKey.Kp4 => "Npd 4",
        KeyboardKey.Kp5 => "Npd 5",
        KeyboardKey.Kp6 => "Npd 6",
        KeyboardKey.Kp7 => "Npd 7",
        KeyboardKey.Kp8 => "Npd 8",
        KeyboardKey.Kp9 => "Npd 9",
        KeyboardKey.KpDecimal => "Npd .",
        KeyboardKey.KpDivide => "Npd /",
        KeyboardKey.KpMultiply => "Npd *",
        KeyboardKey.KpSubtract => "Npd -",
        KeyboardKey.KpAdd => "Npd +",
        KeyboardKey.KpEqual => "Npd =",

        // Digits.
        KeyboardKey.Zero => "0",
        KeyboardKey.One => "1",
        KeyboardKey.Two => "2",
        KeyboardKey.Three => "3",
        KeyboardKey.Four => "4",
        KeyboardKey.Five => "5",
        KeyboardKey.Six => "6",
        KeyboardKey.Seven => "7",
        KeyboardKey.Eight => "8",
        KeyboardKey.Nine => "9",

        // Values of the enum that are already adequate as strings. (Single letters, F-keys, etc.).
        _ => key.ToString()
    };

    /// <summary>
    /// Get button down of a specific controller or global controllers.
    /// </summary>
    private static bool GetButtonDown(GamepadButton button, int? controllerId)
    {
        if (controllerId != null) return Raylib.IsGamepadButtonDown((int)controllerId, button);
        else return InputManager.GetGlobalGamepadButtonDown(button);
    }

    /// <summary>
    /// Get axis of a specific controller or global controllers.
    /// </summary>
    private static float GetAxis(GamepadAxis axis, int? controllerId)
    {
        if (controllerId != null) return Raylib.GetGamepadAxisMovement((int)controllerId, axis);
        else return InputManager.GetGlobalAxis(axis);
    }

    /// <summary>
    /// Draw gamepad face buttons (ABXY).
    /// </summary>
    /// <param name="center">Center position of the face buttons.</param>
    /// <param name="options">Face button settings.</param>
    public static void DrawFaceButtons(Vector2 center, GamepadFaceOptions options)
    {
        int radius = (int)(options.Base.Height / 3);

        int cX = (int)center.X;
        int cY = (int)center.Y;

        // Convert axis directions into buttons and drawing offsets.
        var directions = new (AxisDirections Flag, GamepadButton button, int OffsetX, int OffsetY)[]
        {
            (AxisDirections.UP, GamepadButton.RightFaceUp, 0, -2 * radius),
            (AxisDirections.DOWN, GamepadButton.RightFaceDown, 0,  2 * radius),
            (AxisDirections.LEFT, GamepadButton.RightFaceLeft, -2 * radius, 0),
            (AxisDirections.RIGHT, GamepadButton.RightFaceRight, 2 * radius, 0)
        };

        foreach (var (flag, button, offsetX, offsetY) in directions)
        {
            var color = options.Directions.HasFlag(flag) ? options.Base.IconColor : options.Base.FillColor;
            if (options.Base.Reactive && GetButtonDown(button, options.Base.ControllerId)) color = options.Base.SpecialColor;

            Raylib.DrawCircle(cX + offsetX, cY + offsetY, radius, color);
        }

        // Button outlines.
        Raylib.DrawCircleLines(cX, cY - (2 * radius), radius, options.Base.OutlineColor); // North
        Raylib.DrawCircleLines(cX, cY + (2 * radius), radius, options.Base.OutlineColor); // South
        Raylib.DrawCircleLines(cX - (2 * radius), cY, radius, options.Base.OutlineColor); // West
        Raylib.DrawCircleLines(cX + (2 * radius), cY, radius, options.Base.OutlineColor); // East
    }

    /// <summary>
    /// Draw gamepad directional buttons (dpad).
    /// </summary>
    /// <param name="center">Center position of the dpad.</param>
    /// <param name="options">Dpad settings.</param>
    public static void DrawDirectionalPad(Vector2 center, GamepadFaceOptions options)
    {
        float thickness = 2;

        int cX = (int)center.X;
        int cY = (int)center.Y;

        // Distance from center to inner edge.
        int borderDist = options.Base.Height / 3;

        // Distance from center to outer edge.
        int edgeDist = options.Base.Height;

        // Triangle base position.  
        int halfDist = options.Base.Height / 2;

        // Background rectangles.
        Raylib.DrawRectangle(cX - edgeDist, cY - borderDist, edgeDist * 2, borderDist * 2, options.Base.FillColor);
        Raylib.DrawRectangle(cX - borderDist, cY - edgeDist, borderDist * 2, edgeDist * 2, options.Base.FillColor);

        // Convert axis directions into triangles.
        var triangles = new (AxisDirections Flag, GamepadButton button, Vector2 V1, Vector2 V2, Vector2 V3)[]
        {
            (
                AxisDirections.UP,
                GamepadButton.LeftFaceUp,
                new Vector2(cX - borderDist, cY - halfDist),
                new Vector2(cX + borderDist, cY - halfDist),
                new Vector2(cX, cY - edgeDist)
            ),
            (
                AxisDirections.DOWN,
                GamepadButton.LeftFaceDown,
                new Vector2(cX, cY + edgeDist),
                new Vector2(cX + borderDist, cY + halfDist),
                new Vector2(cX - borderDist, cY + halfDist)
            ),
            (
                AxisDirections.LEFT,
                GamepadButton.LeftFaceLeft,
                new Vector2(cX - edgeDist, cY),
                new Vector2(cX - halfDist, cY + borderDist),
                new Vector2(cX - halfDist, cY - borderDist)
            ),
            (
                AxisDirections.RIGHT,
                GamepadButton.LeftFaceRight,
                new Vector2(cX + halfDist, cY - borderDist),
                new Vector2(cX + halfDist, cY + borderDist),
                new Vector2(cX + edgeDist, cY)
            )
        };

        // Draw Triangles for active directions
        foreach (var (flag, button, v1, v2, v3) in triangles)
        {
            if (options.Directions.HasFlag(flag))
                Raylib.DrawTriangle(v1, v2, v3, options.Base.IconColor);

            if (options.Base.Reactive && GetButtonDown(button, options.Base.ControllerId))
                Raylib.DrawTriangle(v1, v2, v3, options.Base.SpecialColor);
        }


        // Outlines.

        // Top Direction.
        Raylib.DrawLineEx(new Vector2(cX - borderDist, cY - borderDist), new Vector2(cX - borderDist, cY - edgeDist), thickness, options.Base.OutlineColor);
        Raylib.DrawLineEx(new Vector2(cX - borderDist, cY - edgeDist), new Vector2(cX + borderDist, cY - edgeDist), thickness, options.Base.OutlineColor);
        Raylib.DrawLineEx(new Vector2(cX + borderDist, cY - edgeDist), new Vector2(cX + borderDist, cY - borderDist), thickness, options.Base.OutlineColor);

        // Right Direction.
        Raylib.DrawLineEx(new Vector2(cX + borderDist, cY - borderDist), new Vector2(cX + edgeDist, cY - borderDist), thickness, options.Base.OutlineColor);
        Raylib.DrawLineEx(new Vector2(cX + edgeDist, cY - borderDist), new Vector2(cX + edgeDist, cY + borderDist), thickness, options.Base.OutlineColor);
        Raylib.DrawLineEx(new Vector2(cX + edgeDist, cY + borderDist), new Vector2(cX + borderDist, cY + borderDist), thickness, options.Base.OutlineColor);


        // Bottom Direction.
        Raylib.DrawLineEx(new Vector2(cX - borderDist, cY + borderDist), new Vector2(cX - borderDist, cY + edgeDist), thickness, options.Base.OutlineColor);
        Raylib.DrawLineEx(new Vector2(cX - borderDist, cY + edgeDist), new Vector2(cX + borderDist, cY + edgeDist), thickness, options.Base.OutlineColor);
        Raylib.DrawLineEx(new Vector2(cX + borderDist, cY + edgeDist), new Vector2(cX + borderDist, cY + borderDist), thickness, options.Base.OutlineColor);


        // Left Direction.
        Raylib.DrawLineEx(new Vector2(cX - borderDist, cY - borderDist), new Vector2(cX - edgeDist, cY - borderDist), thickness, options.Base.OutlineColor);
        Raylib.DrawLineEx(new Vector2(cX - edgeDist, cY - borderDist), new Vector2(cX - edgeDist, cY + borderDist), thickness, options.Base.OutlineColor);
        Raylib.DrawLineEx(new Vector2(cX - edgeDist, cY + borderDist), new Vector2(cX - borderDist, cY + borderDist), thickness, options.Base.OutlineColor);
    }

    /// <summary>
    /// Draw a gamepad analogue stick.
    /// </summary>
    /// <param name="center">Center position of the analogue stick.</param>
    /// <param name="options">Analogue stick settings.</param>
    public static void DrawStick(Vector2 center, GamepadStickOptions options)
    {
        float cX = center.X;
        float cY = center.Y;

        int mX = 0;
        int mY = 0;

        if (!options.StickPress)
        {
            if (options.HorizontalAxis != null)
            {
                mX = (int)(GetAxis((GamepadAxis)options.HorizontalAxis, options.Base.ControllerId) * options.Base.Height / 2);
            }

            if (options.VerticalAxis != null)
            {
                mY = (int)(GetAxis((GamepadAxis)options.VerticalAxis, options.Base.ControllerId) * options.Base.Height / 2);
            }
        }

        // Distance from center to inner edge.
        int stickOutlineEnd = (int)(options.Base.Height / 1.25f);

        // Distance from center to inner edge.
        int stickOutlineStart = (int)(options.Base.Height / 1.5f);

        // Distance from center to inner edge.
        int triangleStart = stickOutlineEnd + 2;

        // Distance from center to outer edge.
        int triangleHalfWidth = (int)(options.Base.Height / 3f);

        // Distance from center to outer edge.
        int edgeDist = (int)(options.Base.Height * 1.25f);

        int fontSize = ((int)(options.Base.Height / 10) * 10);

        if (!options.StickPress)
        {
            if (options.Directions.HasFlag(AxisDirections.UP))
                Raylib.DrawTriangle(new Vector2(cX - triangleHalfWidth, cY - triangleStart), new Vector2(cX + triangleHalfWidth, cY - triangleStart), new Vector2(cX, cY - edgeDist), options.Base.IconColor);

            if (options.Directions.HasFlag(AxisDirections.DOWN))
                Raylib.DrawTriangle(new Vector2(cX, cY + edgeDist), new Vector2(cX + triangleHalfWidth, cY + triangleStart), new Vector2(cX - triangleHalfWidth, cY + triangleStart), options.Base.IconColor);

            if (options.Directions.HasFlag(AxisDirections.LEFT))
                Raylib.DrawTriangle(new Vector2(cX - edgeDist, cY), new Vector2(cX - triangleStart, cY + triangleHalfWidth), new Vector2(cX - triangleStart, cY - triangleHalfWidth), options.Base.IconColor);

            if (options.Directions.HasFlag(AxisDirections.RIGHT))
                Raylib.DrawTriangle(new Vector2(cX + triangleStart, cY - triangleHalfWidth), new Vector2(cX + triangleStart, cY + triangleHalfWidth), new Vector2(cX + edgeDist, cY), options.Base.IconColor);
        }

        // Stick Background.
        if (options.Base.Reactive && GetButtonDown((GamepadButton)options.StickPressButton, options.Base.ControllerId))
            Raylib.DrawCircleV(new(cX + mX, cY + mY), stickOutlineStart, Raylib.ColorBrightness(options.Base.FillColor, 0.25f));
        else
            Raylib.DrawCircleV(new(cX + mX, cY + mY), stickOutlineStart, options.Base.FillColor);

        // Stick Outline.
        Raylib.DrawRing(new Vector2(cX + mX, cY + mY), stickOutlineStart, stickOutlineEnd, 0, 360, 8, options.Base.OutlineColor);

        // Stick Text Label.
        ImmediateText.Draw($"{options.StickLabel}", new Vector2(cX + mX, cY + mY), textSettings with { FontSize = fontSize, Color = options.Base.TextColor });

        // Draw a downwards triangle for stick press.
        if (options.StickPress)
        {
            Raylib.DrawTriangle(new Vector2(cX, cY - options.Base.Height / 3), new Vector2(cX + stickOutlineEnd / 2, cY - stickOutlineEnd), new Vector2(cX - stickOutlineEnd / 2, cY - stickOutlineEnd), options.Base.IconColor);
        }

    }

    public static void DrawShoulderButton(Vector2 center, GamepadShoulderOptions options)
    {
        int cX = (int)center.X;
        int cY = (int)center.Y;

        int fontSize = ((int)(options.Base.Height / 10) * 10);

        int height = (int)(options.Base.Height);
        int width = (int)(height * 2f);

        int topLeftX = cX - width / 2;
        int topLeftY = cY - height / 2;

        string shoulderButtonText = options.Button switch
        {
            GamepadButton.LeftTrigger1 => "L1",
            GamepadButton.RightTrigger1 => "R1",
            _ => "??",
        };

        if (options.Base.Reactive && GetButtonDown((GamepadButton)options.Button, options.Base.ControllerId))
            Raylib.DrawRectangle(topLeftX, topLeftY, width, height, Raylib.ColorBrightness(options.Base.FillColor, 0.25f));
        else
            Raylib.DrawRectangle(topLeftX, topLeftY, width, height, options.Base.FillColor);

        Raylib.DrawRectangleLines(topLeftX, topLeftY, width, height, options.Base.OutlineColor);

        ImmediateText.Draw(shoulderButtonText, new Vector2(cX, cY), textSettings with { FontSize = fontSize, Color = options.Base.TextColor });
    }

    /// <summary>
    /// Draw a gamepad trigger.
    /// </summary>
    /// <param name="center">Center position of the trigger.</param>
    /// <param name="options">Trigger drawing settings.</param>
    public static void DrawTriggerButton(Vector2 center, GamepadTriggerOptions options)
    {
        int cX = (int)center.X;
        int cY = (int)center.Y;

        int fontSize = ((int)(options.Base.Height / 10) * 10);

        string triggerText = "??";

        // Convert GamepadAxis to trigger text.
        if (options.Button == GamepadButton.LeftTrigger2 || options.Axis == GamepadAxis.LeftTrigger) triggerText = "L2";
        if (options.Button == GamepadButton.RightTrigger2 || options.Axis == GamepadAxis.RightTrigger) triggerText = "R2";

        // Give the trigger a tall rectangular shape.
        int height = (int)(fontSize * 2.5f);
        int width = (int)(fontSize * 1.5f);

        int topLeftX = cX - width / 2;
        int topLeftY = cY - height / 2;

        // Draw background.
        Raylib.DrawRectangle(topLeftX, topLeftY, width, height, options.Base.FillColor);

        // Draw a gradual highlight based on how far the trigger is pressed.
        if (options.Base.Reactive)
        {
            if (options.Axis != null)
            {
                int newHeight = (int)(height * float.Clamp(GetAxis((GamepadAxis)options.Axis, options.Base.ControllerId) + 1, 0.0f, 1.0f));
                Raylib.DrawRectangle(topLeftX, topLeftY, width, newHeight, Raylib.ColorBrightness(options.Base.FillColor, 0.2f));
            }
            if (GetButtonDown((GamepadButton)options.Button, options.Base.ControllerId))
            {
                Raylib.DrawRectangle(topLeftX, topLeftY, width, height, Raylib.ColorBrightness(options.Base.FillColor, 0.4f));
            }
        }

        Raylib.DrawRectangleLines(topLeftX, topLeftY, width, height, options.Base.OutlineColor);

        ImmediateText.Draw(triggerText, new Vector2(cX, cY), textSettings with { FontSize = fontSize, Color = options.Base.TextColor });
    }

    /// <summary>
    /// Draw Start / Select.
    /// </summary>
    /// <param name="center">Center of the button</param>
    /// <param name="options">Button options.</param>
    public static void DrawMenuButton(Vector2 center, GamepadMenuOptions options)
    {
        float cX = center.X;
        float cY = center.Y;

        float radiusY = options.Base.Height;
        float radiusX = (radiusY * 1.25f);
        float triangleWidth = (radiusX / 2);

        // Choose which way the triangle faces based on the button being drawn.
        (Vector2 V1, Vector2 V2, Vector2 V3) triangles = options.Button switch
        {
            GamepadButton.MiddleLeft => (
                new Vector2(cX + triangleWidth, cY - radiusY / 2),
                new Vector2(cX - triangleWidth, cY),
                new Vector2(cX + triangleWidth, cY + radiusY / 2)
            ),
            GamepadButton.MiddleRight => (
                new Vector2(cX - triangleWidth, cY + radiusY / 2),
                new Vector2(cX + triangleWidth, cY),
                new Vector2(cX - triangleWidth, cY - radiusY / 2)
            ),
            _ => throw new NotImplementedException(),
        };

        // Highlight the button if it is pressed and reactive.
        if (options.Base.Reactive && GetButtonDown((GamepadButton)options.Button, options.Base.ControllerId))
            Raylib.DrawEllipseV(new(cX, cY), radiusX, radiusY, Raylib.ColorBrightness(options.Base.FillColor, 0.25f));
        else
            Raylib.DrawEllipseV(new(cX, cY), radiusX, radiusY, options.Base.FillColor);

        Raylib.DrawTriangle(triangles.V1, triangles.V2, triangles.V3, options.Base.IconColor);

        Raylib.DrawEllipseLinesV(new(cX, cY), radiusX, radiusY, options.Base.OutlineColor);
    }

    /// <summary>
    /// Draw an arcacdemia joystick.
    /// </summary>
    /// <param name="center">The center of the joystick position at the middle of the stick itself.</param>
    /// <param name="options">Arcademia joystick settings.</param>
    public static void DrawArcademiaStick(Vector2 center, ArcademiaStickOptions options)
    {
        // Calculate the center position of the ball at the top of the stick.
        float joystickCX = center.X;
        float joystickCY = center.Y - options.Base.Height / 2;
        float joystickR = options.Base.Height / 2;

        // Calculate the center position of the joystick base.
        float baseCX = center.X;
        float baseCY = center.Y + options.Base.Height / 2;
        float baseXR = options.Base.Height / 2;
        float baseYR = options.Base.Height / 4;

        // Triangle positioning from joystick ball.
        float triangleStart = joystickR + 2f;
        float triangleHalfWidth = joystickR / 2f;
        float edgeDist = triangleStart + joystickR;

        Raylib.DrawEllipseV(new(baseCX, baseCY), baseXR, baseYR, options.Base.FillColor);
        Raylib.DrawEllipseLinesV(new(baseCX, baseCY), baseXR, baseYR, options.Base.OutlineColor);
        Raylib.DrawLineEx(new Vector2(baseCX, baseCY), new Vector2(joystickCX, joystickCY), 2.0f, options.Base.OutlineColor);

        Raylib.DrawCircleV(new(joystickCX, joystickCY), joystickR, options.Base.FillColor);
        Raylib.DrawCircleLinesV(new(joystickCX, joystickCY), joystickR, options.Base.OutlineColor);

        if (options.Directions.HasFlag(AxisDirections.UP))
        {
            Raylib.DrawTriangle(
                new Vector2(joystickCX, joystickCY - edgeDist),
                new Vector2(joystickCX - triangleHalfWidth, joystickCY - triangleStart),
                new Vector2(joystickCX + triangleHalfWidth, joystickCY - triangleStart),
                options.Base.IconColor
            );
        }

        if (options.Directions.HasFlag(AxisDirections.DOWN))
        {
            Raylib.DrawTriangle(
                new Vector2(joystickCX - triangleHalfWidth, joystickCY + triangleStart),
                new Vector2(joystickCX, joystickCY + edgeDist),
                new Vector2(joystickCX + triangleHalfWidth, joystickCY + triangleStart),
                options.Base.IconColor
            );
        }

        if (options.Directions.HasFlag(AxisDirections.LEFT))
        {
            Raylib.DrawTriangle(
                new Vector2(joystickCX - edgeDist, joystickCY),
                new Vector2(joystickCX - triangleStart, joystickCY + triangleHalfWidth),
                new Vector2(joystickCX - triangleStart, joystickCY - triangleHalfWidth),
                options.Base.IconColor
            );
        }

        if (options.Directions.HasFlag(AxisDirections.RIGHT))
        {
            Raylib.DrawTriangle(
                new Vector2(joystickCX + edgeDist, joystickCY),
                new Vector2(joystickCX + triangleStart, joystickCY - triangleHalfWidth),
                new Vector2(joystickCX + triangleStart, joystickCY + triangleHalfWidth),
                options.Base.IconColor
            );
        }
    }

    /// <summary>
    /// Draw an arcademia button.
    /// </summary>
    /// <param name="center">Center position of the button.</param>
    /// <param name="options">Arcademia Button Settings.</param>
    public static void DrawArcademiaButton(Vector2 center, ArcademiaButtonOptions options)
    {
        int cX = (int)center.X;
        int cY = (int)center.Y;

        int offset = options.Base.Height / 4;

        int fontSize = ((int)(options.Base.Height / 10) * 10);

        Raylib.DrawCircle(cX, cY + offset / 2, options.Base.Height / 2, Raylib.ColorBrightness(options.Base.FillColor, -0.25f));
        Raylib.DrawCircleLines(cX, cY + offset / 2, options.Base.Height / 2, Raylib.ColorBrightness(options.Base.OutlineColor, -0.25f));

        Raylib.DrawCircle(cX, cY - offset / 2, options.Base.Height / 2, options.Base.FillColor);
        Raylib.DrawCircleLines(cX, cY - offset / 2, options.Base.Height / 2, options.Base.OutlineColor);

        (bool isCenter, string message) stringInfo = options.Button switch
        {
            ArcademiaKeybind.P1_START or ArcademiaKeybind.P2_START => (false, "START"),
            ArcademiaKeybind.P1_EXIT or ArcademiaKeybind.P2_EXIT => (false, "EXIT"),
            ArcademiaKeybind.P1_A or ArcademiaKeybind.P2_A => (true, "A"),
            ArcademiaKeybind.P1_B or ArcademiaKeybind.P2_B => (true, "B"),
            ArcademiaKeybind.P1_C or ArcademiaKeybind.P2_C => (true, "C"),
            ArcademiaKeybind.P1_D or ArcademiaKeybind.P2_D => (true, "D"),
            ArcademiaKeybind.P1_E or ArcademiaKeybind.P2_E => (true, "E"),
            ArcademiaKeybind.P1_F or ArcademiaKeybind.P2_F => (true, "F"),
            _ => (true, "?")
        };

        if (stringInfo.isCenter) ImmediateText.Draw(stringInfo.message, new Vector2(cX, cY - offset / 2), textSettings with { FontSize = fontSize, Color = options.Base.TextColor });
        else ImmediateText.Draw(stringInfo.message, new Vector2(cX, cY + (options.Base.Height * 1.2f)), textSettings with { FontSize = fontSize, Color = options.Base.TextColor });
    }
}