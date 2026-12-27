using System.Numerics;

using ArcademiaEngine.Core;
using ArcademiaEngine.Core.Text;

using Raylib_cs;

namespace ArcademiaEngine.Examples.Multiplayer;

/// <summary>
/// This scene shows how dynamic and automatic splitscreening can be accomplished using RenderTextures and the custom input system.
/// The scene automatically recalculates screen divisions and placements anytime a player joins or leaves.
/// </summary>
public class SplitscreenMultiplayerExample : Scene
{

    /// <summary>
    /// Holds player data for a given player slot.
    /// </summary>
    private class SplitscreenExamplePlayer
    {
        /// <summary>
        /// Player position in world space.
        /// </summary>
        public Vector2 Position;

        /// <summary>
        /// The player's own viewport (screen).
        /// </summary>
        public Viewport Viewport;

        /// <summary>
        /// What area of the real screen does the player's split take up.
        /// </summary>
        public Rectangle Divide;

        /// <summary>
        /// The player's camera.
        /// </summary>
        public Camera2D Camera;

        public SplitscreenExamplePlayer()
        {
            Position = new(200, 200);
            Camera = new Camera2D
            {
                Zoom = 1
            };
            Viewport = new(640, 360);
        }
    }

    /// <summary>
    /// Viewport which the individual screen splits get rendered to.
    /// </summary>
    readonly Viewport viewport = new(640, 360);

    /// <summary>
    /// Width of the level in square units.
    /// </summary>
    const int LevelWidth = 100;

    /// <summary>
    /// Height of the level in square units.
    /// </summary>
    const int LevelHeight = 100;

    /// <summary>
    /// The size of a square unit.
    /// </summary>
    const int TileSize = 16;

    /// <summary>
    /// List of players in scene.
    /// </summary>
    List<SplitscreenExamplePlayer> players;

    /// <summary>
    /// Track the number of active players so that a divide update can occur when it changes.
    /// </summary>
    int previousPlayerCount = -1;

    /// <summary>
    /// A rich text object that demonstrates rich text in camera space.
    /// </summary>
    RichText greeting;

    public SplitscreenMultiplayerExample() : base("SplitscreenMultiplayerExample")
    {
    }

    public override void SceneStart()
    {
        // Initialise our players.
        players = [];
        for (int i = 0; i < InputManager.EngineMaxPlayers; i++)
        {
            players.Add(new SplitscreenExamplePlayer());
        }

        // Set input to listening so players can join.
        InputManager.IsListening = true;

        greeting = new("""<wave><outline color="#000000">Hello there</outline></wave>""", new Vector2(50, 50), new TextSettings
        {
            FontSize = 10,
            Color = Palette.White,
            HorizontalAlignment = Alignment.Middle,
            VerticalAlignment = Alignment.Middle
        });
    }

    public override void SceneEnd()
    {

    }

    protected override void Update()
    {
        // Begin tracking player count.
        int activePlayerCount = 0;

        // Iterate over all possible player slots.
        for (int i = 0; i < InputManager.EngineMaxPlayers; i++)
        {
            PlayerSlot input = InputManager.Players[i];

            // Skip non-active players.
            if (input.IsActive)
            {
                activePlayerCount++;

                players[i].Position += input.Input.GetVectorAction("Movement") * 64.0f * Raylib.GetFrameTime();                // Move player.
                players[i].Camera.Target = new Vector2((int)players[i].Position.X, (int)players[i].Position.Y);                 // Move camera.
                players[i].Camera.Offset = new Vector2((int)players[i].Divide.Width / 2, (int)players[i].Divide.Height / 2);    // Center camera.
            }
        }

        // If there are no players then don't bother splitting screen.
        if (activePlayerCount == 0) return;

        // Reupdate screen splits if player count changes.
        if (previousPlayerCount != activePlayerCount)
        {
            // Get viewport divides.
            List<Rectangle> divides = viewport.Divide(activePlayerCount);

            // Track playerslots and divides separately.
            int index = 0;
            int assignments = 0;

            // While there are still divides to be assigned.
            while (assignments < divides.Count)
            {
                // Don't assign divides to inactive players.
                if (!InputManager.Players[index].IsActive)
                {
                    index++;
                    continue;
                }

                // Assign divide and create new render texture with divide's dimensions.
                players[index].Viewport = new((int)divides[0].Width, (int)divides[0].Height);
                players[index].Divide = divides[assignments];

                index++;
                assignments++;
            }
        }

        previousPlayerCount = activePlayerCount;
    }

    public override void Draw()
    {
        // Don't draw if there are no players.
        if (previousPlayerCount == 0)
        {
            ImmediateText.Draw("No Players Connected", new Vector2(viewport.Width / 2, viewport.Height / 2), new TextSettings
            {
                FontSize = 40,
                Color = Palette.White,
                HorizontalAlignment = Alignment.Middle,
                VerticalAlignment = Alignment.Middle
            });

            return;
        }

        // Iterate over all player slots.
        for (int i = 0; i < InputManager.EngineMaxPlayers; i++)
        {
            // Don't draw anything for inactive players.
            if (!InputManager.Players[i].IsActive)
            {
                continue;
            }

            // Begin drawing in active player's render texture.
            players[i].Viewport.Begin();
            Raylib.ClearBackground(Palette.White);
            GameCamera.Begin(players[i].Camera);

            // Draw Grid.
            for (int x = 0; x <= LevelWidth; x++)
            {
                Raylib.DrawLineEx(new Vector2(x * TileSize, 0),
                           new Vector2(x * TileSize, LevelHeight * TileSize), 2, Palette.Gray);
            }
            for (int y = 0; y <= LevelHeight; y++)
            {
                Raylib.DrawLineEx(new Vector2(0, y * TileSize),
                           new Vector2(LevelWidth * TileSize, y * TileSize), 2, Palette.Gray);
            }

            greeting.Draw();

            // Draw other players faded.
            for (int j = 0; j < InputManager.EngineMaxPlayers; j++)
            {
                // Don't draw anything for inactive players.
                if (!InputManager.Players[j].IsActive)
                {
                    continue;
                }

                Raylib.DrawRectangle((int)players[j].Position.X, (int)players[j].Position.Y, TileSize, TileSize, Raylib.Fade(InputManager.Players[j].GetColour(), 0.5f));
            }

            // Draw Current Player Solid.
            Raylib.DrawRectangle((int)players[i].Position.X, (int)players[i].Position.Y, TileSize, TileSize, InputManager.Players[i].GetColour());
            GameCamera.End();

            // Draw outline and player number along divide border.
            Raylib.DrawRectangleLinesEx(new Rectangle(0, 0, (int)players[i].Divide.Width, (int)players[i].Divide.Height), 5, InputManager.Players[i].GetColour());
            Raylib.DrawText($"P{i + 1}", 10, 10, 30, InputManager.Players[i].GetColour());

            players[i].Viewport.End();
        }

        // Draw divides to scene's viewport.
        viewport.Begin();
        Raylib.ClearBackground(Palette.Black);
        for (int i = 0; i < InputManager.EngineMaxPlayers; i++)
        {
            if (!InputManager.Players[i].IsActive)
            {
                continue;
            }

            players[i].Viewport.Draw(players[i].Divide);
        }
        viewport.End();
        viewport.Draw();
    }
}