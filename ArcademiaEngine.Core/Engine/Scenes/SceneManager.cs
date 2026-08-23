using System.Reflection;

public static class SceneManager
{
    static Scene currentScene;
    static Scene? nextScene;

    public static Dictionary<string, Type> SceneMap { get; private set; } = new Dictionary<string, Type>();


    public static void Update()
    {
        if (Inspector.Initialised && Inspector.ShouldPauseGame) return;
        currentScene.SceneUpdate();
    }

    public static void Draw()
    {
        currentScene.Draw();
    }

    public static void SetScene(Scene scene)
    {
        nextScene = scene;
    }

    public static void SwapScene()
    {
        if (nextScene != null)
        {
            currentScene = nextScene;
            nextScene = null;
        }
    }

    public static Scene GetScene()
    {
        return currentScene;
    }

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