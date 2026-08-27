namespace ArcademiaEngine.Core.Text;

/// <summary>
/// Used to give a name to <see cref="TextEffect"/> that can be used in rich text.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class TextTagAttribute : Attribute
{
    public string TagName { get; }

    public TextTagAttribute(string tagName)
    {
        TagName = tagName.ToLower();
    }
}

/// <summary>
/// Represents an effect which can modify properties of text.
/// </summary>
public abstract class TextEffect
{
    public abstract void Modify(ref CharFX fx);
}