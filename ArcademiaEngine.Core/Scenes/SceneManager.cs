using System.Reflection;

namespace ArcademiaEngine.Core;

/// <summary>
/// Global script which manages scenes and transitions.
/// </summary>
public static class SceneManager
{
    /// <summary>
    /// The currently active scene.
    /// </summary>
    /// <returns></returns>
    static Scene currentScene;

    /// <summary>
    /// Holds the next scene once a scene swap is requested.
    /// </summary>
    static Scene? nextScene;

    public static bool SwappingScene => nextScene != null;

    /// <summary>
    /// Holds a collection of every class that inherits from Scene.
    /// </summary>
    /// <typeparam name="string">The string name of the scene.</typeparam>
    /// <typeparam name="Type">Scene reference type.</typeparam>
    public static SortedDictionary<string, Type> SceneMap { get; private set; } = [];

    /// <summary>
    /// Update the current scene.
    /// </summary>
    public static void Update()
    {
        if (Inspector.Active && Inspector.ShouldPauseGame) return;

        Profiler.Start("Scene Update");
        currentScene?.SceneUpdate();
        Profiler.End("Scene Update");
    }

    /// <summary>
    /// Draw the current Scene.
    /// </summary>
    public static void Draw()
    {
        currentScene?.Draw();
    }

    /// <summary>
    /// Queue a scene to be swapped to next frame.
    /// </summary>
    /// <param name="scene"></param>
    public static void SetScene(Scene scene)
    {
        Transition.Begin(() =>
        {
            nextScene = scene;
        }, 1f);
    }

    public static void SetSceneForce(Scene scene)
    {
        currentScene?.SceneEnd();
        currentScene = scene;
        currentScene.SceneStart();
    }

    /// <summary>
    /// If a new scene is queued, intialise the swap.
    /// </summary>
    public static void SwapScene()
    {
        if (nextScene != null)
        {
            currentScene?.SceneEnd();
            currentScene = nextScene;
            currentScene.SceneStart();
            nextScene = null;
        }
    }

    public static Scene GetScene()
    {
        return currentScene;
    }

    /// <summary>
    /// Load all classes from an assembly that inherit from scene into our scene map.
    /// </summary>
    /// <param name="assembly"></param>
    public static void LoadAssemblyIntoSceneMap(Assembly assembly)
    {
        var sceneTypes = assembly.GetTypes()
                .Where(m => m.IsClass && !m.IsAbstract && m.IsSubclassOf(typeof(Scene)));

        foreach (Type type in sceneTypes)
        {
            SceneMap.Add(type.ToString(), type); // or type.Name
        }
    }
}