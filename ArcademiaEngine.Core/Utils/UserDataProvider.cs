public static class UserDataProvider
{
    private const string Author = "YOUR_NAME_HERE";
    private const string AppName = "ArcademiaEngine";

    private static readonly string FolderPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        Author,
        AppName);

    public static string CreatePath(string relativeFilePath)
    {
        string fullFilePath = Path.Combine(FolderPath, relativeFilePath);
        string? directoryPath = Path.GetDirectoryName(fullFilePath);

        if (!string.IsNullOrEmpty(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }

        return fullFilePath;
    }
}