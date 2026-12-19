// Port of gui_window_file_dialog.h v1.2: modal file dialog to open/save files

using System;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.InteropServices;
using RayguiSharp.Internal;
using Raylib_cs;
using static RayguiSharp.Raygui;

namespace RayguiSharp.Components;

/// <summary>
/// State for <see cref="GuiWindowFileDialogComponent.GuiWindowFileDialog"/>. Create with
/// <see cref="GuiWindowFileDialogComponent.InitGuiWindowFileDialog"/>.
/// </summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public unsafe struct GuiWindowFileDialogState
{
    /// <summary>Whether the dialog window is open.</summary>
    public bool WindowActive;

    /// <summary>Current window position and size.</summary>
    public Rectangle WindowBounds;

    /// <summary>Mouse offset from the window's top-left corner while dragging.</summary>
    public Vector2 PanOffset;

    /// <summary>Whether the window is currently being dragged.</summary>
    public bool DragMode;

    /// <summary>Whether dragging the window by its title bar is enabled.</summary>
    public bool SupportDrag;

    /// <summary>Whether the directory path text box is in edit mode.</summary>
    public bool DirPathEditMode;

    /// <summary>Current directory path, edited in place by the path text box.</summary>
    public fixed sbyte DirPathText[1024];

    /// <summary>Scroll index of the file list.</summary>
    public int FilesListScrollIndex;

    /// <summary>Unused by this port, matching the pinned header, which never reads it either.</summary>
    public bool FilesListEditMode;

    /// <summary>Index of the selected entry in the file list, or -1 for none.</summary>
    public int FilesListActive;

    /// <summary>Whether the file name text box is in edit mode.</summary>
    public bool FileNameEditMode;

    /// <summary>Current file name, edited in place by the file name text box.</summary>
    public fixed sbyte FileNameText[1024];

    /// <summary>Set for one frame when the Select button is pressed.</summary>
    public bool SelectFilePressed;

    /// <summary>Unused by this port, matching the pinned header, which never sets it either.</summary>
    public bool CancelFilePressed;

    /// <summary>Index into the (currently single-entry) file type filter combo box.</summary>
    public int FileTypeActive;

    /// <summary>Index of the file list entry currently under the mouse, or -1 for none.</summary>
    public int ItemFocused;

    /// <summary>The current directory's listing. Reloaded on navigation.</summary>
    public FilePathList DirFiles;

    /// <summary>File extension filter, `raygui`'s own <c>GuiListViewEx</c> filter syntax.</summary>
    public fixed sbyte FilterExt[256];

    /// <summary>Last known-valid directory path, restored if an edited path turns out invalid.</summary>
    public fixed sbyte DirPathTextCopy[1024];

    /// <summary>Last known-valid file name, restored if an edited name turns out invalid.</summary>
    public fixed sbyte FileNameTextCopy[1024];

    /// <summary>Previous frame's <see cref="FilesListActive"/>, used to detect a new selection.</summary>
    public int PrevFilesListActive;

    /// <summary>Whether a nonexistent file name is accepted (save) rather than rejected (open).</summary>
    public bool SaveFileMode;

    /// <summary>The current directory and file name combined into one path.</summary>
    /// <remarks>Allocates: read when needed, not every frame.</remarks>
    public readonly string SelectedFilePath
    {
        get
        {
            fixed (sbyte* dirPointer = DirPathText)
            fixed (sbyte* namePointer = FileNameText)
            {
                string dir = Marshal.PtrToStringUTF8((nint)dirPointer) ?? string.Empty;
                string name = Marshal.PtrToStringUTF8((nint)namePointer) ?? string.Empty;
                return name.Length == 0 ? dir : $"{dir}/{name}";
            }
        }
    }

    private readonly string DebuggerDisplay => SelectedFilePath;
}

/// <summary>
/// Modal file dialog to open or save files, ported from raygui's
/// <c>examples/custom_file_dialog/gui_window_file_dialog.h</c>.
/// </summary>
/// <remarks>
/// Desktop-oriented: on <c>browser-wasm</c> the file system is virtual. Verified by the examples
/// smoke test, not pixel scenarios: directory listing order is OS and filesystem dependent, so
/// no static rendering of it can be deterministic.
/// </remarks>
public static unsafe class GuiWindowFileDialogComponent
{
    private const int MaxDirectoryFiles = 2048;
    private const int MaxIconPathLength = 512;

    // C: RAYGUI_WINDOWBOX_STATUSBAR_HEIGHT, raygui.h's own private macro (also 24, see
    // Raygui.Containers.cs's private const of the same name); the header this file ports uses
    // it without defining it, relying on raygui.h already being in the same translation unit.
    private const int WindowBoxStatusBarHeight = 24;

    // C: FileInfo *dirFilesIcon, a module global shared by every dialog instance, matching the
    // pinned header exactly (it does not support more than one open dialog cleanly either).
    private static sbyte** dirFilesIcon;

    /// <summary>
    /// Creates a new file dialog state, starting at <paramref name="initPath"/> (a directory, a
    /// file whose directory is used, or the working directory if null or not found).
    /// </summary>
    public static GuiWindowFileDialogState InitGuiWindowFileDialog(string? initPath)
    {
        GuiWindowFileDialogState state = default;

        state.WindowBounds = new Rectangle((RaylibBackend.GetScreenWidth() / 2) - (440 / 2), (RaylibBackend.GetScreenHeight() / 2) - (310 / 2), 440, 310);
        state.WindowActive = false;
        state.SupportDrag = true;
        state.DragMode = false;
        state.PanOffset = new Vector2(0, 0);

        state.DirPathEditMode = false;
        state.FilesListActive = -1;
        state.PrevFilesListActive = state.FilesListActive;
        state.FilesListScrollIndex = 0;

        state.FileNameEditMode = false;

        state.SelectFilePressed = false;
        state.CancelFilePressed = false;

        state.FileTypeActive = 0;

        // state is a plain local here (not ref/heap), so its fixed buffer fields already act as
        // stable pointers: C# forbids wrapping them in an extra `fixed` in this specific case.
        sbyte* dirPathText = state.DirPathText;
        sbyte* fileNameText = state.FileNameText;
        sbyte* dirPathTextCopy = state.DirPathTextCopy;
        sbyte* fileNameTextCopy = state.FileNameTextCopy;
        sbyte* filterExt = state.FilterExt;

        fileNameText[0] = 0;

        Span<byte> initPathScratch = stackalloc byte[Utf8Text.StackThreshold];
        Utf8Text initPathUtf8 = new Utf8Text(initPath, initPathScratch);

        try
        {
            fixed (byte* initPathBytes = initPathUtf8.Bytes)
            {
                sbyte* initPathPointer = (sbyte*)initPathBytes;

                if (initPathPointer != null && RaylibBackend.DirectoryExists(initPathPointer))
                {
                    CopyToBuffer(dirPathText, 1024, initPathPointer);
                }
                else if (initPathPointer != null && RaylibBackend.FileExists(initPathPointer))
                {
                    CopyToBuffer(dirPathText, 1024, RaylibBackend.GetDirectoryPath(initPathPointer));
                    CopyToBuffer(fileNameText, 1024, RaylibBackend.GetFileName(initPathPointer));
                }
                else
                {
                    CopyToBuffer(dirPathText, 1024, RaylibBackend.GetWorkingDirectory());
                }
            }
        }
        finally
        {
            initPathUtf8.Dispose();
        }

        CopyToBuffer(dirPathTextCopy, 1024, dirPathText);
        CopyToBuffer(fileNameTextCopy, 1024, fileNameText);

        filterExt[0] = 0;

        state.DirFiles.Count = 0;

        return state;
    }

    /// <summary>
    /// Updates and draws the file dialog. A no-op while <see cref="GuiWindowFileDialogState.WindowActive"/>
    /// is false.
    /// </summary>
    public static void GuiWindowFileDialog(ref GuiWindowFileDialogState state)
    {
        if (!state.WindowActive)
        {
            return;
        }

        if (state.SupportDrag)
        {
            Vector2 mousePosition = GuiInput.PointerPosition;

            if (GuiInput.ButtonPressed)
            {
                Rectangle titleBar = new Rectangle(state.WindowBounds.X, state.WindowBounds.Y, state.WindowBounds.Width, WindowBoxStatusBarHeight);

                if (RaylibBackend.CheckCollisionPointRec(mousePosition, titleBar))
                {
                    state.DragMode = true;
                    state.PanOffset.X = mousePosition.X - state.WindowBounds.X;
                    state.PanOffset.Y = mousePosition.Y - state.WindowBounds.Y;
                }
            }

            if (state.DragMode)
            {
                state.WindowBounds.X = mousePosition.X - state.PanOffset.X;
                state.WindowBounds.Y = mousePosition.Y - state.PanOffset.Y;

                if (state.WindowBounds.X < 0)
                {
                    state.WindowBounds.X = 0;
                }
                else if (state.WindowBounds.X > RaylibBackend.GetScreenWidth() - state.WindowBounds.Width)
                {
                    state.WindowBounds.X = RaylibBackend.GetScreenWidth() - state.WindowBounds.Width;
                }

                if (state.WindowBounds.Y < 0)
                {
                    state.WindowBounds.Y = 0;
                }
                else if (state.WindowBounds.Y > RaylibBackend.GetScreenHeight() - state.WindowBounds.Height)
                {
                    state.WindowBounds.Y = RaylibBackend.GetScreenHeight() - state.WindowBounds.Height;
                }

                if (GuiInput.ButtonReleased)
                {
                    state.DragMode = false;
                }
            }
        }

        // Load dirFilesIcon and state.DirFiles lazily on window open; both are automatically
        // unloaded when the dialog closes, at the end of this function.
        if (dirFilesIcon == null)
        {
            dirFilesIcon = (sbyte**)RaylibBackend.MemAlloc((uint)(MaxDirectoryFiles * sizeof(nint)));

            for (int i = 0; i < MaxDirectoryFiles; i++)
            {
                dirFilesIcon[i] = (sbyte*)RaylibBackend.MemAlloc(MaxIconPathLength);
            }
        }

        if (state.DirFiles.Paths == null)
        {
            ReloadDirectoryFiles(ref state);
        }

        fixed (sbyte* dirPathText = state.DirPathText)
        fixed (sbyte* fileNameText = state.FileNameText)
        fixed (sbyte* dirPathTextCopy = state.DirPathTextCopy)
        fixed (sbyte* fileNameTextCopy = state.FileNameTextCopy)
        {
            state.WindowActive = GuiWindowBox(state.WindowBounds, "#198# Select File Dialog") == 0;

            if (GuiButton(new Rectangle(state.WindowBounds.X + state.WindowBounds.Width - 48, state.WindowBounds.Y + 24 + 12, 40, 24), "< ..") != 0)
            {
                CopyToBuffer(dirPathText, 1024, RaylibBackend.GetPrevDirectoryPath(dirPathText));
                ReloadDirectoryFiles(ref state);

                state.FilesListActive = -1;
                fileNameText[0] = 0;
                fileNameTextCopy[0] = 0;
            }

            if (GuiTextBox(new Rectangle(state.WindowBounds.X + 8, state.WindowBounds.Y + 24 + 12, state.WindowBounds.Width - 48 - 16, 24), dirPathText, 1024, state.DirPathEditMode) != 0)
            {
                if (state.DirPathEditMode)
                {
                    if (RaylibBackend.DirectoryExists(dirPathText))
                    {
                        ReloadDirectoryFiles(ref state);
                        CopyToBuffer(dirPathTextCopy, 1024, dirPathText);
                    }
                    else
                    {
                        CopyToBuffer(dirPathText, 1024, dirPathTextCopy);
                    }
                }

                state.DirPathEditMode = !state.DirPathEditMode;
            }

            int previousTextAlignment = GuiGetStyle((int)GuiControl.ListView, (int)GuiControlProperty.TextAlignment);
            int previousItemsHeight = GuiGetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ListItemsHeight);
            GuiSetStyle((int)GuiControl.ListView, (int)GuiControlProperty.TextAlignment, (int)GuiTextAlignment.Left);
            GuiSetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ListItemsHeight, 24);

            int filesListActive = state.FilesListActive;
            int filesListScrollIndex = state.FilesListScrollIndex;
            int itemFocused = state.ItemFocused;

            GuiListViewEx(
                new Rectangle(state.WindowBounds.X + 8, state.WindowBounds.Y + 48 + 20, state.WindowBounds.Width - 16, state.WindowBounds.Height - 60 - 16 - 68),
                dirFilesIcon,
                (int)state.DirFiles.Count,
                &filesListScrollIndex,
                &filesListActive,
                &itemFocused);

            state.FilesListActive = filesListActive;
            state.FilesListScrollIndex = filesListScrollIndex;
            state.ItemFocused = itemFocused;

            GuiSetStyle((int)GuiControl.ListView, (int)GuiControlProperty.TextAlignment, previousTextAlignment);
            GuiSetStyle((int)GuiControl.ListView, (int)GuiListViewProperty.ListItemsHeight, previousItemsHeight);

            if (state.FilesListActive >= 0 && state.FilesListActive != state.PrevFilesListActive)
            {
                CopyToBuffer(fileNameText, 1024, RaylibBackend.GetFileName((sbyte*)state.DirFiles.Paths[state.FilesListActive]));

                Span<byte> joined = stackalloc byte[Utf8Format.MaxTextBufferLength];
                Utf8Format.FormatPathPair(joined, new ReadOnlySpan<byte>(dirPathText, Utf8Length(dirPathText)), new ReadOnlySpan<byte>(fileNameText, Utf8Length(fileNameText)));

                bool candidateIsDirectory;
                fixed (byte* joinedPointer = joined)
                {
                    candidateIsDirectory = RaylibBackend.DirectoryExists((sbyte*)joinedPointer);
                }

                if (candidateIsDirectory)
                {
                    if (IsEqualToLiteral(fileNameText, ".."u8))
                    {
                        CopyToBuffer(dirPathText, 1024, RaylibBackend.GetPrevDirectoryPath(dirPathText));
                    }
                    else if (IsEqualToLiteral(dirPathText, "/"u8))
                    {
                        // C: TextFormat("%s/%s", "", fileNameText), which is just "/" + fileNameText.
                        int nameLength = Utf8Length(fileNameText);
                        dirPathText[0] = (sbyte)'/';
                        new ReadOnlySpan<byte>(fileNameText, nameLength).CopyTo(new Span<byte>((byte*)dirPathText + 1, nameLength));
                        dirPathText[1 + nameLength] = 0;
                    }
                    else
                    {
                        fixed (byte* joinedPointer = joined)
                        {
                            CopyToBuffer(dirPathText, 1024, (sbyte*)joinedPointer);
                        }
                    }

                    CopyToBuffer(dirPathTextCopy, 1024, dirPathText);

                    ReloadDirectoryFiles(ref state);

                    CopyToBuffer(dirPathTextCopy, 1024, dirPathText);

                    state.FilesListActive = -1;
                    fileNameText[0] = 0;
                    fileNameTextCopy[0] = 0;
                }

                state.PrevFilesListActive = state.FilesListActive;
            }

            GuiLabel(new Rectangle(state.WindowBounds.X + 8, state.WindowBounds.Y + state.WindowBounds.Height - 68, 60, 24), "File name:");

            if (GuiTextBox(new Rectangle(state.WindowBounds.X + 72, state.WindowBounds.Y + state.WindowBounds.Height - 68, state.WindowBounds.Width - 184, 24), fileNameText, 128, state.FileNameEditMode) != 0)
            {
                if (fileNameText[0] != 0)
                {
                    Span<byte> joined = stackalloc byte[Utf8Format.MaxTextBufferLength];
                    Utf8Format.FormatPathPair(joined, new ReadOnlySpan<byte>(dirPathText, Utf8Length(dirPathText)), new ReadOnlySpan<byte>(fileNameText, Utf8Length(fileNameText)));

                    bool candidateIsFile;
                    fixed (byte* joinedPointer = joined)
                    {
                        candidateIsFile = RaylibBackend.FileExists((sbyte*)joinedPointer);
                    }

                    if (candidateIsFile)
                    {
                        for (uint i = 0; i < state.DirFiles.Count; i++)
                        {
                            if (RaylibBackend.TextIsEqual(fileNameText, (sbyte*)state.DirFiles.Paths[i]))
                            {
                                state.FilesListActive = (int)i;
                                CopyToBuffer(fileNameTextCopy, 1024, fileNameText);
                                break;
                            }
                        }
                    }
                    else if (!state.SaveFileMode)
                    {
                        CopyToBuffer(fileNameText, 1024, fileNameTextCopy);
                    }
                }

                state.FileNameEditMode = !state.FileNameEditMode;
            }

            GuiLabel(new Rectangle(state.WindowBounds.X + 8, state.WindowBounds.Y + state.WindowBounds.Height - 24 - 12, 68, 24), "File filter:");

            int fileTypeActive = state.FileTypeActive;
            GuiComboBox(new Rectangle(state.WindowBounds.X + 72, state.WindowBounds.Y + state.WindowBounds.Height - 24 - 12, state.WindowBounds.Width - 184, 24), "All files", ref fileTypeActive);
            state.FileTypeActive = fileTypeActive;

            state.SelectFilePressed = GuiButton(new Rectangle(state.WindowBounds.X + state.WindowBounds.Width - 96 - 8, state.WindowBounds.Y + state.WindowBounds.Height - 68, 96, 24), "Select") != 0;

            if (GuiButton(new Rectangle(state.WindowBounds.X + state.WindowBounds.Width - 96 - 8, state.WindowBounds.Y + state.WindowBounds.Height - 24 - 12, 96, 24), "Cancel") != 0)
            {
                state.WindowActive = false;
            }
        }

        if (state.SelectFilePressed)
        {
            state.WindowActive = false;
        }

        if (!state.WindowActive)
        {
            for (int i = 0; i < MaxDirectoryFiles; i++)
            {
                RaylibBackend.MemFree(dirFilesIcon[i]);
            }

            RaylibBackend.MemFree(dirFilesIcon);
            dirFilesIcon = null;

            RaylibBackend.UnloadDirectoryFiles(state.DirFiles);

            state.DirFiles.Count = 0;
            state.DirFiles.Paths = null;
        }
    }

    private static void ReloadDirectoryFiles(ref GuiWindowFileDialogState state)
    {
        RaylibBackend.UnloadDirectoryFiles(state.DirFiles);

        fixed (sbyte* dirPathText = state.DirPathText)
        fixed (sbyte* filterExt = state.FilterExt)
        {
            if (filterExt[0] == 0)
            {
                fixed (byte* allFilter = "*.*"u8)
                {
                    state.DirFiles = RaylibBackend.LoadDirectoryFilesEx(dirPathText, (sbyte*)allFilter, false);
                }
            }
            else
            {
                Span<byte> filterBuffer = stackalloc byte[MaxIconPathLength];
                ReadOnlySpan<byte> prefix = "DIRS*;"u8;
                int filterExtLength = Utf8Length(filterExt);
                prefix.CopyTo(filterBuffer);
                new ReadOnlySpan<byte>(filterExt, filterExtLength).CopyTo(filterBuffer.Slice(prefix.Length));
                filterBuffer[prefix.Length + filterExtLength] = 0;

                fixed (byte* filterPointer = filterBuffer)
                {
                    state.DirFiles = RaylibBackend.LoadDirectoryFilesEx(dirPathText, (sbyte*)filterPointer, false);
                }
            }
        }

        state.ItemFocused = 0;

        for (int i = 0; i < MaxDirectoryFiles; i++)
        {
            NativeMemory.Clear(dirFilesIcon[i], MaxIconPathLength);
        }

        for (uint i = 0; i < state.DirFiles.Count; i++)
        {
            sbyte* path = (sbyte*)state.DirFiles.Paths[i];
            sbyte* name = RaylibBackend.GetFileName(path);

            ReadOnlySpan<byte> iconPrefix;

            if (RaylibBackend.IsPathFile(path))
            {
                if (HasAnyExtension(path, ".png;.bmp;.tga;.gif;.jpg;.jpeg;.psd;.hdr;.qoi;.dds;.pkm;.ktx;.pvr;.astc"u8))
                {
                    iconPrefix = "#12#"u8;
                }
                else if (HasAnyExtension(path, ".wav;.mp3;.ogg;.flac;.xm;.mod;.it;.wma;.aiff"u8))
                {
                    iconPrefix = "#11#"u8;
                }
                else if (HasAnyExtension(path, ".txt;.info;.md;.nfo;.xml;.json;.c;.cpp;.cs;.lua;.py;.glsl;.vs;.fs"u8))
                {
                    iconPrefix = "#10#"u8;
                }
                else if (HasAnyExtension(path, ".exe;.bin;.raw;.msi"u8))
                {
                    iconPrefix = "#200#"u8;
                }
                else
                {
                    iconPrefix = "#218#"u8;
                }
            }
            else
            {
                iconPrefix = "#1#"u8;
            }

            SetIconText(dirFilesIcon[i], MaxIconPathLength, iconPrefix, name);
        }
    }

    private static bool HasAnyExtension(sbyte* path, ReadOnlySpan<byte> semicolonSeparatedExtensions)
    {
        fixed (byte* extensionsPointer = semicolonSeparatedExtensions)
        {
            return RaylibBackend.IsFileExtension(path, (sbyte*)extensionsPointer);
        }
    }

    private static bool IsEqualToLiteral(sbyte* text, ReadOnlySpan<byte> literalUtf8)
    {
        fixed (byte* literalPointer = literalUtf8)
        {
            return RaylibBackend.TextIsEqual(text, (sbyte*)literalPointer);
        }
    }

    private static void SetIconText(sbyte* destination, int destinationSize, ReadOnlySpan<byte> prefix, sbyte* name)
    {
        int prefixLength = Math.Min(prefix.Length, destinationSize - 1);
        prefix.Slice(0, prefixLength).CopyTo(new Span<byte>(destination, prefixLength));

        int nameLength = Math.Min(Utf8Length(name), destinationSize - 1 - prefixLength);
        new ReadOnlySpan<byte>(name, nameLength).CopyTo(new Span<byte>(destination + prefixLength, nameLength));

        destination[prefixLength + nameLength] = 0;
    }

    private static void CopyToBuffer(sbyte* destination, int destinationSize, sbyte* source)
    {
        int copyLength = Math.Min(Utf8Length(source), destinationSize - 1);
        new ReadOnlySpan<byte>(source, copyLength).CopyTo(new Span<byte>(destination, copyLength));
        destination[copyLength] = 0;
    }

    private static int Utf8Length(sbyte* text)
    {
        int length = 0;
        while (text[length] != 0)
        {
            length++;
        }

        return length;
    }
}
