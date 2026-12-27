using System.Numerics;
using System.Runtime.CompilerServices;

using ArcademiaEngine.Core;
using ArcademiaEngine.Core.Text;

using Raylib_cs;

public class Toast
{
    /// <summary>
    /// How long this toast has been alive.
    /// </summary>
    /// <value></value>
    public float Lifetime { get; private set; }

    /// <summary>
    /// The maximum lifetime for a toast.
    /// </summary>
    public const float MaxLife = 5.0f;

    /// <summary>
    /// The height in pixels of the toast.
    /// </summary>
    public const float ToastHeight = 96;

    /// <summary>
    /// The width in pixels of the toast.
    /// </summary>
    public const float ToastWidth = 560;

    public TextSettings TitleTextSettings = new TextSettings
    {
        FontSize = 30,
        Color = Palette.White,
        HorizontalAlignment = Alignment.Start,
        VerticalAlignment = Alignment.Start
    };

    public TextSettings SubtitleTextSettings = new TextSettings
    {
        FontSize = 20,
        Color = Palette.White,
        HorizontalAlignment = Alignment.Start,
        VerticalAlignment = Alignment.Start
    };

    /// <summary>
    /// The main text of the toast.
    /// </summary>
    string TitleText { get; set; }

    /// <summary>
    /// Description of the toast.
    /// </summary>
    /// <value></value>
    string SubText { get; set; }

    /// <summary>
    /// The toast icon.
    /// </summary>
    /// <value></value>
    Texture2D ToastIcon { get; set; }

    /// <summary>
    /// The current position of the toast.
    /// </summary>
    Vector2 position;

    /// <summary>
    /// The index of the toast which decides what Y position the  toast appears at.
    /// </summary>
    public int Index
    {
        get; set
        {
            field = value;
            position.Y = ToastHeight * value;
        }
    }

    public Toast(string title, string description, string iconPath)
    {
        TitleText = title;
        SubText = description;
        ToastIcon = Raylib.LoadTexture(Resources.GetPath($"icons/{iconPath}.png"));

        Update();
    }

    public void Update()
    {
        Lifetime += Time.DeltaTime;

        if (Lifetime < 1)
        {
            position.X = float.Lerp(-ToastWidth, 0, Easings.InOutCubic(Lifetime));
        }
        else if (Lifetime > 4)
        {
            position.X = float.Lerp(0, -ToastWidth, Easings.InOutCubic(Lifetime - 4));
        }
        else
        {
            position.X = 0;
        }
    }

    public void Draw()
    {
        Raylib.DrawRectangleRec(new(position.X, position.Y, ToastWidth, ToastHeight), Palette.Raylib.RayWhite);
        Raylib.DrawRectangleLinesEx(new(position.X, position.Y, ToastWidth, ToastHeight), 2, Palette.Black);
        ImmediateText.Draw(TitleText, new Vector2(position.X + 90, position.Y + 16), TitleTextSettings, Palette.Black);
        ImmediateText.Draw(SubText, new Vector2(position.X + 90, position.Y + 54), SubtitleTextSettings, Palette.Black);
        Raylib.DrawTexturePro(ToastIcon, new Rectangle(0, 0, ToastIcon.Width, ToastIcon.Height), new Rectangle(position.X + 16, position.Y + 16, 64, 64), Vector2.Zero, 0, Palette.White);
    }
}

public static class ToastManager
{
    static List<Toast> Toasts = [];

    public static void AddToast(Toast toast)
    {
        int nextIndex = -1;

        bool checking = true;

        while (checking)
        {
            nextIndex++;

            if (!Toasts.Any(t => t.Index == nextIndex)) break;
        }

        toast.Index = nextIndex;
        Toasts.Add(toast);
    }

    public static void Update()
    {
        for (int i = Toasts.Count - 1; i >= 0; i--)
        {
            Toast t = Toasts[i];

            t.Update();

            if (t.Lifetime > Toast.MaxLife)
            {
                Toasts.Remove(t);
            }
        }
    }

    public static void Draw()
    {
        Toasts.ForEach(t => t.Draw());
    }
}