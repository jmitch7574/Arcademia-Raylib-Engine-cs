using Raylib_cs;

namespace ArcademiaEngine.Core;

/// <summary>
/// Animated Raylib Logo. Useful for splash screens.
/// 
/// Adapted from https://www.raylib.com/examples/shapes/loader.html?name=shapes_logo_raylib_anim
/// </summary>
public class RaylibLogo : Scene
{
    /// <summary>
    /// Scene Viewport.
    /// </summary>
    private readonly Viewport viewport = new(640, 360);

    /// <summary>
    /// Color of the scene background.
    /// </summary>
    private Color backgroundColor = Color.Black;

    /// <summary>
    /// Color of the raylib logo.
    /// </summary>
    private Color foregroundColor = Color.White;

    /// <summary>
    /// Start X position of the raylib logo.
    /// </summary>
    private readonly int logoPositionX;

    /// <summary>
    /// Start Y position of the raylib logo.
    /// </summary>
    private readonly int logoPositionY;

    /// <summary>
    /// How long the animation has been running.
    /// </summary>
    private float timer = 0;

    /// <summary>
    /// How many letters of "Raylib" should be drawn in the logo.
    /// </summary>
    private int letterCount = 0;

    /// <summary>
    /// Animated length of the top edge of the raylib logo.
    /// </summary>
    private int topSideRecWidth = 16;

    /// <summary>
    /// Animated height of the left edge of the raylib logo.
    /// </summary>
    private int leftSideRecHeight = 16;

    /// <summary>
    /// Animated length of the bottom edge of the raylib logo.
    /// </summary>
    private int bottomSideRecWidth = 16;

    /// <summary>
    /// Animated height of the bottom edge of the raylib logo.
    /// </summary>
    private int rightSideRecHeight = 16;

    /// <summary>
    /// Available states of the Raylib Animation.
    /// </summary>
    enum State
    {
        Blinking = 0,
        TopLeftDraw = 1,
        BottomRightDraw = 2,
        Letters = 3,
        Fade = 4
    }

    /// <summary>
    /// The current state of the Raylib Animation.
    /// </summary>
    State state = State.Blinking;

    /// <summary>
    /// The current opacity of the logo during fade state.
    /// </summary>
    float alpha = 1.0f;



    public RaylibLogo() : base("Raylib Logo")
    {
        logoPositionX = viewport.Width / 2 - 128;
        logoPositionY = viewport.Height / 2 - 128;
    }

    public override void SceneStart()
    {

    }

    public override void SceneEnd()
    {

    }

    protected override void Update()
    {
        timer += Time.DeltaTime;
        if (state == State.Blinking)
        {
            // Stay in the blinking state for the first 2 seconds.
            if (timer >= 2)
            {
                timer = 0;
                state = State.TopLeftDraw;
            }
        }
        else if (state == State.TopLeftDraw)
        {
            // Over 2 seconds, stretch the size of the top and left edges to 256 pixels.
            topSideRecWidth = Math.Max((int)(timer * 128), 16);
            leftSideRecHeight = Math.Max((int)(timer * 128), 16);

            if (timer >= 2)
            {
                timer = 0;
                state = State.BottomRightDraw;
                topSideRecWidth = 256;
                leftSideRecHeight = 256;
            }
        }
        else if (state == State.BottomRightDraw)
        {
            // Over  2 seconds, stretch the size of the right and bottom edges to 256 pixels.
            bottomSideRecWidth = (int)(timer * 128);
            rightSideRecHeight = (int)(timer * 128);

            if (timer >= 2)
            {
                timer = 0;
                state = State.Letters;

                bottomSideRecWidth = 256;
                rightSideRecHeight = 256;
            }
        }
        else if (state == State.Letters)
        {
            // Animate the appearance of the raylib letters.
            letterCount = (int)Math.Floor(timer * 5);

            if (letterCount >= 6)
            {
                state = State.Fade;
                timer = 0;
            }
        }
        else if (state == State.Fade)
        {
            // A 2 second fade, delayed by 2 seconds.
            alpha = 1.0f - ((timer - 2) / 2);
        }
    }

    public override void Draw()
    {
        Raylib.ClearBackground(backgroundColor);
        viewport.Begin();

        if (state == State.Blinking)
        {
            // Draw the initial blinking square for 0.5 seconds every second.
            if ((int)(timer * 4) % 2 == 0)
            {
                Raylib.DrawRectangle(logoPositionX, logoPositionY, 16, 16, foregroundColor);
            }
        }

        if (state >= State.TopLeftDraw)
        {
            // Draw the top and left edges.
            Raylib.DrawRectangle(logoPositionX, logoPositionY, topSideRecWidth, 16, foregroundColor);
            Raylib.DrawRectangle(logoPositionX, logoPositionY, 16, leftSideRecHeight, foregroundColor);
        }

        if (state >= State.BottomRightDraw)
        {
            // Draw the bottom and right edges.
            Raylib.DrawRectangle(logoPositionX, logoPositionY + 240, bottomSideRecWidth, 16, foregroundColor);
            Raylib.DrawRectangle(logoPositionX + 240, logoPositionY, 16, rightSideRecHeight, foregroundColor);
        }

        if (state >= State.Letters)
        {
            // Draw the active raylib letters.
            Raylib.DrawText("raylib"[..Math.Min(letterCount, 6)], logoPositionX + 84, logoPositionY + 176, 50, foregroundColor);
        }

        viewport.End();

        // Draw the viewport with the given fade.
        viewport.Draw(null, Raylib.Fade(Color.White, alpha));

    }

}