using ImGuiNET;

namespace ArcademiaEngine.Core;

/// <summary>
/// Display input information about joined players.
/// </summary>
public class InputInspector : InspectorTab
{
    public InputInspector() : base("Input")
    {
    }

    /// <summary>
    /// Draw player information to the inspector.
    /// </summary>
    protected override void DrawInspectorItems()
    {
        // Toggle the ability for players to join.
        ImGui.Checkbox("Listening", ref InputManager.IsListening);

        for (int i = 0; i < InputManager.EngineMaxPlayers; i++)
        {
            if (InputManager.Players[i].IsActive)
            {
                // Output the input information of active players.
                ImGui.SeparatorText($"Player {i}");
                ImGui.Text($"Is Connected: {InputManager.Players[i].Input.IsConnected}");
                ImGui.Text($"Is Keyboard: {InputManager.Players[i].Input.IsKeyboard}");
                ImGui.Text($"Input Device ID: {InputManager.Players[i].Input.InputIdx}");


                ImGui.Separator();
                ImGui.Text("Actions:");

                foreach (string key in ActionMap.LoadedMap.ButtonActions.Keys)
                {
                    ImGui.Text($"{key}: {InputManager.Players[i].Input.IsActionDown(key)}");
                }
                foreach (string key in ActionMap.LoadedMap.AxisActions.Keys)
                {
                    ImGui.Text($"{key}: {InputManager.Players[i].Input.GetAxisAction(key)}");
                }
                foreach (string key in ActionMap.LoadedMap.VectorActions.Keys)
                {
                    ImGui.Text($"{key}: {InputManager.Players[i].Input.GetVectorAction(key)}");
                }
            }
        }
    }
}