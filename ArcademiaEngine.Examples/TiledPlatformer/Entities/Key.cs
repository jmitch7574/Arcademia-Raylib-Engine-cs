using System.Numerics;

using ArcademiaEngine.Core;

using DotTiled;

using Raylib_cs;

namespace ArcademiaEngine.Examples.TiledPlatformer;

/// <summary>
/// Entity which can be collected by the player to unlock the level exit.
/// </summary>
public class Key : Entity
{
    /// <summary>
    /// The key's collider
    /// </summary>
    private readonly RectangleCollider collider;

    /// <summary>
    /// The Door-Key ID read from the TMX map.
    /// </summary>
    public int DoorID;

    /// <summary>
    /// A list of doors with the same DoorID as this key that will be opened when this key is collected.
    /// </summary>
    public List<Door> Doors = [];

    /// <summary>
    /// Has this key been collected.
    /// </summary>
    bool collected;

    /// <summary>
    /// Key Texture.
    /// </summary>
    Texture2D keyTex;

    public Key(CollisionWorld world, DotTiled.Object tileObject)
    {
        collider = new RectangleCollider(
            new Rectangle(tileObject.X, tileObject.Y, 8, 8),
            CollisionLayer.Key,
            CollisionLayer.Player,
            world,
            this
        );
        Position = new Vector2(tileObject.X, tileObject.Y);

        DoorID = tileObject.GetProperty<IntProperty>("id").Value;

        keyTex = Raylib.LoadTexture(Resources.GetPath("engine/examples/TiledPlatformer/key.png"));
    }

    ~Key()
    {
        Raylib.UnloadTexture(keyTex);
    }

    public override void Update()
    {
        float deltaTime = Raylib.GetFrameTime();
        HandleCollisions();
    }

    public override void Draw()
    {
        if (collected) return;
        Raylib.DrawTexturePro(
            keyTex,
            new Rectangle(0, 0, 8, 8),
            new Rectangle((int)Position.X, (int)Position.Y, (int)collider.Rect.Width, (int)collider.Rect.Height),
            Vector2.Zero,
            0,
            Color.White
        );
    }

    /// <summary>
    /// Check to see if this key has collided with a player.
    /// </summary>
    public void HandleCollisions()
    {
        // Collect all entities in player layer.
        List<RectangleCollider> players = collider.World.GetCollidersInLayer(CollisionLayer.Player);

        foreach (var player in players)
        {
            // Check collision with each player.
            CollisionInfo? hit = collider.IsColliding(player);
            if (!hit.HasValue) continue;

            if (player.GetOwner(out Player p))
            {
                // Set this key as collected and open all connected doors.
                collected = true;
                foreach (Door door in Doors)
                {
                    door.Open = true;
                }
            }
        }
    }
}