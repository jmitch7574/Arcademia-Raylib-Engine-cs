using System.Numerics;
using ArcademiaEngine.Core.Utils;
using DotTiled;
using Raylib_cs;

namespace ArcademiaEngine.Examples.TiledPlatformer;

public class Key : Entity
{
    private RectangleCollider Collider;

    public int DoorID;
    public List<Door> Doors = [];

    bool Collected;

    Texture2D KeyTex;

    public Key(CollisionWorld world, DotTiled.Object tileObject) : base(world, tileObject)
    {
        Collider = new RectangleCollider(
            new Rectangle(tileObject.X, tileObject.Y, 8, 8),
            CollisionLayer.Key,
            CollisionLayer.Player,
            world,
            this
        );
        Position = new Vector2(tileObject.X, tileObject.Y);

        DoorID = tileObject.GetProperty<IntProperty>("id").Value;

        KeyTex = Raylib.LoadTexture(Resources.GetPath("engine/examples/TiledPlatformer/key.png"));
    }

    ~Key()
    {
        Raylib.UnloadTexture(KeyTex);
    }

    public override void Update()
    {
        float deltaTime = Raylib.GetFrameTime();
        HandleCollisions();
    }

    public override void Draw()
    {
        if (Collected) return;
        Raylib.DrawTexturePro(
            KeyTex,
            new Rectangle(0, 0, 8, 8),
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
                Collected = true;
                foreach (Door door in Doors)
                {
                    door.Open = true;
                }
            }
        }
    }
}