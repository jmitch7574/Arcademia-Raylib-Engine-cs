using System.Numerics;

using ArcademiaEngine.Core;

using DotTiled;

using Raylib_cs;

namespace ArcademiaEngine.Examples.TiledPlatformer;

/// <summary>
/// Entity which represents a level goal that must first be opened by a <see cref="Key"/>.
/// </summary>
public class Door : Entity
{
    /// <summary>
    /// Door collider
    /// </summary>
    private readonly RectangleCollider collider;

    /// <summary>
    /// Texture for when the door is closed.
    /// </summary>
    private Texture2D doorClosedTex;

    /// <summary>
    /// Texture for when the door is open.
    /// </summary>
    private Texture2D doorOpenTex;

    /// <summary>
    /// The Door-Key ID read from the TMX map.
    /// </summary>
    public int DoorID;

    /// <summary>
    /// Has this door been opened by a key being collected.
    /// </summary>
    public bool Open = false;

    public Door(CollisionWorld world, DotTiled.Object tileObject)
    {
        collider = new RectangleCollider(
            new Rectangle(tileObject.X, tileObject.Y, 16, 16),
            CollisionLayer.Door,
            CollisionLayer.Player,
            world,
            this
        );
        Position = new Vector2(tileObject.X, tileObject.Y);
        DoorID = tileObject.GetProperty<IntProperty>("id").Value;

        doorClosedTex = Raylib.LoadTexture(Resources.GetPath("engine/examples/TiledPlatformer/door-closed.png"));
        doorOpenTex = Raylib.LoadTexture(Resources.GetPath("engine/examples/TiledPlatformer/door-open.png"));
    }

    ~Door()
    {
        Raylib.UnloadTexture(doorClosedTex);
        Raylib.UnloadTexture(doorOpenTex);
    }

    public override void Update()
    {
        float deltaTime = Raylib.GetFrameTime();
        HandleCollisions();
    }

    public override void Draw()
    {
        Raylib.DrawTexturePro(
            Open ? doorOpenTex : doorClosedTex,
            new Rectangle(0, 0, 16, 16),
            new Rectangle((int)Position.X, (int)Position.Y, (int)collider.Rect.Width, (int)collider.Rect.Height),
            Vector2.Zero,
            0,
            Color.White
        );
    }

    public void HandleCollisions()
    {
        // Collect entities in player layer.
        List<RectangleCollider> players = collider.World.GetCollidersInLayer(CollisionLayer.Player);

        foreach (var player in players)
        {
            // Check collision with each player.
            CollisionInfo? hit = collider.IsColliding(player);
            if (!hit.HasValue) continue;

            if (player.GetOwner(out Player p))
            {
                // Set the player as beaten the level and give it the doors position for the ending animation.
                if (Open)
                {
                    p.BeatenLevel = true;
                    p.TargetDoorPosition = Position + new Vector2(8, 8);
                }
            }
        }
    }
}