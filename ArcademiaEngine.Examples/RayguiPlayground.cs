using ArcademiaEngine.Core;

using RayguiSharp;

using Raylib_cs;

public class RayguiPlayground() : Scene("Raygui")
{
    public override void SceneStart()
    {

    }

    public override void SceneEnd()
    {

    }

    protected override void Update()
    {

    }

    public override void Draw()
    {
        Raygui.GuiLabel(new Rectangle(5, 5, 300, 100), "Hello, World");
        Raygui.GuiButton(new Rectangle(100, 100, 200, 200), "Play");
    }
}