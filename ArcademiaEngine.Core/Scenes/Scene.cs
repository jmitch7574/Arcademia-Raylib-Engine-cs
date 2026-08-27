using Raylib_cs;

namespace ArcademiaEngine.Core;

/// <summary>
/// A container for game objects and logic needed for a specific part of your game.
/// </summary>
public abstract class Scene
{
    /// <summary>
    /// Name of the scene
    /// </summary>
    public string Name { get; protected set; }

    /// <summary>
    /// Is the scene paused.
    /// </summary>
    public bool IsPaused { get; set; }

    /// <summary>
    /// How long has the scene been alive.
    /// </summary>
    public float Lifetime { get; protected set; }

    protected Scene(string name)
    {
        Name = name;
    }

    /// <summary>
    /// Trigger the scene's update
    /// </summary>
    public virtual void SceneUpdate()
    {
        Lifetime += Raylib.GetFrameTime();
        if (IsPaused) return;
        Update();
    }

    /// <summary>
    /// Custom per-scene logic.
    /// </summary>
    protected abstract void Update();

    /// <summary>
    /// Draw scene.
    /// </summary>
    public abstract void Draw();
}