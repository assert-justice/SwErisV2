using Eris.Data;
using Eris.MathE;
using SDL3;

namespace Eris.Renderer;

public class ErisDrawBuffer
{
    public enum Command: byte
    {
        SetOffset,
        SetScale,
        DrawSprite,
        DrawSpriteAnimated,
        DrawLine,
        DrawRect,
    }
    public enum ArgType: byte
    {
        Null,
        I32,
        I64,
        F32,
        F32Lerp,
        F64,
        F64Lerp,
        Vec2,
        Vec2Lerp,
        Rect2,
        Rect2Lerp,
    }
    private readonly ErisDataBuffer DrawBuffer = new();
    private ErisVec2 RenderOffset;
    private ErisVec2 RenderScale = ErisVec2.One;
    private double Weight;
    public bool CanWrite{get; set;}
    private int ReadI32(int defaultValue)
    {
        if(!DrawBuffer.TryReadByte(out byte arg)) return defaultValue;
        switch ((ArgType)arg)
        {
            case ArgType.Null:
            return defaultValue;
            case ArgType.I32:
            return DrawBuffer.TryReadI32(out int res) ? res : defaultValue;
            default:
            ErisEngine.LogError($"Render buffer expected an i32, received '{(ArgType)arg}'");
            return defaultValue;
        }
    }
    private double ReadF64(double defaultValue)
    {
        if(!DrawBuffer.TryReadByte(out byte arg)) return defaultValue;
        switch ((ArgType)arg)
        {
            case ArgType.Null:
            return defaultValue;
            case ArgType.F64:
            return DrawBuffer.TryReadF64(out double res) ? res : defaultValue;
            case ArgType.F64Lerp:
            return DrawBuffer.TryReadTwoF64(out double start, out double end) ? ErisMath.Lerp(start, end, Weight) : defaultValue;
            default:
            ErisEngine.LogError($"Render buffer expected an f64, received '{(ArgType)arg}'");
            return defaultValue;
        }
    }
    private ErisVec2 ReadVec2(ErisVec2 defaultValue)
    {
        if(!DrawBuffer.TryReadByte(out byte arg)) return defaultValue;
        switch ((ArgType)arg)
        {
            case ArgType.Null:
            return defaultValue;
            case ArgType.Vec2:
            return DrawBuffer.TryReadVec2(out var value) ? value : defaultValue;
            case ArgType.Vec2Lerp:
            return DrawBuffer.TryReadTwoVec2(out var a, out var b) ? ErisMath.Lerp(a, b, Weight) : defaultValue;
            default:
            ErisEngine.LogError($"Render buffer expected a vector 2, received '{(ArgType)arg}'");
            return defaultValue;
        }
    }
    private ErisRect2 ReadRect2(ErisRect2 defaultValue)
    {
        if(!DrawBuffer.TryReadByte(out byte arg)) return defaultValue;
        switch ((ArgType)arg)
        {
            case ArgType.Null:
            return defaultValue;
            case ArgType.Rect2:
            return DrawBuffer.TryReadRect2(out var value) ? value : defaultValue;
            case ArgType.Rect2Lerp:
            return DrawBuffer.TryReadTwoRect2(out var a, out var b) ? ErisMath.Lerp(a, b, Weight) : defaultValue;
            default:
            ErisEngine.LogError($"Render buffer expected a rect 2, received '{(ArgType)arg}'");
            return defaultValue;
        }
    }
    private void Write(Command command)
    {
        DrawBuffer.WriteByte((byte)command);
    }
    private void Write(ArgType argType)
    {
        DrawBuffer.WriteByte((byte)argType);
    }
    private void Write(int value)
    {
        Write(ArgType.I32);
        DrawBuffer.WriteI32(value);
    }
    private void Write(double value)
    {
        Write(ArgType.F64);
        DrawBuffer.WriteF64(value);
    }
    private void Write(double a, double b)
    {
        Write(ArgType.F64Lerp);
        DrawBuffer.WriteF64(a);
        DrawBuffer.WriteF64(b);
    }
    private void Write(ErisVec2 value)
    {
        Write(ArgType.Vec2);
        DrawBuffer.WriteF64(value.X);
        DrawBuffer.WriteF64(value.Y);
    }
    private void Write(ErisVec2 a, ErisVec2 b)
    {
        Write(ArgType.Vec2Lerp);
        DrawBuffer.WriteF64s([a.X,a.Y,b.X,b.Y]);
    }
    private void Write(ErisRect2 value)
    {
        Write(ArgType.Rect2);
        DrawBuffer.WriteF64s([value.Position.X, value.Position.Y, value.Size.X, value.Size.Y]);
    }
    private void Write(ErisRect2 a, ErisRect2 b)
    {
        Write(ArgType.Rect2Lerp);
        DrawBuffer.WriteF64s([
            a.Position.X, a.Position.Y, a.Size.X, a.Size.Y,
            b.Position.X, b.Position.Y, b.Size.X, b.Size.Y,
        ]);
    }
    private void WriteNull()
    {
        DrawBuffer.WriteByte((byte)ArgType.Null);
    }
    private void DrawSprite()
    {
        // Required pointer to texture
        if(!DrawBuffer.TryReadI64(out long th))
        {
            ErisEngine.LogError("oops");
            return;
        }
        nint textureHandle = (nint)th;
        SDL.GetTextureSize(textureHandle, out float w, out float h);
        var destRect = ReadRect2(new(0,0,w,h));
        destRect = destRect.TranslateAndScale(RenderOffset, RenderScale);
        var srcRect = ReadRect2(new(0,0,w,h));
        var angle = ReadF64(0);
        var origin = ReadVec2(ErisVec2.Zero) * RenderScale;
        var flipMode = (SDL.FlipMode)ReadI32(0);
        if(ErisEngine.HasError) return;
        SDL.RenderTextureRotated(0, 
            textureHandle,
            srcRect.ToSdlRect(),
            destRect.ToSdlRect(),
            angle, 
            origin.ToSdlPoint(),
            flipMode);
    }
    private void DrawSpriteAnimated()
    {
        // // Required pointer to texture
        // if(!DrawBuffer.TryReadI64(out long th))
        // {
        //     ErisEngine.LogError("oops");
        //     return;
        // }
        // nint textureHandle = (nint)th;
        // SDL.GetTextureSize(textureHandle, out float w, out float h);
        // var destRect = ReadRect2(new(0,0,w,h));
        // var srcRect = ReadRect2(new(0,0,w,h));
        // var angle = ReadF64(0);
        // var origin = ReadVec2(ErisVec2.Zero);
        // var flipMode = (SDL.FlipMode)ReadI32(0);
        // if(ErisEngine.HasError) return;
        // SDL.RenderTextureRotated(0, 
        //     textureHandle,
        //     srcRect.ToSdlRect(),
        //     destRect.ToSdlRect(),
        //     angle, 
        //     origin.ToSdlPoint(),
        //     flipMode);
    }
    public void Draw()
    {
        DrawBuffer.Reset();
        Weight = ErisEngine.DeltaTime / ErisEngine.FrameTimeRemaining;
        while (!ErisEngine.HasError && DrawBuffer.TryReadByte(out byte b))
        {
            Command command = (Command)b;
            switch (command)
            {
                case Command.SetOffset:
                RenderOffset = ReadVec2(ErisVec2.Zero);
                break;
                case Command.SetScale:
                RenderScale = ReadVec2(ErisVec2.Zero);
                break;
                case Command.DrawSprite:
                DrawSprite();
                break;
                case Command.DrawSpriteAnimated:
                DrawSpriteAnimated();
                break;
                case Command.DrawLine:
                break;
                case Command.DrawRect:
                break;
                default:
                break;
            }
        }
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
        ErisVec2? originNext = null
    )
    {
        if(!CanWrite) return;
        Write(Command.DrawSprite);
        DrawBuffer.WriteI64(textureHandle);
        SDL.GetTextureSize(textureHandle, out float w, out float h);
        size ??= new(w,h);
        ErisRect2 destRect = new(x, y, size.Value.X, size.Value.Y);
        if(destRectNext is null) Write(destRect);
        else Write(destRect, destRectNext.Value);
        if(srcRect is null) WriteNull();
        else if(srcRectNext is null) Write(srcRect.Value);
        else Write(srcRect.Value, srcRectNext.Value);
        if(angleNext is null) Write(angle);
        else Write(angle, angleNext.Value);
        if(origin is null) WriteNull();
        else if(originNext is null) Write(origin.Value);
        else Write(origin.Value, originNext.Value);
        SDL.FlipMode flipMode = SDL.FlipMode.None;
        if(hFlip) flipMode |= SDL.FlipMode.Horizontal;
        if(vFlip) flipMode |= SDL.FlipMode.Vertical;
        Write((int)flipMode);
    }
}