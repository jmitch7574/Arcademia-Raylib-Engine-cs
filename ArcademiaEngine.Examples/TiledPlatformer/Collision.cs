using System.Numerics;
using Raylib_cs;

namespace ArcademiaEngine.Examples.TiledPlatformer;

[Flags]
public enum CollisionLayer : ulong
{
    None = 0,
    Player = 1,
    Ground = 1 << 1,
    OneWayPlatform = 1 << 2,
    Spring = 1 << 3,
    Coin = 1 << 4,
    Key = 1 << 5,
    Door = 1 << 6
}

public struct CollisionInfo
{
    public float OverlapX;
    public float OverlapY;
    public bool IsLeft;
    public bool IsTop;
    public RectangleCollider Other;

    public CollisionInfo(float overlapX, float overlapY, bool isLeft, bool isTop, RectangleCollider other)
    {
        OverlapX = overlapX;
        OverlapY = overlapY;
        IsLeft = isLeft;
        IsTop = isTop;
        Other = other;
    }

    public CollisionInfo? Redo(RectangleCollider self)
    {
        return self.IsColliding(Other);
    }
}

public class CollisionWorld
{
    private readonly List<RectangleCollider> colliders = new List<RectangleCollider>();

    public List<RectangleCollider> GetAllColliders()
    {
        return colliders;
    }

    public List<RectangleCollider> GetCollidersInLayer(CollisionLayer layer)
    {
        List<RectangleCollider> matchedColliders = new List<RectangleCollider>();

        foreach (var collider in colliders)
        {
            if (collider.GetLayer() == layer)
            {
                matchedColliders.Add(collider);
            }
        }

        return matchedColliders;
    }

    public void RegisterCollider(RectangleCollider col)
    {
        colliders.Add(col);
    }

    public void RemoveCollider(RectangleCollider col)
    {
        colliders.Remove(col);
    }

    public void DebugDrawColliders()
    {
        foreach (var collider in colliders)
        {
            Raylib.DrawRectangleLines(
                (int)collider.Rect.X,
                (int)collider.Rect.Y,
                (int)collider.Rect.Width,
                (int)collider.Rect.Height,
                Color.Red
            );
        }
    }

    public void Update()
    {

    }
}

public class RectangleCollider
{
    public Rectangle Rect;
    public CollisionLayer Layer { get; private set; }
    public CollisionLayer Mask { get; private set; }
    public CollisionWorld World { get; private set; }
    public object? Owner { get; private set; }

    public RectangleCollider(Rectangle rect, CollisionLayer layer, CollisionLayer mask, CollisionWorld world, object? owner = null)
    {
        Rect = rect;
        Layer = layer;
        Mask = mask;
        World = world;
        Owner = owner;

        World.RegisterCollider(this);
    }

    public CollisionLayer GetLayer() => Layer;
    public CollisionWorld GetWorld() => World;


    public CollisionInfo? IsColliding(RectangleCollider other)
    {
        Rectangle a = Rect;
        Rectangle b = other.Rect;

        float overlapX = Math.Min(a.X + a.Width, b.X + b.Width) - Math.Max(a.X, b.X);
        float overlapY = Math.Min(a.Y + a.Height, b.Y + b.Height) - Math.Max(a.Y, b.Y);

        if (overlapX <= 0 || overlapY <= 0)
        {
            return null; // No overlap
        }

        return new CollisionInfo(overlapX, overlapY, a.X < b.X, a.Y < b.Y, other);
    }

    public bool GetOwner<T>(out T owner)
    {
        owner = default;

        if (Owner == null) return false;

        if (Owner is T casted)
        {
            owner = casted;
            return true;
        }

        return false;
    }
}