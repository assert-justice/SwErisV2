using Eris.MathE;

namespace Eris.Renderer;

public class ErisDrawApi
{
    private readonly ErisDrawBuffer DrawBuffer;
    public bool CanWrite{get => DrawBuffer.CanWrite;}
    public ErisDrawApi(ErisDrawBuffer drawBuffer)
    {
        DrawBuffer = drawBuffer;
    }
    public void PushSprite(nint textureHandle,
        double x = 0, double y = 0,
        ErisVec2? size = null,
        ErisRect2? srcRect = null,
        double angle = 0,
        ErisVec2? origin = null,
        bool hFlip = false, bool vFlip = false,
        ErisRect2? destRectNext = null,
        ErisRect2? srcRectNext = null,
        double? angleNext = null,
        ErisVec2? originNext = null)
    {
        DrawBuffer.PushSprite(textureHandle, x, y, size, srcRect, angle, origin, hFlip, vFlip,
            destRectNext, srcRectNext, angleNext, originNext);
    }
}