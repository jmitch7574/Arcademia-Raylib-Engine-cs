using System.Runtime.CompilerServices;

namespace ArcademiaEngine.Core;

/// <summary>
/// A class for managing the Resources folder.
/// </summary>
public class Resources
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
}