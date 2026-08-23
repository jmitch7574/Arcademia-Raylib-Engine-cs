using System.Text.Json.Serialization;

namespace ArcademiaEngine.Core.Utils;

/// <summary>
/// Class that allows AOT Compilation to make use of JSON-Serializable Types.
/// Add additional Serializable Classes here
/// </summary>
[JsonSerializable(typeof(ActionMap))]
[JsonSourceGenerationOptions(WriteIndented = true, Converters = [typeof(JsonStringEnumConverter)])]
public partial class GameJsonContext : JsonSerializerContext
{

}