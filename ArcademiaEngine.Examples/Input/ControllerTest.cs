using System.Numerics;

using ArcademiaEngine.Core;
using ArcademiaEngine.Core.Text;

using Raylib_cs;

namespace ArcademiaEngine.Examples.Input;

/// <summary>
/// Scene for testing how Raylib reads controller inputs.
/// 
/// The user can switch between all 128 possible polled controllers and check face, dpad, bumper, trigger, and stick input.
/// Controllers are swapped using the arrow keys.
/// </summary>
public class ControllerTest : Scene
{
    /// <summary>
    /// Scene Viewport.
    /// </summary>
    readonly Viewport viewport = new(640, 360);

    /// <summary>
    /// Texture for controller shape.
    /// </summary>
    Texture2D controllerTex;

    /// <summary>
    /// The controller slot currently being tested.
    /// </summary>
    int controllerId = 0;

    // Text Options.
    InputGraphics.GlobalOptions globalOptions;
    InputGraphics.GamepadFaceOptions gamepadFaceOptions;
    InputGraphics.GamepadStickOptions gamepadStickOptions;
    InputGraphics.GamepadShoulderOptions gamepadShoulderOptions;
    InputGraphics.GamepadTriggerOptions gamepadTriggerOptions;
    InputGraphics.GamepadMenuOptions gamepadMenuOptions;

    public ControllerTest() : base("ControllerTest")
    {
    }

    public override void SceneStart()
    {
        // Load controller texture.
        controllerTex = Raylib.LoadTexture("Resources/engine/control-icons/controller.png");

        globalOptions = new InputGraphics.GlobalOptions
        {
            Height = 25,
            Reactive = true,
            OutlineColor = Palette.Raylib.Blue,
            FillColor = Palette.Raylib.DarkBlue,
            IconColor = Palette.White,
            SpecialColor = Palette.White
        };

        gamepadFaceOptions = new InputGraphics.GamepadFaceOptions
        {
            Base = globalOptions
        };

        gamepadStickOptions = new InputGraphics.GamepadStickOptions
        {
            Base = globalOptions,
            StickPress = false
        };

        gamepadShoulderOptions = new InputGraphics.GamepadShoulderOptions
        {
            Base = globalOptions with { Height = 20 },
            Button = GamepadButton.LeftTrigger1
        };

        gamepadTriggerOptions = new InputGraphics.GamepadTriggerOptions
        {
            Base = globalOptions with { Height = 20 },
            Axis = GamepadAxis.LeftTrigger
        };

        gamepadMenuOptions = new InputGraphics.GamepadMenuOptions
        {
            Base = globalOptions with { Height = 20 },
            Button = GamepadButton.MiddleLeft
        };
    }

    public override void SceneEnd()
    {
        Raylib.UnloadTexture(controllerTex);
    }

    public override void Draw()
    {
        int cX = 320;
        int cY = 180;

        // Check if there is a controller in the current controller slot.
        bool validController = Raylib.IsGamepadAvailable(controllerId);

        viewport.Begin();
        Raylib.ClearBackground(Palette.Black);

        TextSettings textSettings = new()
        {
            FontSize = 10,
            Color = Palette.White,
            HorizontalAlignment = Alignment.Middle,
            VerticalAlignment = Alignment.Middle
        };

        ImmediateText.Draw($"Gamepad {controllerId}", new Vector2(cX, 10), textSettings);

        if (!validController)
        {
            // Draw a warning message if no controller is in slot.
            ImmediateText.Draw("No Controller", new Vector2(cX, 25), textSettings);
            Raylib.DrawTexture(controllerTex, 0, 0, Raylib.ColorBrightness(Palette.Raylib.DarkBlue, -0.5f));
            viewport.End();
            viewport.Draw();
            return;
        }

        ImmediateText.Draw(Raylib.GetGamepadName_(controllerId), new Vector2(cX, 25), textSettings);

        Raylib.DrawTexture(controllerTex, 0, 0, Raylib.ColorBrightness(Palette.Raylib.DarkBlue, -0.25f));

        // Draw Sticks.
        gamepadStickOptions.StickLabel = 'L';
        gamepadStickOptions.HorizontalAxis = GamepadAxis.LeftX;
        gamepadStickOptions.VerticalAxis = GamepadAxis.LeftY;
        gamepadStickOptions.StickPressButton = GamepadButton.LeftThumb;
        InputGraphics.DrawStick(new Vector2(cX - 75, cY + 100), gamepadStickOptions);


        gamepadStickOptions.StickLabel = 'R';
        gamepadStickOptions.HorizontalAxis = GamepadAxis.RightX;
        gamepadStickOptions.VerticalAxis = GamepadAxis.RightY;
        gamepadStickOptions.StickPressButton = GamepadButton.RightThumb;
        InputGraphics.DrawStick(new Vector2(cX + 75, cY + 100), gamepadStickOptions);

        // Draw Dpad.
        InputGraphics.DrawDirectionalPad(new Vector2(cX - 100, cY + 25), gamepadFaceOptions);

        // Draw Face buttons.
        InputGraphics.DrawFaceButtons(new Vector2(cX + 100, cY + 25), gamepadFaceOptions);

        // Start and Select.
        gamepadMenuOptions.Button = GamepadButton.MiddleLeft;
        InputGraphics.DrawMenuButton(new Vector2(cX - 35, cY - 25), gamepadMenuOptions);
        gamepadMenuOptions.Button = GamepadButton.MiddleRight;
        InputGraphics.DrawMenuButton(new Vector2(cX + 35, cY - 25), gamepadMenuOptions);

        // Bumpers.
        gamepadShoulderOptions.Button = GamepadButton.LeftTrigger1;
        InputGraphics.DrawShoulderButton(new Vector2(cX - 115, cY - 70), gamepadShoulderOptions);
        gamepadShoulderOptions.Button = GamepadButton.RightTrigger1;
        InputGraphics.DrawShoulderButton(new Vector2(cX + 115, cY - 70), gamepadShoulderOptions);

        // Triggers.
        gamepadTriggerOptions.Button = GamepadButton.LeftTrigger2;
        gamepadTriggerOptions.Axis = GamepadAxis.LeftTrigger;
        InputGraphics.DrawTriggerButton(new Vector2(cX - 110, cY - 111), gamepadTriggerOptions);
        gamepadTriggerOptions.Button = GamepadButton.RightTrigger2;
        gamepadTriggerOptions.Axis = GamepadAxis.RightTrigger;
        InputGraphics.DrawTriggerButton(new Vector2(cX + 110, cY - 111), gamepadTriggerOptions);

        viewport.End();
        viewport.Draw();
    }

    protected override void Update()
    {
        // Move throughout controller slots with arrow keys.
        if (Raylib.IsKeyPressed(KeyboardKey.Right))
        {
            controllerId++;
        }
        if (Raylib.IsKeyPressed(KeyboardKey.Left))
        {
            controllerId--;
        }

        controllerId = (controllerId + InputManager.MaxControllerPolls) % InputManager.MaxControllerPolls;
    }

}