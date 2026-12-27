using System.Numerics;

using ArcademiaEngine.Core;
using ArcademiaEngine.Core.Text;

using DotTiled;

using Raylib_cs;

namespace ArcademiaEngine.Examples.Multiplayer;

/// <summary>
/// This scene shows how a dynamic camera and bounds can facilitate single screen multiplayer.
/// </summary>
public class SingleScreenMultiplayerExample : Scene
{
    /// <summary>
    /// A class to hold player data for a given player slot.
    /// </summary>
    private class SplitscreenExamplePlayer
    {
        /// <summary>
        /// The players position.
        /// </summary>
        public Vector2 Position;

        public SplitscreenExamplePlayer()
        {
            Position = new(200, 200);
        }
    }

    /// <summary>
    /// Scene viewport.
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
    /// The camera that focuses on all the players.
    /// </summary>
    Camera2D camera;

    public SingleScreenMultiplayerExample() : base("SingleScreenMultiplayerExample")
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

        InputManager.PlayerJoined += OnPlayerJoin;

        camera = new Camera2D(new Vector2(320, 180), new Vector2(200, 200), 0, 1);
    }

    public override void SceneEnd()
    {
        InputManager.PlayerJoined -= OnPlayerJoin;
    }

    protected override void Update()
    {
        // Iterate over all possible player slots.
        for (int i = 0; i < InputManager.EngineMaxPlayers; i++)
        {
            PlayerSlot input = InputManager.Players[i];

            // Skip non-active players
            if (input.IsActive)
            {
                players[i].Position += input.Input.GetVectorAction("Movement") * 64.0f * Raylib.GetFrameTime();  // Move player
            }
        }

        // Fit Camera to Player bounds.
        if (InputManager.GetPlayerCount() == 0) return;

        float minX = float.PositiveInfinity;
        float maxX = float.NegativeInfinity;
        float minY = float.PositiveInfinity;
        float maxY = float.NegativeInfinity;

        for (int i = 0; i < InputManager.EngineMaxPlayers; i++)
        {
            if (!InputManager.Players[i].IsActive) continue;

            minX = Math.Min(minX, players[i].Position.X);
            maxX = Math.Max(maxX, players[i].Position.X);
            minY = Math.Min(minY, players[i].Position.Y);
            maxY = Math.Max(maxY, players[i].Position.Y);
        }

        float dx = maxX - minX;
        float dy = maxY - minY;

        // Screen Padding.
        float padding = 64f;
        dx += padding * 2;
        dy += padding * 2;

        // Center of the player bounding box in world space.
        camera.Target = new Vector2(minX + (maxX - minX) / 2f, minY + (maxY - minY) / 2f);

        camera.Offset = new Vector2(viewport.Width / 2f, viewport.Height / 2f);

        // Calculate required zoom to fit screen bounds.
        float zoomX = viewport.Width / dx;
        float zoomY = viewport.Height / dy;
        float targetZoom = Math.Min(zoomX, zoomY);

        // Clamp Zoom.
        float minZoom = 0.5f;
        float maxZoom = 2.0f;
        camera.Zoom = Math.Clamp(targetZoom, minZoom, maxZoom);

        // Keep players on screen if the camera is fully zoomed out.
        float zoomEpsilon = 0.001f;
        if (camera.Zoom <= minZoom + zoomEpsilon)
        {
            float halfScreenWidth = (viewport.Width / 2f) / camera.Zoom;
            float halfScreenHeight = (viewport.Height / 2f) / camera.Zoom;

            float visibleMinX = camera.Target.X - halfScreenWidth;
            float visibleMaxX = camera.Target.X + halfScreenWidth - 32f;
            float visibleMinY = camera.Target.Y - halfScreenHeight;
            float visibleMaxY = camera.Target.Y + halfScreenHeight - 32f;

            // Clamp all active players within the visible bounds.
            for (int i = 0; i < InputManager.EngineMaxPlayers; i++)
            {
                if (!InputManager.Players[i].IsActive) continue;

                var player = players[i];

                player.Position.X = Math.Clamp(player.Position.X, visibleMinX, visibleMaxX);
                player.Position.Y = Math.Clamp(player.Position.Y, visibleMinY, visibleMaxY);
            }
        }

    }

    public override void Draw()
    {
        viewport.Begin();
        Raylib.ClearBackground(Palette.White);
        Raylib.BeginMode2D(camera);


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

        // Draw all players.
        for (int i = 0; i < InputManager.EngineMaxPlayers; i++)
        {
            // Don't draw anything for inactive players.
            if (!InputManager.Players[i].IsActive)
            {
                continue;
            }

            Raylib.DrawRectangle((int)players[i].Position.X, (int)players[i].Position.Y, TileSize, TileSize, InputManager.Players[i].GetColour());
        }


        Raylib.EndMode2D();

        // Draw Player Indicators.
        for (int i = 0; i < InputManager.EngineMaxPlayers; i++)
        {
            // Don't draw anything for inactive players.
            if (!InputManager.Players[i].IsActive)
            {
                continue;
            }

            Vector2 playerPos = Raylib.GetWorldToScreen2D(players[i].Position + new Vector2(TileSize / 2, 0), camera);

            ImmediateText.Draw($"P{i + 1}", playerPos, new TextSettings
            {
                FontSize = 10,
                Color = InputManager.Players[i].GetColour(),
                HorizontalAlignment = Alignment.Middle,
                VerticalAlignment = Alignment.End
            });
        }


        viewport.End();
        viewport.Draw();
    }

    private void OnPlayerJoin(int playerId)
    {
        // If this is the first player to join, return.
        if (InputManager.GetPlayerCount() <= 1) return;

        // Pick random player position.
        Vector2 spawnPosition = players.Where((player, index) => InputManager.Players[index].IsActive).First().Position;

        // Move player to new position.
        players[playerId].Position = spawnPosition;
    }
}