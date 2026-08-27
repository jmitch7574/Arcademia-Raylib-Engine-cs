using System.Numerics;

using Raylib_cs;

namespace ArcademiaEngine.Core;

/// <summary>
/// Wrapper logic for Render Textures.
/// </summary>
public class Viewport
{
    /// <summary>
    /// The render texture that belongs to this viewport.
    /// </summary>
    /// <value></value>
    public RenderTexture2D RenderTexture { get; private set; }

    /// <summary>
    /// Viewport width.
    /// </summary>
    public int Width => RenderTexture.Texture.Width;

    /// <summary>
    /// Viewport height.
    /// </summary>
    public int Height => RenderTexture.Texture.Height;

    /// <summary>
    /// Global list of currently active viewports.
    /// </summary>
    protected static Stack<Viewport> activeViewports = [];

    public Viewport(int width, int height)
    {
        RenderTexture = Raylib.LoadRenderTexture(width, height);
    }

    ~Viewport()
    {
        // Ensure render texture is properly unloaded when viewport is discarded.
        Raylib.UnloadRenderTexture(RenderTexture);
    }

    /// <summary>
    /// Begin drawing within this viewport
    /// </summary>
    /// <param name="clear">Empty previous contents of viewport</param>
    /// <remarks>This does end the previously active viewport, and any camera modes active.</remarks>
    public void Begin(bool clear = true)
    {
        GameCamera.Pause();
        activeViewports.Push(this);
        Raylib.BeginTextureMode(RenderTexture);
        if (clear) Raylib.ClearBackground(Color.Blank);

        Raylib.SetMouseScale(Raylib.GetScreenWidth() / Width, Raylib.GetScreenHeight() / Height);
    }

    /// <summary>
    /// Clear viewport contents.
    /// </summary>
    public void Clear()
    {
        Raylib.BeginTextureMode(RenderTexture);
        Raylib.ClearBackground(Color.Blank);
        Raylib.EndTextureMode();
        Restore();
    }

    /// <summary>
    /// End the currently active viewport and restore the previously active one.
    /// </summary>
    public void End()
    {
        Raylib.EndTextureMode();

        if (activeViewports.Count > 0)
            activeViewports.Pop();

        Restore();
    }

    /// <summary>
    /// Draw the viewport to screen.
    /// </summary>
    /// <param name="rec">What position to draw to.</param>
    /// <param name="col">Viewport tint.</param>
    public void Draw(Rectangle? rec = null, Color? col = null)
    {
        Vector2 size = GetCurrentViewportSize();
        rec ??= new Rectangle(0, 0, size.X, size.Y);
        col ??= Color.White;

        Raylib.DrawTexturePro(
            RenderTexture.Texture,
            new Rectangle(0, 0, Width, -Height),
            (Rectangle)rec,
            new Vector2(0, 0),
            0,
            (Color)col
        );
    }

    /// <summary>
    /// Begin drawing to the newest viewport on the active stack.
    /// </summary>
    public static void Restore()
    {
        if (activeViewports.Count > 0)
            Raylib.BeginTextureMode(activeViewports.Peek().RenderTexture);

        GameCamera.Restore();
    }

    /// <summary>
    /// Returns the newest viewport on the active stack.
    /// </summary>
    public static Viewport GetCurrentViewport()
    {
        return activeViewports.Peek();
    }

    /// <summary>
    /// Returns the size of the newest viewport on the active stack. If the stack is empty then return raw screen size.
    /// </summary>
    /// <returns></returns>
    public static Vector2 GetCurrentViewportSize()
    {
        if (activeViewports.Count == 0) return new Vector2(Raylib.GetScreenWidth(), Raylib.GetScreenHeight());
        return new Vector2(activeViewports.Peek().Width, activeViewports.Peek().Height);
    }

    /// <summary>
    /// Divide a viewport into multiple sub rectangles.
    /// </summary>
    /// <param name="screens">How many screens to divide into</param>
    /// <returns>A list of Rectangles</returns>
    /// <remarks>This is used for splitscreen multiplayer applications.
    /// Divisions are equal in size but may leave empty space if there is an odd number of players.</remarks>
    public List<Rectangle> Divide(int screens)
    {
        int amountX = (int)Math.Ceiling(Math.Sqrt(screens));
        int amountY = (int)Math.Ceiling((float)screens / (float)amountX);

        float sizeX = Width / amountX;
        float sizeY = Height / amountY;

        List<Rectangle> rectangles = [];

        for (int i = 0; i < screens; i++)
        {
            int rowIdx = i % amountX;
            int colIdx = (int)Math.Floor((float)i / (float)amountX);

            rectangles.Add(new Rectangle(rowIdx * sizeX, colIdx * sizeY, sizeX, sizeY));
        }

        return rectangles;
    }
}