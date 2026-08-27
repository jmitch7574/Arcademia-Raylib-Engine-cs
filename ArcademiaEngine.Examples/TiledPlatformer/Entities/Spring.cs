using System.Numerics;

using ArcademiaEngine.Core;

using DotTiled;

using Raylib_cs;

namespace ArcademiaEngine.Examples.TiledPlatformer;

/// <summary>
/// Static entity which bouncnes the player upwards when contact is made.
/// </summary>
public class Spring : Entity
{
    /// <summary>
    /// Backup value in case the Tiled object does not contain a strength property.
    /// </summary>
    public const float DefaultStrength = 120.0f;

    /// <summary>
    /// Spring Collider.
    /// </summary>
    private readonly RectangleCollider collider;

    /// <summary>
    /// The upwards velocity of the Player after the collision occurs.
    /// </summary>
    private readonly float strength;

    /// <summary>
    /// Time since bounce last occured.
    /// </summary>
    float bounceTimer = 999;

    /// <summary>
    /// Spring Sprite.
    /// </summary>
    Texture2D springTex;

    public Spring(CollisionWorld world, DotTiled.Object tileObject)
    {
        collider = new RectangleCollider(
            new Rectangle(tileObject.X, tileObject.Y, 8, 8),
            CollisionLayer.Spring,
            CollisionLayer.Player,
            world,
            this
        );
        Position = new Vector2(tileObject.X, tileObject.Y);

        strength = tileObject.GetProperty<FloatProperty>("strength").Value;

        springTex = Raylib.LoadTexture(Resources.GetPath("engine/examples/TiledPlatformer/spring.png"));
    }

    ~Spring()
    {
        Raylib.UnloadTexture(springTex);
    }

    public override void Update()
    {
        float deltaTime = Raylib.GetFrameTime();
        HandleCollisions();
        bounceTimer += deltaTime;
    }

    public override void Draw()
    {
        float extraHeight = 0;

        if (bounceTimer < 1)
        {
            extraHeight = 4 * Easings.OutBounce(float.Clamp(bounceTimer * 2, 0, 1)) * 2;
        }
        else
        {
            extraHeight = 8 * (1 - Easings.OutBounce(float.Clamp(bounceTimer - 1, 0, 1)));
        }

        Raylib.DrawTexturePro(
            springTex,
            new Rectangle(0, 0, 8, 8),
            new Rectangle((int)Position.X, (int)Position.Y - (int)extraHeight, (int)collider.Rect.Width, (int)collider.Rect.Height + (int)extraHeight),
            Vector2.Zero,
            0,
            Color.White
        );
    }

    public void HandleCollisions()
    {
        // Get all players.
        List<RectangleCollider> players = collider.World.GetCollidersInLayer(CollisionLayer.Player);

        foreach (var player in players)
        {
            // If the player is colliding.
            CollisionInfo? hit = collider.IsColliding(player);
            if (!hit.HasValue) continue;

            // Get the player object.
            if (player.GetOwner(out Player p))
            {
                // Apply velocity.
                p.Velocity.Y = -strength;
                p.TimeJumping = 999;
                bounceTimer = 0;
            }
        }
    }
}