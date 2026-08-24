using System.Numerics;
using ArcademiaEngine.Core.Utils;
using DotTiled;
using Raylib_cs;

namespace ArcademiaEngine.Examples.TiledPlatformer;

public class Spring : Entity
{
    public const float DEFAULT_STRENGTH = 120.0f;

    private RectangleCollider Collider;
    private float Strength;

    float BounceTimer = 999;

    Texture2D SpringTex;

    public Spring(CollisionWorld world, DotTiled.Object tileObject) : base(world, tileObject)
    {
        Collider = new RectangleCollider(
            new Rectangle(tileObject.X, tileObject.Y, 8, 8),
            CollisionLayer.Spring,
            CollisionLayer.Player,
            world,
            this
        );
        Position = new Vector2(tileObject.X, tileObject.Y);

        Strength = tileObject.GetProperty<FloatProperty>("strength").Value;

        SpringTex = Raylib.LoadTexture(Resources.GetPath("engine/examples/TiledPlatformer/spring.png"));
    }

    ~Spring()
    {
        Raylib.UnloadTexture(SpringTex);
    }

    public override void Update()
    {
        float deltaTime = Raylib.GetFrameTime();
        HandleCollisions();
        BounceTimer += deltaTime;
    }

    public override void Draw()
    {
        float extraHeight = 0;

        if (BounceTimer < 1)
        {
            extraHeight = 4 * Easings.OutBounce(float.Clamp(BounceTimer * 2, 0, 1)) * 2;
        }
        else
        {
            extraHeight = 8 * (1 - Easings.OutBounce(float.Clamp(BounceTimer - 1, 0, 1)));
        }

        Raylib.DrawTexturePro(
            SpringTex,
            new Rectangle(0, 0, 8, 8),
            new Rectangle((int)Position.X, (int)Position.Y - (int)extraHeight, (int)Collider.Rect.Width, (int)Collider.Rect.Height + (int)extraHeight),
            Vector2.Zero,
            0,
            Color.White
        );
    }

    public void HandleCollisions()
    {
        List<RectangleCollider> players = Collider.GetWorld().GetCollidersInLayer(CollisionLayer.Player);

        foreach (var player in players)
        {
            CollisionInfo? hit = Collider.IsColliding(player);
            if (!hit.HasValue) continue;

            if (player.GetOwner(out Player p))
            {
                Inspector.Log($"[TILED] Spring Collision: Player Y: {p.Position.Y}, Spring Y: {Position.Y}");

                p.Velocity.Y = -Strength;
                p.TimeJumping = 999;
                BounceTimer = 0;
            }
        }
    }
}