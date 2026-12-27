using System.Numerics;

using Raylib_cs;

namespace ArcademiaEngine.Core;

/// <summary>
/// Wrapper logic for Render Textures.
/// </summary>
public class Viewport : IDisposable
{
    bool isDisposed;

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

    /// <summary>
    /// The main viewport that the game renders to.
    /// </summary>
    /// <value></value>
    public static Viewport MainViewport { get; private set; }

    public Viewport(int width, int height)
    {
        RenderTexture = Raylib.LoadRenderTexture(width, height);
        Raylib.SetTextureFilter(RenderTexture.Texture, TextureFilter.Point);
        Raylib.SetTextureWrap(RenderTexture.Texture, TextureWrap.Clamp);

        Console.WriteLine($"Viewport created with dimensions: {width}x{height}");
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (isDisposed) return;

        if (disposing)
        {
            if (RenderTexture.Id != 0)
            {
                Raylib.UnloadRenderTexture(RenderTexture);
                RenderTexture = default;
            }
        }

        isDisposed = true;
    }

    ~Viewport()
    {
        Dispose(false);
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
        if (clear) Raylib.ClearBackground(Palette.Blank);

        Raylib.SetMouseScale(Raylib.GetScreenWidth() / Width, Raylib.GetScreenHeight() / Height);
    }

    /// <summary>
    /// Clear viewport contents.
    /// </summary>
    public void Clear()
    {
        Raylib.BeginTextureMode(RenderTexture);
        Raylib.ClearBackground(Palette.Blank);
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
    /// <param name="rotation">Rotation angle in degrees.</param>
    public void Draw(Rectangle? rec = null, Color? col = null, float rotation = 0)
    {
        Vector2 size = GetCurrentViewportSize();
        Rectangle dest = rec ?? new Rectangle(0, 0, size.X, size.Y);
        Color tint = col ?? Palette.White;

        // Calculate the center of the destination rectangle to use as the rotation origin
        Vector2 origin = new Vector2(dest.Width / 2f, dest.Height / 2f);

        dest.X += origin.X;
        dest.Y += origin.Y;

        Raylib.DrawTexturePro(
            RenderTexture.Texture,
            new Rectangle(0, 0, Width, -Height),
            dest,
            origin,
            rotation,
            tint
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

    public Viewport? GetParentViewport()
    {
        if (activeViewports.Count < 2) return null;
        if (activeViewports.Peek() != this) return null;
        return activeViewports.ElementAt(1);
    }

    public bool SizeEquals(Viewport other)
    {
        return Width == other.Width && Height == other.Height;
    }

    // == Main Viewport Functions

    public static void InitialiseMainViewport()
    {
        MainViewport = new Viewport(Raylib.GetScreenWidth(), Raylib.GetScreenHeight());
    }

    public static void UpdateMainViewport()
    {
        if (MainViewport == null) return;

        if (Engine.Fullscreen)
        {
            if (MainViewport.Width != Raylib.GetScreenWidth() | MainViewport.Height != Raylib.GetScreenHeight())
            {
                // If the game's window has changed size, update the main viewport.
                MainViewport = new Viewport(Raylib.GetScreenWidth(), Raylib.GetScreenHeight());
            }
        }
        else
        {
            if (MainViewport.Width != Engine.WindowedResolution.X | MainViewport.Height != Engine.WindowedResolution.Y)
            {
                // If the game's window has changed size, update the main viewport.
                MainViewport = new Viewport((int)Engine.WindowedResolution.X, (int)Engine.WindowedResolution.Y);
            }
        }
    }

}