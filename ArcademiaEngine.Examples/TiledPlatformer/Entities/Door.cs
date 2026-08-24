using System.Numerics;
using ArcademiaEngine.Core.Utils;
using DotTiled;
using Raylib_cs;

namespace ArcademiaEngine.Examples.TiledPlatformer;

public class Door : Entity
{
    private RectangleCollider Collider;

    Texture2D DoorClosedTex;
    Texture2D DoorOpenTex;

    public int DoorID;
    public bool Open = false;

    public Door(CollisionWorld world, DotTiled.Object tileObject) : base(world, tileObject)
    {
        Collider = new RectangleCollider(
            new Rectangle(tileObject.X, tileObject.Y, 16, 16),
            CollisionLayer.Door,
            CollisionLayer.Player,
            world,
            this
        );
        Position = new Vector2(tileObject.X, tileObject.Y);
        DoorID = tileObject.GetProperty<IntProperty>("id").Value;

        DoorClosedTex = Raylib.LoadTexture(Resources.GetPath("engine/examples/TiledPlatformer/door-closed.png"));
        DoorOpenTex = Raylib.LoadTexture(Resources.GetPath("engine/examples/TiledPlatformer/door-open.png"));
    }

    ~Door()
    {
        Raylib.UnloadTexture(DoorClosedTex);
        Raylib.UnloadTexture(DoorOpenTex);
    }

    public override void Update()
    {
        float deltaTime = Raylib.GetFrameTime();
        HandleCollisions();
    }

    public override void Draw()
    {
        Raylib.DrawTexturePro(
            Open ? DoorOpenTex : DoorClosedTex,
            new Rectangle(0, 0, 16, 16),
            new Rectangle((int)Position.X, (int)Position.Y, (int)Collider.Rect.Width, (int)Collider.Rect.Height),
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
                if (Open)
                {
                    p.BeatenLevel = true;
                    p.TargetDoorPosition = Position + new Vector2(8, 8);
                }
            }
        }
    }
}