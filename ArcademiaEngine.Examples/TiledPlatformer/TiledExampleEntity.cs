using System.Numerics;

namespace ArcademiaEngine.Examples.TiledPlatformer;

public abstract class Entity
{
    public Vector2 Position { get; protected set; }

    public Entity(CollisionWorld world, DotTiled.Object tileObject)
    {

    }

    public abstract void Update();
    public abstract void Draw();
}