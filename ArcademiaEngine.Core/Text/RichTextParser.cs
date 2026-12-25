using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

using ArcademiaEngine.Core.Text.Modifiers;

namespace ArcademiaEngine.Core.Text;

/// <summary>
/// A parsed character. Arrays are shared by every character in the same run.
/// Effects are ordered outermost first, so inner tags override outer ones.
/// </summary>
public readonly record struct RichChar(char Character, TextEffect[] Effects, OutlineModifier[] Outlines);

/// <summary>
/// Parses BBCode such as [color=red]hi[/color]. Never throws on bad markup:
/// anything that isn't a known tag is shown as literal text.
/// </summary>
public static class RichTextParser
{
    private static readonly Dictionary<string, Type> Registry = new(StringComparer.OrdinalIgnoreCase);

    // [tag] [/tag] [tag=value] [tag a=1 b="two words"]
    private static readonly Regex Tag = new(
        @"\G\[(?<close>/)?(?<name>\w+)(?:=(?<value>""[^""]*""|[^\]\s]+))?" +
        @"(?:\s+(?<key>\w+)=(?<val>""[^""]*""|[^\]\s]+))*\s*\]",
        RegexOptions.Compiled);

    static RichTextParser()
    {
        foreach (var type in Assembly.GetExecutingAssembly().GetTypes())
        {
            if (type.IsAbstract || !typeof(TextEffect).IsAssignableFrom(type)) continue;

            var attr = type.GetCustomAttribute<TextTagAttribute>();
            if (attr != null) Registry[attr.TagName] = type;
        }
    }

    public static List<RichChar> Parse(string input)
    {
        var result = new List<RichChar>(input.Length);
        var open = new List<(string Name, TextEffect Effect)>();

        TextEffect[] effects = [];
        OutlineModifier[] outlines = [];

        for (int i = 0; i < input.Length; i++)
        {
            char c = input[i];

            if (c == '[')
            {
                Match m = Tag.Match(input, i);
                if (m.Success && TryApply(m, open, result, effects, outlines))
                {
                    effects = open.Select(o => o.Effect).ToArray();
                    outlines = effects.OfType<OutlineModifier>().ToArray();
                    i += m.Length - 1;
                    continue;
                }
            }

            if (c != '\r') result.Add(new RichChar(c, effects, outlines));
        }

        return result;
    }

    private static bool TryApply(Match m, List<(string Name, TextEffect Effect)> open,
        List<RichChar> result, TextEffect[] effects, OutlineModifier[] outlines)
    {
        string name = m.Groups["name"].Value;
        bool closing = m.Groups["close"].Success;

        // Escapes for literal brackets.
        if (!closing && name is "lb" or "rb")
        {
            result.Add(new RichChar(name == "lb" ? '[' : ']', effects, outlines));
            return true;
        }

        if (!Registry.TryGetValue(name, out Type? type)) return false;

        if (closing)
        {
            // Close the most recent tag with this name, even if tags are misnested.
            int index = open.FindLastIndex(o => o.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (index < 0) return false;
            open.RemoveAt(index);
            return true;
        }

        var effect = (TextEffect)Activator.CreateInstance(type)!;

        if (m.Groups["value"].Success) Set(effect, "Value", m.Groups["value"].Value);

        var keys = m.Groups["key"].Captures;
        var values = m.Groups["val"].Captures;
        for (int i = 0; i < keys.Count; i++) Set(effect, keys[i].Value, values[i].Value);

        open.Add((name, effect));
        return true;
    }

    private static void Set(object target, string property, string raw)
    {
        PropertyInfo? prop = target.GetType().GetProperty(
            property, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);

        if (prop == null || !prop.CanWrite)
        {
            Inspector.Error($"[TEXT] Parser could not find writable property {property}");
            return;
        }

        try
        {
            prop.SetValue(target, Convert.ChangeType(raw.Trim('"'), prop.PropertyType, CultureInfo.InvariantCulture));
        }
        catch (Exception e) when (e is FormatException or InvalidCastException or OverflowException)
        {
            Inspector.Error($"[TEXT] Invalid value {raw} for property {property}");
        }
    }
}