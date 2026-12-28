using System.Runtime.CompilerServices;

namespace ArcademiaEngine.Core;

/// <summary>
/// A class for managing the Resources folder.
/// </summary>
public static class Resources
{
    /// <summary>
    /// Get path for the Resources folder.
    /// </summary>
    /// <returns></returns>
    public static string GetResourcePath()
    {
        // WebAssembly MUST always use AppContext.BaseDirectory, even in DEBUG mode.
        if (OperatingSystem.IsBrowser())
        {
            return Path.Combine(AppContext.BaseDirectory, "Resources");
        }

#if DEBUG
        // Debug builds use the base Resources directory at the project root.
        // This prevents the manual need to copy back files you edit, such as levels.

        string sourceDir = Path.GetDirectoryName(GetSourceFilePath()) ?? "";
        string resourcesPath = Path.GetFullPath(Path.Combine(sourceDir, "..", "..", "Resources"));

        return Path.GetFullPath(resourcesPath);
#endif

        // Release builds use the Resources folder in the current build folder.
        return Path.Combine(AppContext.BaseDirectory, "Resources");
    }

    /// <summary>
    /// Get the full file path of a relative file.
    /// </summary>
    /// <param name="file">The relative file path.</param>
    public static string GetPath(string file)
    {
        return Path.Combine(GetResourcePath(), file);
    }

#if DEBUG
    private static string GetSourceFilePath([CallerFilePath] string path = "") => path;
#endif

    // Copies of Raylib's Loader functions that use the Resource folder by default.
    // e.g. Raylib.LoadTexture(Resources.GetPath("texture.png")); -> Resources.LoadTexture("texture.png");
    // This list should be updated as more loaded types become required.
    // Returned resources are still required to be unloaded. Ideally in SceneEnd();

    public static Raylib_cs.Texture2D LoadTexture(string path) => Raylib.LoadTexture(GetPath(path));
    public static Raylib_cs.Font LoadFont(string path, int fontSize) => Raylib.LoadFontEx(GetPath(path), fontSize, null, 0);
    public static Raylib_cs.Music LoadMusic(string path) => Raylib.LoadMusicStream(GetPath(path));
    public static Raylib_cs.Sound LoadSound(string path) => Raylib.LoadSound(GetPath(path));

    /// <summary>
    /// Custom Shader loader that allows shaders to be split between web (GLSL 100) and desktop (GLSL 330) shaders and loads the correct type for the build.
    /// </summary>
    /// <remarks>All shaders must be placed in Resources/shaders/web and Resources/shaders/desktop.</remarks>
    /// <example>Resources.LoadShader("", "blur.fs") will load Resources/shaders/desktop/blur.fs on Desktop, and Resources/shaders/web/blur.fs on web.</example>
    /// <param name="vsFileName">Vertex shader path.</param>
    /// <param name="fsFileName">Fragment shader path.</param>
    public static Raylib_cs.Shader LoadShader(string? vsFileName, string? fsFileName)
    {
        string folder = Path.Combine("shaders", Engine.IsWeb() ? "web" : "desktop");

        if (!string.IsNullOrEmpty(vsFileName)) vsFileName = GetPath(Path.Combine(folder, vsFileName));
        if (!string.IsNullOrEmpty(fsFileName)) fsFileName = GetPath(Path.Combine(folder, fsFileName));

        return Raylib.LoadShader(vsFileName, fsFileName);
    }
}