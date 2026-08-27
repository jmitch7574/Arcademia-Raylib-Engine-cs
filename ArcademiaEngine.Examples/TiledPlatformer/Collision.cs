using Raylib_cs;

namespace ArcademiaEngine.Examples.TiledPlatformer;

/// <summary>
/// Layer definitions which allow for collision masking and selection with a specific purpose.
/// </summary>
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

/// <summary>
/// Holds information on collisions that can be used for resolution.
/// </summary>
public struct CollisionInfo
{
    /// <summary>
    /// How many pixels are overlapping between both objects on the horizontal axis (absolute value).
    /// </summary>
    public float OverlapX;

    /// <summary>
    /// How many pixels are overlapping between both objects on the vertical axis (absolute value).
    /// </summary>
    public float OverlapY;

    /// <summary>
    /// Is the collider that initiated this collision to the left of the other collider.
    /// </summary>
    public bool IsLeft;

    /// <summary>
    /// Is the collider that initiated this collision above the other collider.
    /// </summary>
    public bool IsTop;

    /// <summary>
    /// Reference to the other affected collider.
    /// </summary>
    public RectangleCollider Other;

    public CollisionInfo(float overlapX, float overlapY, bool isLeft, bool isTop, RectangleCollider other)
    {
        OverlapX = overlapX;
        OverlapY = overlapY;
        IsLeft = isLeft;
        IsTop = isTop;
        Other = other;
    }

    /// <summary>
    /// A quick method to re-evaluate a collision against as separate object, or perform it again with a new one.
    /// </summary>
    /// <param name="self"></param>
    /// <returns></returns>
    public CollisionInfo? Redo(RectangleCollider self)
    {
        return self.IsColliding(Other);
    }
}

/// <summary>
/// Contains and handles a collection of colliders which can interact with each other.
/// </summary>
public class CollisionWorld
{
    /// <summary>
    /// The colliders present in this world.
    /// </summary>
    private readonly List<RectangleCollider> colliders = [];

    /// <summary>
    /// Getter for the world's colliders.
    /// </summary>
    /// <returns></returns>
    public List<RectangleCollider> GetAllColliders()
    {
        return colliders;
    }

    /// <summary>
    /// Return all layers that match a given collision mask
    /// </summary>
    /// <param name="layerMask"></param>
    /// <returns></returns>
    public List<RectangleCollider> GetCollidersInLayer(CollisionLayer layerMask) => [.. colliders.Where(col => layerMask.HasFlag(col.Layer))];

    /// <summary>
    /// Assign a collider to this world.
    /// </summary>
    /// <param name="col"></param>
    public void RegisterCollider(RectangleCollider col)
    {
        colliders.Add(col);
    }

    /// <summary>
    /// Remove a collider from this world.
    /// </summary>
    /// <param name="col"></param>
    public void RemoveCollider(RectangleCollider col)
    {
        colliders.Remove(col);
    }

    /// <summary>
    /// Debug draw all colliders within this world.
    /// </summary>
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
}

/// <summary>
/// An Axis-Aligned Bounding Box (AABB) Collider.
/// </summary>
public class RectangleCollider
{
    /// <summary>
    /// The bounding box position and size.
    /// </summary>
    public Rectangle Rect;

    /// <summary>
    /// Which layers this collider belong to.
    /// </summary>
    public CollisionLayer Layer { get; private set; }

    /// <summary>
    /// Which layers this collider can sense.
    /// </summary>
    public CollisionLayer Mask { get; private set; }

    /// <summary>
    /// The parent world of this collider.
    /// </summary>
    public CollisionWorld World { get; private set; }

    /// <summary>
    /// A reference to the object that owns this collider (entity, etc.).
    /// </summary>
    /// <value></value>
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

    /// <summary>
    /// Check if this collider is colliding with another
    /// </summary>
    /// <param name="other">The collider to query collision with.</param>
    /// <returns>If a collision is found, return its info. Returns null othewise.</returns>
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

    /// <summary>
    /// Returns the <see cref="Owner"/> of this collider.
    /// </summary>
    /// <param name="owner">The value of the owner of type <see cref="T"/> if the cast is successful.</param>
    /// <typeparam name="T">The type of the owner.</typeparam>
    /// <returns>True if the owner exists and is of type <see cref="T"/>. False otherwise.</returns>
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