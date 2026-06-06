using Eris;
using Eris.App;
using Eris.MathE;
using Eris.Renderer;
using SpoonWitch.Game;

namespace SpoonWitch;

public class SwApp: IErisApp
{
    public const int INTERNAL_RESOLUTION_WIDTH = 640;
    public const int INTERNAL_RESOLUTION_HEIGHT = 360;
    public const int HUD_HEIGHT = 40;
    private static SwGame? Game = null;
    private ErisTexture RenderTexture = null!;
    private ErisRect2 ViewportTransform;
    private static void Main(string[] args)
    {
        // Todo: handle command line arguments
        ErisEngine.Renderer.SetWindow("Spoon Witch", new(1920, 1080));
        SwApp app = new();
        ErisEngine.Run(app);
    }
    public void Init()
    {
        RenderTexture = ErisTexture.GetRenderTexture(INTERNAL_RESOLUTION_WIDTH, INTERNAL_RESOLUTION_HEIGHT);
        // Todo: handle window resizing
        var windowSize = ErisEngine.Renderer.WindowSize;
        double xMul = windowSize.X / INTERNAL_RESOLUTION_WIDTH;
        double yMul = windowSize.Y / INTERNAL_RESOLUTION_HEIGHT;
        if(xMul < yMul)
        {
            ErisVec2 pos = new(0, (windowSize.Y - INTERNAL_RESOLUTION_HEIGHT * xMul) * 0.5);
            ErisVec2 scale = new(xMul, xMul);
            ViewportTransform = new(pos, scale);
        }
        else
        {
            ErisVec2 pos = new((windowSize.X - INTERNAL_RESOLUTION_WIDTH * yMul) * 0.5, 0);
            ErisVec2 scale = new(yMul, yMul);
            ViewportTransform = new(pos, scale);
        }
        Game = new();
    }
    public void Update()
    {
        Game?.Update();
    }
    public void Draw()
    {
        ErisEngine.Renderer.ResetViewport();
        ErisEngine.Renderer.SetTarget(RenderTexture);
        ErisEngine.Renderer.SetDrawColor(ErisColor.Blue);
        ErisEngine.Renderer.Clear();
        Game?.Draw();
        ErisEngine.Renderer.SetViewport(ViewportTransform);
        ErisEngine.Renderer.SetTarget();
        ErisEngine.Renderer.SetDrawColor(ErisColor.Black);
        RenderTexture.Draw(0, 0);
    }
    public void Cleanup()
    {
        //
    }
}