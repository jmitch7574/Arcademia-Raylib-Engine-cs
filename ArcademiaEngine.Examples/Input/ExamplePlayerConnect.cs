using System.Numerics;

using ArcademiaEngine.Core;
using ArcademiaEngine.Core.Text;

using Raylib_cs;

namespace ArcademiaEngine.Examples.Input;

/// <summary>
/// Demo scene showcasing how a player join or player select scene can be built using the InputManager and ActionManager.
/// </summary>
public class ExamplePlayerConnect : Scene
{
    /// <summary>
    /// Player connect config.
    /// </summary>
    private PlayerConnectConfig config;

    /// <summary>
    /// Scene viewport.
    /// </summary>
    Viewport viewport;

    /// <summary>
    /// Scene Width.
    /// </summary>
    const int SceneWidth = 640;

    /// <summary>
    /// Scene Height.
    /// </summary>
    const int SceneHeight = 360;

    /// <summary>
    /// The horizontal space usable by the player graphics.
    /// </summary>
    const int UsableWidth = 480;

    /// <summary>
    /// The vertical space usable by the player graphics.
    /// </summary>
    const int UsableHeight = 220;

    /// <summary>
    /// Padding between player graphics.
    /// </summary>
    const int Padding = 16;

    /// <summary>
    /// How many player graphics exist on the first row.
    /// </summary>
    private int rowOneCount = 0;

    /// <summary>
    /// How many player graphics exist in the second row.
    /// </summary>
    private int rowTwoCount = 0;

    /// <summary>
    /// The micro texture used to represent keyboard players.
    /// </summary>
    private Texture2D keyboardMicro;

    /// <summary>
    /// The micro texture used to represent controller players.
    /// </summary>
    private Texture2D controllerMicro;

    /// <summary>
    /// The micro texture used to represent arcade players.
    /// </summary>
    private Texture2D arcadeMicro;

    /// <summary>
    /// Background color.
    /// </summary>
    public Color Background = new(34, 32, 52, 255);

    /// <summary>
    /// Color for the outlines of the player graphics.
    /// </summary>
    public Color Outline = new(63, 63, 116, 255);

    /// <summary>
    /// Text color.
    /// </summary>
    public Color TextColor = new(63, 63, 116, 255);

    public ExamplePlayerConnect() : this(new PlayerConnectConfig
    {
        MinPlayers = 1,
        MaxPlayers = 2,
        OnComplete = () => Inspector.Log("Player Connect Complete")
    })
    { }

    public ExamplePlayerConnect(PlayerConnectConfig config) : base("ExamplePlayerConnect")
    {
        this.config = config;
    }


    public override void SceneStart()
    {
        viewport = new Viewport(SceneWidth, SceneHeight);

        if (this.config.MaxPlayers > InputManager.EngineMaxPlayers)
        {
            Inspector.Error("Cannot initialise PlayerConnect with more plays than engine limit");
            //SceneManager.SetScene(new RaylibLogo());
        }

        // Load micro textures.
        string microPath = $"{Resources.GetResourcePath()}/engine/control-icons/micro";
        keyboardMicro = Raylib.LoadTexture($"{microPath}/keyboard_micro.png");
        controllerMicro = Raylib.LoadTexture($"{microPath}/controller_micro.png");
        arcadeMicro = Raylib.LoadTexture($"{microPath}/arcade_micro.png");

        InputManager.IsListening = true;
    }

    public override void SceneEnd()
    {
        Raylib.UnloadTexture(keyboardMicro);
        Raylib.UnloadTexture(controllerMicro);
        Raylib.UnloadTexture(arcadeMicro);

        InputManager.IsListening = false;
    }

    public override void Draw()
    {
        // Global input drawing options.
        InputGraphics.GlobalOptions globalOptions = new InputGraphics.GlobalOptions
        {
            Reactive = false,
            OutlineColor = Outline,
            FillColor = Raylib.ColorBrightness(Background, -0.2f),
            IconColor = TextColor,
        };

        // Declare Text Settings.
        TextSettings textSettings = new()
        {
            FontSize = 30, // Default, overriden by most draws
            Color = TextColor,
            HorizontalAlignment = Alignment.Middle,
            VerticalAlignment = Alignment.Middle
        };

        viewport.Begin();

        Raylib.ClearBackground(Background);

        // Top Text.
        ImmediateText.Draw("Who's Playing...", new Vector2(320, 25), textSettings);

        // Bottom Text.
        InputGraphics.KeyboardKeyOptions keyFormat = new InputGraphics.KeyboardKeyOptions
        {
            Base = globalOptions with { Height = 10 },
        };


        if (InputManager.GetPlayerCount() < config.MinPlayers)
        {
            // Draw notice text if not enough players have joined.
            ImmediateText.Draw($"Minimum {config.MinPlayers} Required", new Vector2(320, 330), textSettings);
        }
        else
        {
            // Draw start command and relevant input graphic.
            if (Engine.IsArcademia())
            {
                ImmediateText.Draw($"Press Start to Begin", new Vector2(320, 330), textSettings);
            }
            else
            {
                int keyWidth = InputGraphics.CalculateKeyWidth(KeyboardKey.Enter, keyFormat);

                InputGraphics.DrawKeyboardKey(new Vector2(320 - keyWidth, 305), KeyboardKey.Enter, out int width, keyFormat);

                InputGraphics.DrawMenuButton(new Vector2(320 + 30, 305), new InputGraphics.GamepadMenuOptions
                {
                    Base = globalOptions with { Height = 15 },
                    Button = GamepadButton.MiddleRight
                });

                ImmediateText.Draw("/", new Vector2(320, 305), textSettings with { FontSize = 20 });

                ImmediateText.Draw($"Press to Begin", new Vector2(320, 330), textSettings with { FontSize = 30 });
            }
        }

        // Calculate the row split for maximum players.
        if (config.MaxPlayers < 4)
        {
            rowOneCount = config.MaxPlayers;
            rowTwoCount = 0;
        }
        else
        {
            rowOneCount = (int)float.Ceiling((float)config.MaxPlayers / 2);
            rowTwoCount = (int)float.Floor((float)config.MaxPlayers / 2);
        }

        bool isThereSecondRow = rowTwoCount > 0;

        // Draw each possible player slot graphic.
        for (int i = 0; i < config.MaxPlayers; i++)
        {
            // Calculate graphic size and position.
            bool isInSecondRow = i >= rowOneCount;

            int rowIndex = i;
            if (isInSecondRow)
                rowIndex -= rowOneCount;

            int neighbours;
            if (!isInSecondRow)
                neighbours = rowOneCount;
            else
                neighbours = rowTwoCount;

            float width = ((float)UsableWidth - (Padding * (neighbours - 1))) / neighbours;
            float height = isThereSecondRow ? ((float)UsableHeight - Padding) / 2f : (float)UsableHeight;

            // Calculate position of graphic.
            float x = rowIndex * (width + Padding);
            float y = isInSecondRow ? (height + Padding) : 0;

            // Graphic offset from the top left of the screen.
            x += 80;
            y += 60;

            // Calculate the center of the graphic.
            float centerX = x + width / 2;
            float centerY = y + height / 2;

            // Draw the graphic's inactive background.
            Raylib.DrawRectangleRec(new Rectangle(x, y, width, height), Background);

            // Player slot number in the middle of the inactive graphic.
            ImmediateText.Draw($"{i + 1}", new Vector2(centerX, centerY - 30), textSettings);

            if (Engine.IsArcademia())
            {
                // Draw the Start button to inform arcademia players to join.
                InputGraphics.DrawArcademiaButton(new Vector2(centerX - 25, centerY + 10), new InputGraphics.ArcademiaButtonOptions
                {
                    Base = globalOptions with { Height = 15 },
                    Button = ArcademiaKeybind.P1_A
                });
                ImmediateText.Draw("Join", new Vector2(centerX - 10, centerY + 10), textSettings with { FontSize = 20 });
            }
            else
            {
                // For desktop users, draw the join key of the next available keyboard (if one exists). And the gamepad's join button.
                ButtonAction JoinGame = ActionMap.GetButtonAction("JoinGame");

                // Calculate the next empty keyboard slot and get its key input.
                int nextEmptyKbSlot = Enumerable.Range(0, InputManager.MaxKeyboardPlayers)
                    .FirstOrDefault(kb => InputManager.Players.All(p =>
                        !p.IsActive || !p.Input.IsKeyboard || p.Input.InputIdx != kb));

                KeyboardKey nextJoinKey = JoinGame.KeyboardKeys[nextEmptyKbSlot];
                int keyWidth = InputGraphics.CalculateKeyWidth(nextJoinKey, keyFormat);

                // Draw the join text above the input graphics.
                ImmediateText.Draw("Join", new Vector2(centerX, centerY + 10), textSettings with { FontSize = 10 });

                InputGraphics.GamepadFaceOptions JoinButton = new InputGraphics.GamepadFaceOptions
                {
                    Base = globalOptions with { Height = 10 },
                    Directions = InputGraphics.AxisDirections.DOWN
                };

                // Draw relevant input graphics.
                if (InputManager.GetKeyboardPlayerCount() < InputManager.MaxKeyboardPlayers)
                {
                    InputGraphics.DrawKeyboardKey(new Vector2(centerX - keyWidth / 2 - 10, centerY + 30), nextJoinKey, out int Keywidth, keyFormat);
                    InputGraphics.DrawFaceButtons(new Vector2(centerX + 15, centerY + 30), JoinButton);
                }
                else
                {
                    InputGraphics.DrawFaceButtons(new Vector2(centerX, centerY + 30), JoinButton);
                }
            }

            // Draw Player Info if player exists.
            PlayerSlot player = InputManager.Players[i];
            if (player.IsActive)
            {
                // Animate the active player background.
                float animHeight = Easings.OutQuint(float.Clamp(player.Input.Lifetime / 2, 0, 1)) * height;
                float animWidth = Easings.OutQuint(float.Clamp(player.Input.Lifetime / 2, 0, 1)) * width;

                // Calculate the offsetted position for the animation.
                float startY = y + ((height / 2) - (animHeight / 2));
                float startX = x + ((width / 2) - (animWidth / 2));

                // Draw the active player background as a square expanding from the center.
                Raylib.BeginScissorMode((int)startX, (int)startY, (int)animWidth, (int)animHeight);

                // Draw the joined player background.
                Raylib.DrawRectangleRec(new Rectangle(x, y, width, height), Raylib.ColorBrightness(player.GetColour(), 0.5f));

                // Get the correct micro texture for this player.
                Texture2D targetTexture = player.Input.IsKeyboard ? keyboardMicro : controllerMicro;

                if (Engine.IsArcademia())
                    targetTexture = arcadeMicro;

                // Bounce the micro texture when the player makes an identifying input.
                float scale = 1.5f - float.Clamp(player.Input.TimeSinceIdentifyingInput * 2.0f,
                                      0.0f, 0.5f);

                // Calculate the position of the micro texture.
                Vector2 position =
                    new(centerX - (32 * scale), centerY + 16 - (16 * scale));

                Raylib.DrawTextureEx(targetTexture, position, 0, scale, Raylib.ColorAlpha(Palette.White, 0.4f));

                // Draw the player number.
                ImmediateText.Draw($"P{i + 1}", new Vector2(centerX, centerY), new TextSettings()
                {
                    FontSize = 40,
                    Color = Raylib.ColorBrightness(player.GetColour(), 0.8f),
                    HorizontalAlignment = Alignment.Middle,
                    VerticalAlignment = Alignment.End
                });

                Raylib.EndScissorMode();
            }

            // Draw Outline
            Raylib.DrawRectangleLinesEx(new Rectangle(x, y, width, height), 2, Outline);
        }

        viewport.End();
        viewport.Draw();
    }

    protected override void Update()
    {
#if DEBUG
        if (Raylib.IsKeyPressed(KeyboardKey.Right))
            config.MaxPlayers++;
        if (Raylib.IsKeyPressed(KeyboardKey.Left))
            config.MaxPlayers--;

        config.MaxPlayers = int.Clamp(config.MaxPlayers, 1, InputManager.EngineMaxPlayers);
#endif

        if (InputManager.GetPlayerCount() >= config.MinPlayers && ActionMap.IsActionPressedGlobal("StartGame", false))
        {
            config.OnComplete?.Invoke();
        }
    }
}