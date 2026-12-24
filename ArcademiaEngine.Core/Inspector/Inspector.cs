using System.Numerics;

using ImGuiNET;

using Raylib_cs;

using rlImGui_cs;

namespace ArcademiaEngine.Core;

public static class Inspector
{
    /// <summary>
    /// The severity of an inspector message
    /// </summary>
    public enum MessageLevel
    {
        /// <summary>
        /// A purely informational log.
        /// </summary>
        INFO,

        /// <summary>
        /// Something potentially problematic has occured, though should still run fine.
        /// </summary>
        WARNING,

        /// <summary>
        /// A critical issue has occured that affects gameplay.
        /// </summary>
        ERROR
    }

    public struct InspectorMessage
    {
        /// <summary>
        /// The string message that should be displayed in the log.
        /// </summary>
        public string Message;

        /// <summary>
        /// The severity of the message.
        /// </summary>
        public MessageLevel Level;
    }

    /// <summary>
    /// Whether or not the inspector has been initialised.
    /// </summary>
    public static bool Initialised = false;

    /// <summary>
    /// Is the inspector currently open.
    /// </summary>
    /// <value></value>
    public static bool Active { get; private set; } = false;

    /// <summary>
    /// Is the inspector in a state where the game should pause.
    /// </summary>
    /// <returns></returns>
    public static bool ShouldPauseGame => ImGui.IsPopupOpen(null, ImGuiPopupFlags.AnyPopup);

    /// <summary>
    /// Inspector width.
    /// </summary>
    public const int InspectorWidth = 400;

    /// <summary>
    /// Console height.
    /// </summary>
    public const int ConsoleHeight = 200;

    /// <summary>
    /// Currently active InspectorTabs.
    /// </summary>
    private static readonly List<InspectorTab> Tabs = [];

    /// <summary>
    /// List of outputted messages.
    /// </summary>
    private static readonly List<InspectorMessage> Messages = [];

    public static event Action? OnInspectorInit;

    /// <summary>
    /// Initialse Dear ImGui and inspector systems.
    /// </summary>
    public static void Init()
    {
        Initialised = true;
        Active = true;
        rlImGui.Setup(true);
        Inspector.Log("INSPECTOR: initialised");

        RegisterInspector(new EngineDetails());
        RegisterInspector(new SceneInspector());
        RegisterInspector(new InputInspector());
        RegisterInspector(new ToastInspector());

        OnInspectorInit?.Invoke();
    }

    /// <summary>
    /// Shutdown Dear ImGui.
    /// </summary>
    public static void Shutdown()
    {
        rlImGui.Shutdown();
    }

    /// <summary>
    /// Register an inspector.
    /// </summary>
    public static void RegisterInspector(InspectorTab tab)
    {
        Tabs.Add(tab);
    }

    /// <summary>
    /// Remove an inspector.
    /// </summary>
    public static void RemoveInspector(InspectorTab tab)
    {
        Tabs.Remove(tab);
    }

    /// <summary>
    /// Add a message with a given warning level.
    /// </summary>
    /// <param name="message"></param>
    /// <param name="level"></param>
    private static void AddMessage(string message, MessageLevel level)
    {
        InspectorMessage im = new InspectorMessage { Message = message, Level = level };
        Messages.Add(im);
        Console.WriteLine(StringFromMessage(im));
    }

    private static string StringFromMessage(InspectorMessage inspectorMessage) { return $"[{Enum.GetName(inspectorMessage.Level.GetType(), inspectorMessage.Level)}]: {inspectorMessage.Message}"; }

    /// <summary>
    /// Log some information.
    /// </summary>
    public static void Log(string message) => AddMessage(message, MessageLevel.INFO);

    /// <summary>
    /// Make a warning.
    /// </summary>
    /// <param name="message"></param>
    public static void Warn(string message) => AddMessage(message, MessageLevel.WARNING);

    /// <summary>
    /// Raise an error.
    /// </summary>
    public static void Error(string message) => AddMessage(message, MessageLevel.ERROR);

    /// <summary>
    /// Update the Inspector.
    /// </summary>
    public static void Update()
    {
        if (!Initialised) return;
    }

    /// <summary>
    /// Draw the inspector to the window.
    /// </summary>
    /// <param name="screenWidth">Width of the game's window.</param>
    /// <param name="screenHeight">Height of the game's window.</param>
    public static void Draw()
    {
        if (!Initialised) return;
        if (SceneManager.SwappingScene) return;

        int screenWidth = Raylib.GetScreenWidth();
        int screenHeight = Raylib.GetScreenHeight();

        if (Engine.Fullscreen)
        {
            rlImGui.Begin();
            ImGui.SetNextWindowPos(new Vector2(50, 50));
            ImGui.SetNextWindowSize(new Vector2(140, 55));
            ImGui.Begin("Fullscreen", ImGuiWindowFlags.NoCollapse);
            if (ImGui.Button("Exit Fullscreen"))
            {
                Engine.Fullscreen = false;
            }
            ImGui.End();
            rlImGui.End();

            return;
        }

        rlImGui.Begin();

        // Inspector Tab

        ImGui.SetNextWindowPos(new Vector2(screenWidth - InspectorWidth, 0));
        ImGui.SetNextWindowSize(new Vector2(InspectorWidth, screenHeight));
        ImGui.Begin("Inspector", ImGuiWindowFlags.NoCollapse);
        ImGui.BeginTabBar("System");
        foreach (InspectorTab tab in Tabs)
        {
            tab.DrawInspector();
        }
        ImGui.EndTabBar();
        ImGui.End();

        // Console Tab

        ImGui.SetNextWindowPos(new Vector2(0, screenHeight - ConsoleHeight));
        ImGui.SetNextWindowSize(new Vector2(screenWidth - InspectorWidth, ConsoleHeight));
        ImGui.Begin("Console", ImGuiWindowFlags.NoCollapse);

        ImGui.BeginChild("Scrolling Region", new Vector2((float)0, (float)0), ImGuiChildFlags.Borders,
                    ImGuiWindowFlags.HorizontalScrollbar);

        foreach (InspectorMessage msg in Messages)
        {

            Vector4 textColor = msg.Level switch
            {
                MessageLevel.INFO => new Vector4(1.0f, 1.0f, 1.0f, 1.0f),
                MessageLevel.WARNING => new Vector4(1.0f, 1.0f, 0, 1.0f),
                MessageLevel.ERROR => new Vector4(1.0f, 0, 0, 1.0f),
                _ => new Vector4(1.0f, 1.0f, 1.0f, 1.0f),
            };

            ImGui.TextColored(textColor, StringFromMessage(msg));

        }

        // Auto scrolling logic
        bool autoScrolling = ImGui.GetScrollY() >= ImGui.GetScrollMaxY();

        if (autoScrolling) ImGui.SetScrollHereY(1.0f);

        ImGui.EndChild();

        ImGui.End();
        rlImGui.End();
    }
}