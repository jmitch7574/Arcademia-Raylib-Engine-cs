using System.Numerics;
using System.Runtime.CompilerServices;
using Raylib_cs;

namespace RayguiSharp.Internal;

internal static unsafe class RaylibBackend
{
    // The scripted-input seam marker. Release builds compile the false branch, so a harness that
    // links the wrong copy of the library reports it instead of silently reading real input.
#if RAYGUISHARP_SCRIPTED_INPUT
    internal const bool IsScriptedInput = true;
#else
    internal const bool IsScriptedInput = false;
#endif

#if RAYGUISHARP_SCRIPTED_INPUT

    // Under the seam every input read comes from the script. The gamepad functions report
    // nothing, which is what Harness/C/input_seam.h does too, so GuiInput's "mouse or gamepad"
    // expressions reduce to the scripted mouse on both sides.
    private static readonly sbyte[] emptyClipboard = new sbyte[1];

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsMouseButtonDown(int button) => ScriptedInput.IsButtonDown(button);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsMouseButtonPressed(int button) => ScriptedInput.IsButtonPressed(button);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsMouseButtonReleased(int button) => ScriptedInput.IsButtonReleased(button);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Vector2 GetMousePosition() => ScriptedInput.PointerPosition;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static float GetMouseWheelMove() => ScriptedInput.ScrollDelta;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsGamepadButtonDown(int gamepad, int button) => false;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsGamepadButtonPressed(int gamepad, int button) => false;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsGamepadButtonReleased(int gamepad, int button) => false;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static float GetGamepadAxisMovement(int gamepad, int axis) => 0.0f;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsKeyDown(int key) => ScriptedInput.IsKeyDown(key);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsKeyPressed(int key) => ScriptedInput.IsKeyPressed(key);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int GetCharPressed() => ScriptedInput.NextChar();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int GetKeyPressed() => 0;

    // The C seam returns an empty string here, so the managed side does the same.
    internal static sbyte* GetClipboardText()
    {
        fixed (sbyte* pointer = emptyClipboard)
        {
            return pointer;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void SetClipboardText(sbyte* text)
    {
    }

#else

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsMouseButtonDown(int button) => Raylib.IsMouseButtonDown((MouseButton)button);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsMouseButtonPressed(int button) => Raylib.IsMouseButtonPressed((MouseButton)button);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsMouseButtonReleased(int button) => Raylib.IsMouseButtonReleased((MouseButton)button);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Vector2 GetMousePosition() => Raylib.GetMousePosition();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static float GetMouseWheelMove() => Raylib.GetMouseWheelMove();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsGamepadButtonDown(int gamepad, int button) => Raylib.IsGamepadButtonDown(gamepad, (GamepadButton)button);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsGamepadButtonPressed(int gamepad, int button) => Raylib.IsGamepadButtonPressed(gamepad, (GamepadButton)button);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsGamepadButtonReleased(int gamepad, int button) => Raylib.IsGamepadButtonReleased(gamepad, (GamepadButton)button);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static float GetGamepadAxisMovement(int gamepad, int axis) => Raylib.GetGamepadAxisMovement(gamepad, (GamepadAxis)axis);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsKeyDown(int key) => Raylib.IsKeyDown((KeyboardKey)key);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsKeyPressed(int key) => Raylib.IsKeyPressed((KeyboardKey)key);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int GetCharPressed() => Raylib.GetCharPressed();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int GetKeyPressed() => Raylib.GetKeyPressed();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static sbyte* GetClipboardText() => Raylib.GetClipboardText();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void SetClipboardText(sbyte* text) => Raylib.SetClipboardText(text);

#endif

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void DrawRectangle(int posX, int posY, int width, int height, Color color) => Raylib.DrawRectangle(posX, posY, width, height, color);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void DrawRectangleRec(Rectangle rec, Color color) => Raylib.DrawRectangleRec(rec, color);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void DrawRectangleLines(int posX, int posY, int width, int height, Color color) => Raylib.DrawRectangleLines(posX, posY, width, height, color);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void DrawRectangleLinesEx(Rectangle rec, float lineThick, Color color) => Raylib.DrawRectangleLinesEx(rec, lineThick, color);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void DrawRectangleGradientEx(Rectangle rec, Color topLeft, Color bottomLeft, Color topRight, Color bottomRight) => Raylib.DrawRectangleGradientEx(rec, topLeft, bottomLeft, topRight, bottomRight);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void DrawLine(int startPosX, int startPosY, int endPosX, int endPosY, Color color) => Raylib.DrawLine(startPosX, startPosY, endPosX, endPosY, color);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void DrawLineEx(Vector2 startPos, Vector2 endPos, float thick, Color color) => Raylib.DrawLineEx(startPos, endPos, thick, color);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void DrawSplineSegmentBezierCubic(Vector2 p1, Vector2 c2, Vector2 c3, Vector2 p4, float thick, Color color) => Raylib.DrawSplineSegmentBezierCubic(p1, c2, c3, p4, thick, color);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void DrawTexturePro(Texture2D texture, Rectangle source, Rectangle dest, Vector2 origin, float rotation, Color tint) => Raylib.DrawTexturePro(texture, source, dest, origin, rotation, tint);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void DrawTextEx(Font font, sbyte* text, Vector2 position, float fontSize, float spacing, Color tint) => Raylib.DrawTextEx(font, text, position, fontSize, spacing, tint);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void DrawTextCodepoint(Font font, int codepoint, Vector2 position, float fontSize, Color tint) => Raylib.DrawTextCodepoint(font, codepoint, position, fontSize, tint);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void BeginScissorMode(int x, int y, int width, int height) => Raylib.BeginScissorMode(x, y, width, height);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void EndScissorMode() => Raylib.EndScissorMode();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int GetScreenWidth() => Raylib.GetScreenWidth();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int GetScreenHeight() => Raylib.GetScreenHeight();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool CheckCollisionPointRec(Vector2 point, Rectangle rec) => Raylib.CheckCollisionPointRec(point, rec);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Color GetColor(int hexValue) => Raylib.GetColor((uint)hexValue);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int ColorToInt(Color color) => Raylib.ColorToInt(color);

    // raylib's Fade is a managed forwarder in Raylib-cs; ColorAlpha is the native entry point.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Color Fade(Color color, float alpha) => Raylib.ColorAlpha(color, alpha);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Font GetFontDefault() => Raylib.GetFontDefault();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Font LoadFontEx(sbyte* fileName, int fontSize, int* codepoints, int codepointCount) => Raylib.LoadFontEx(fileName, fontSize, codepoints, codepointCount);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Texture2D LoadTextureFromImage(Image image) => Raylib.LoadTextureFromImage(image);

    // Not called by raygui, which frees the font's texture, recs and glyphs separately. Freeing
    // raylib's allocations from managed code would cross the CRT boundary, so GuiLoadStyleDefault
    // uses this instead.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void UnloadFont(Font font) => Raylib.UnloadFont(font);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void UnloadTexture(Texture2D texture) => Raylib.UnloadTexture(texture);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void SetShapesTexture(Texture2D texture, Rectangle source) => Raylib.SetShapesTexture(texture, source);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Vector2 MeasureTextEx(Font font, sbyte* text, float fontSize, float spacing) => Raylib.MeasureTextEx(font, text, fontSize, spacing);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int GetGlyphIndex(Font font, int character) => Raylib.GetGlyphIndex(font, character);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int GetCodepoint(sbyte* text, int* codepointSize) => Raylib.GetCodepoint(text, codepointSize);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int GetCodepointNext(sbyte* text, int* codepointSize) => Raylib.GetCodepointNext(text, codepointSize);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int GetCodepointPrevious(sbyte* text, int* codepointSize) => Raylib.GetCodepointPrevious(text, codepointSize);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static sbyte* CodepointToUTF8(int codepoint, int* utf8Size) => Raylib.CodepointToUTF8(codepoint, utf8Size);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int* LoadCodepoints(sbyte* text, int* count) => Raylib.LoadCodepoints(text, count);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void UnloadCodepoints(int* codepoints) => Raylib.UnloadCodepoints(codepoints);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int TextToInteger(sbyte* text) => Raylib.TextToInteger(text);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static float TextToFloat(sbyte* text) => Raylib.TextToFloat(text);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool TextIsEqual(sbyte* text1, sbyte* text2) => Raylib.TextIsEqual(text1, text2);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static sbyte* LoadFileText(sbyte* fileName) => Raylib.LoadFileText(fileName);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void UnloadFileText(sbyte* text) => Raylib.UnloadFileText(text);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static byte* DecompressData(byte* compData, int compDataSize, int* dataSize) => Raylib.DecompressData(compData, compDataSize, dataSize);

    // raylib's own allocator. GuiLoadStyleFromMemory uses this (not NativeMemory) for anything
    // that ends up in a Font handed to GuiSetFont, so a later UnloadFont (native RL_FREE) frees
    // memory raylib itself allocated instead of crossing the CRT boundary.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void* MemAlloc(uint size) => Raylib.MemAlloc(size);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void MemFree(void* ptr) => Raylib.MemFree(ptr);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static sbyte* GetDirectoryPath(sbyte* filePath) => Raylib.GetDirectoryPath(filePath);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static sbyte* GetPrevDirectoryPath(sbyte* dirPath) => Raylib.GetPrevDirectoryPath(dirPath);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static sbyte* GetWorkingDirectory() => Raylib.GetWorkingDirectory();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static sbyte* GetFileName(sbyte* filePath) => Raylib.GetFileName(filePath);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool FileExists(sbyte* fileName) => Raylib.FileExists(fileName);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool DirectoryExists(sbyte* dirPath) => Raylib.DirectoryExists(dirPath);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsPathFile(sbyte* path) => Raylib.IsPathFile(path);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsFileExtension(sbyte* fileName, sbyte* ext) => Raylib.IsFileExtension(fileName, ext);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static FilePathList LoadDirectoryFilesEx(sbyte* basePath, sbyte* filter, bool scanSubdirs) => Raylib.LoadDirectoryFilesEx(basePath, filter, scanSubdirs);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void UnloadDirectoryFiles(FilePathList files) => Raylib.UnloadDirectoryFiles(files);
}
