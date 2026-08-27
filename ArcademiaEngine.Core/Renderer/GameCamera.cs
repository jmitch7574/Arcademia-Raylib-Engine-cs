using System;
using System.Collections.Generic;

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
}