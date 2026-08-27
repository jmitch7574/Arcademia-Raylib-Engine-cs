using System.Numerics;

namespace ArcademiaEngine.Examples.TiledPlatformer;

/// <summary>
/// Abstract class which represents an Entity as an Updatable or Drawable object with a position.
/// </summary>
public abstract class Entity()
{
    public Vector2 Position { get; protected set; }

    public abstract void Update();
    public abstract void Draw();
}