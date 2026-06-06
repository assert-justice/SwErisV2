using Eris;
using Eris.MathE;
using Eris.Renderer;

namespace SpoonWitch.Game.Camera;

public class SwCamera
{
    private ErisTexture? RenderTexture_;
    private ErisTexture RenderTexture
    {
        get
        {
            return RenderTexture_ ??= ErisTexture.GetRenderTexture((int)Size.X, (int)Size.Y);
            // return RenderTexture_ ??= ErisTexture.GetColoredTexture((int)Size.X, (int)Size.Y, ErisColor.Green);
        }
    }
    public ErisVec2 Position{get; private set;}
    private static readonly ErisVec2 Size = new(SwApp.INTERNAL_RESOLUTION_WIDTH, SwApp.INTERNAL_RESOLUTION_HEIGHT - SwApp.HUD_HEIGHT);
    public double Zoom{get; private set;} = 1;
    public void Begin()
    {
        ErisEngine.Renderer.SetTarget(RenderTexture);
        ErisVec2 size = Size * Zoom;
        ErisVec2 cornerPos = Position - size * 0.5;
        ErisEngine.Renderer.SetViewport(new(cornerPos, size));
    }
    public void End()
    {
        ErisEngine.Renderer.ResetViewport();
        RenderTexture_?.Draw(0, SwApp.HUD_HEIGHT);
    }
}