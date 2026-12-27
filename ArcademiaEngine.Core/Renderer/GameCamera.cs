using System;
using System.Collections.Generic;
using System.Numerics;

using ArcademiaEngine.Core;

using Raylib_cs;

/// <summary>
/// A camera wrapper that allows for the tracking of the current camera.
/// </summary>
public static class GameCamera
{
    /// <summary>
    /// Two-dimensional vs Three-dimensional cameras.
    /// </summary>
    private enum CameraType { None, TwoD, ThreeD }

    /// <summary>
    /// Holds data on the currently active camera.
    /// </summary>
    private struct ActiveCamera
    {
        public CameraType Type;
        public Camera2D Cam2D;
        public Camera3D Cam3D;
    }

    private static readonly Stack<ActiveCamera> ScopeStack = new();

    /// <summary>
    /// Start using a two dimensional camera.
    /// </summary>
    public static void Begin(Camera2D camera)
    {
        Raylib.BeginMode2D(camera);
        ScopeStack.Push(new ActiveCamera { Type = CameraType.TwoD, Cam2D = camera });
    }

    /// <summary>
    /// Start using a three dimensional camera.
    /// </summary>
    public static void Begin(Camera3D camera)
    {
        Raylib.BeginMode3D(camera);
        ScopeStack.Push(new ActiveCamera { Type = CameraType.ThreeD, Cam3D = camera });
    }

    /// <summary>
    /// Temporarily stop using the current camera.
    /// </summary>
    /// <remarks>Stops the raylib camera mode but still keeps it as the currently used camera.</remarks>
    public static void Pause()
    {
        if (ScopeStack.Count == 0) return;

        var current = ScopeStack.Peek();
        if (current.Type == CameraType.TwoD) Raylib.EndMode2D();
        else if (current.Type == CameraType.ThreeD) Raylib.EndMode3D();
    }

    /// <summary>
    /// Restore use of the current camera.
    /// </summary>
    public static void Restore()
    {
        if (ScopeStack.Count == 0) return;

        var current = ScopeStack.Peek();
        if (current.Type == CameraType.TwoD) Raylib.BeginMode2D(current.Cam2D);
        else if (current.Type == CameraType.ThreeD) Raylib.BeginMode3D(current.Cam3D);
    }

    /// <summary>
    /// Completely end using a camera.
    /// </summary>
    public static void End()
    {
        if (ScopeStack.Count == 0) return;

        var current = ScopeStack.Pop();
        if (current.Type == CameraType.TwoD) Raylib.EndMode2D();
        else if (current.Type == CameraType.ThreeD) Raylib.EndMode3D();
    }

    public static Camera2D? GetCamera2D()
    {
        if (ScopeStack.Count < 1) return null;
        if (ScopeStack.Peek().Type == CameraType.TwoD) return ScopeStack.Peek().Cam2D;
        return null;
    }

    public static Rectangle GetCameraBounds(Camera2D camera, Viewport? targetViewport = null)
    {
        int screenWidth;
        int screenHeight;
        if (targetViewport != null)
        {
            screenWidth = targetViewport.Width;
            screenHeight = targetViewport.Height;
        }
        else
        {
            screenWidth = (int)Viewport.GetCurrentViewportSize().X;
            screenHeight = (int)Viewport.GetCurrentViewportSize().Y;
        }

        Vector2 topLeftScreen = new(0, 0);
        Vector2 topRightScreen = new(screenWidth, 0);
        Vector2 bottomLeftScreen = new(0, screenHeight);
        Vector2 bottomRightScreen = new(screenWidth, screenHeight);

        Vector2 topLeft = Raylib.GetScreenToWorld2D(topLeftScreen, camera);
        Vector2 topRight = Raylib.GetScreenToWorld2D(topRightScreen, camera);
        Vector2 bottomLeft = Raylib.GetScreenToWorld2D(bottomLeftScreen, camera);
        Vector2 bottomRight = Raylib.GetScreenToWorld2D(bottomRightScreen, camera);

        float minX = MathF.Min(MathF.Min(topLeft.X, topRight.X), MathF.Min(bottomLeft.X, bottomRight.X));
        float maxX = MathF.Max(MathF.Max(topLeft.X, topRight.X), MathF.Max(bottomLeft.X, bottomRight.X));
        float minY = MathF.Min(MathF.Min(topLeft.Y, topRight.Y), MathF.Min(bottomLeft.Y, bottomRight.Y));
        float maxY = MathF.Max(MathF.Max(topLeft.Y, topRight.Y), MathF.Max(bottomLeft.Y, bottomRight.Y));

        Rectangle bounds = new()
        {
            X = minX,
            Y = minY,
            Width = maxX - minX,
            Height = maxY - minY
        };

        return bounds;
    }

    public static Vector2 GetCameraCenter(Camera2D camera)
    {
        int screenWidth = (int)Viewport.GetCurrentViewportSize().X;
        int screenHeight = (int)Viewport.GetCurrentViewportSize().Y;

        return (camera.Target + (new Vector2(screenWidth, screenHeight) / 2.0f - camera.Offset) / camera.Zoom);
    }

    public static void CameraScissorMode(Rectangle worldRect)
    {
        Vector2 worldTopLeft = new Vector2(worldRect.X, worldRect.Y);
        Vector2 worldBottomRight = new Vector2(worldRect.X + worldRect.Width, worldRect.Y + worldRect.Height);

        Vector2 screenTopLeft = Raylib.GetWorldToScreen2D(worldTopLeft, (Camera2D)GetCamera2D());
        Vector2 screenBottomRight = Raylib.GetWorldToScreen2D(worldBottomRight, (Camera2D)GetCamera2D());

        int x = (int)screenTopLeft.X;
        int y = (int)screenTopLeft.Y;
        int width = (int)(screenBottomRight.X - screenTopLeft.X);
        int height = (int)(screenBottomRight.Y - screenTopLeft.Y);

        Raylib.BeginScissorMode(x, y, width, height);
    }

    public static Camera2D CreateForRect(Rectangle worldBounds, float viewportWidth, float viewportHeight, bool forceIntZoom = false, bool cover = false, float rotation = 0f)
    {
        if (worldBounds.Width <= 0f || worldBounds.Height <= 0f ||
            viewportWidth <= 0f || viewportHeight <= 0f)
        {
            return new Camera2D
            {
                Target = Vector2.Zero,
                Offset = new Vector2(viewportWidth * 0.5f, viewportHeight * 0.5f),
                Rotation = rotation,
                Zoom = 1f
            };
        }

        float scaleX = viewportWidth / worldBounds.Width;
        float scaleY = viewportHeight / worldBounds.Height;
        float zoom = cover ? MathF.Max(scaleX, scaleY) : MathF.Min(scaleX, scaleY);

        return new Camera2D
        {
            Target = new Vector2(
                worldBounds.X + worldBounds.Width * 0.5f,
                worldBounds.Y + worldBounds.Height * 0.5f),
            Offset = new Vector2(viewportWidth * 0.5f, viewportHeight * 0.5f),
            Rotation = rotation,
            Zoom = forceIntZoom ? (int)zoom : zoom


        };
    }

    public static Camera2D CreateForRect(Rectangle worldBounds, bool forceIntZoom = false, bool cover = false, float rotation = 0f) => CreateForRect(worldBounds, Viewport.MainViewport.Width, Viewport.MainViewport.Height, forceIntZoom, cover, rotation);
}