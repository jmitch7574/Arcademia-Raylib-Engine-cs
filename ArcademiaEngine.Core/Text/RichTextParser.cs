using System.Globalization;
using System.Reflection;
using System.Xml;

namespace ArcademiaEngine.Core.Text;

/// <summary>
/// Represents a single character that has had TextEffects applied.
/// </summary>
public class RichChar
{
    /// <summary>
    /// The character to draw.
    /// </summary>
    public char Character;

    /// <summary>
    /// A set of TextEffects to apply to the character.
    /// </summary>
    public List<TextEffect> ActiveEffects;

    public RichChar(char character, IEnumerable<TextEffect> activeEffects)
    {
        Character = character;
        ActiveEffects = new List<TextEffect>(activeEffects);
    }
}

/// <summary>
/// A parser that turns an XML string into a list of Rich Characters.
/// </summary>
public static class RichTextParser
{
    /// <summary>
    /// A set of available TextEffects.
    /// </summary>
    private static readonly Dictionary<string, Type> TagTypeRegistry = new();

    /// <summary>
    /// Use reflection to compile the list of TextEffects.
    /// </summary>
    static RichTextParser()
    {
        foreach (var type in Assembly.GetExecutingAssembly().GetTypes())
        {
            if (typeof(TextEffect).IsAssignableFrom(type) && !type.IsAbstract)
            {
                var attr = type.GetCustomAttribute<TextTagAttribute>();
                if (attr != null)
                {
                    TagTypeRegistry[attr.TagName] = type;
                }
            }
        }
    }

    /// <summary>
    /// Takes an XML body and converts it into a series of rich characters.
    /// </summary>
    /// <param name="input">The XML string body</param>
    /// <returns></returns>
    public static List<RichChar> Parse(string input)
    {
        input = input.Replace("&", "&amp;");

        var result = new List<RichChar>(input.Length);
        var effectStack = new Stack<TextEffect>();

        // Don't require the XML string have a full body.
        var settings = new XmlReaderSettings
        {
            ConformanceLevel = ConformanceLevel.Fragment,
            CheckCharacters = false
        };

        // Initialise xml reader.
        using var xmlReader = XmlReader.Create(new System.IO.StringReader(input), settings);

        // Read the xml in a try statement in case parsing errors occur.
        try
        {
            while (xmlReader.Read())
            {
                // Read XML tokens.
                switch (xmlReader.NodeType)
                {
                    // When the current token is a text effect definition.
                    case XmlNodeType.Element:
                        // Read the tag name from the element.
                        string tagName = xmlReader.Name.ToLower();

                        // Check if the element is self-closing (<tag />) BEFORE moving through attributes
                        bool isEmpty = xmlReader.IsEmptyElement;

                        // Try to find the matching TextEffect from the tag name.
                        if (TagTypeRegistry.TryGetValue(tagName, out Type effectType))
                        {
                            // Create a new instance of the matched TextEffect.
                            var effect = (TextEffect)Activator.CreateInstance(effectType);

                            if (xmlReader.HasAttributes)
                            {
                                // Parse each individual attribute into TextEffect properties.
                                while (xmlReader.MoveToNextAttribute())
                                {
                                    string attrName = xmlReader.Name.Equals(tagName, StringComparison.OrdinalIgnoreCase)
                                        ? "Value"
                                        : xmlReader.Name;

                                    SetPropertyFromAttribute(effect, attrName, xmlReader.Value);
                                }
                                xmlReader.MoveToElement();
                            }

                            // Only push to the stack if it is NOT a self-closing/empty element
                            if (!isEmpty)
                            {
                                effectStack.Push(effect);
                            }
                        }
                        break;

                    // When the xml token is a piece of text to be rendered in game.
                    case XmlNodeType.Text:
                        // Attach the currently active stack directly to every character.
                        string text = xmlReader.Value;
                        for (int i = 0; i < text.Length; i++)
                        {
                            result.Add(new RichChar(text[i], effectStack));
                        }
                        break;

                    // When the xml token is the ending of a tag.
                    case XmlNodeType.EndElement:
                        // Remove the newest effect from the stack.
                        string closeTag = xmlReader.Name.ToLower();
                        if (TagTypeRegistry.ContainsKey(closeTag) && effectStack.Count > 0)
                        {
                            effectStack.Pop();
                        }
                        break;
                }
            }
        }
        catch (XmlException e)
        {
            // If there is an error during parsing, cleanly output the error to the inspector.
            Inspector.Error($"[TEXT] Parser encounted an error on {input}: {e}");
        }

        return result;
    }

    /// <summary>
    /// Tries to assign a string value to a TextEffects property.
    /// </summary>
    /// <param name="instance">The text effect.</param>
    /// <param name="propName">The name of the property to be assigned to.</param>
    /// <param name="propValue">The string value to be parsed.</param>
    private static void SetPropertyFromAttribute(object instance, string propName, string propValue)
    {
        // Get the target property from the text effect using the property name given.
        PropertyInfo? prop = instance.GetType().GetProperty(
            propName,
            BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);

        // If the property has been found and is writable.
        if (prop != null && prop.CanWrite)
        {
            try
            {
                // Convert string XML values to property types (float, int, bool, etc.).
                object convertedValue = Convert.ChangeType(propValue, prop.PropertyType, CultureInfo.InvariantCulture);
                prop.SetValue(instance, convertedValue);
            }
            catch
            {
                // If the parse fails then output error to the inspector.
                Inspector.Error($"[TEXT] Parser encounted invalid type assignment on value {propValue} to property {propName}");
            }
        }
        else
        {
            // If a writable property cannot be found then output error to the inspector.
            Inspector.Error($"[TEXT] Parser could not find writable property {propName}");
        }
    }
}