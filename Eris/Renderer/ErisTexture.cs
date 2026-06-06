using Eris.MathE;
using SDL3;

namespace Eris.Renderer;

public class ErisTexture
{
    public readonly nint Handle;
    public readonly ErisVec2 Size;
    private ErisTexture(nint handle)
    {
        Handle = handle;
        SDL.GetTextureSize(Handle, out float w, out float h);
        Size = new(w, h);
    }
    public static ErisTexture GetRenderTexture(int width, int height)
    {
        if(ErisEngine.Renderer is null) throw new Exception("Renderer not initialized");
        nint handle = SDL.CreateTexture(ErisEngine.Renderer.Handle, SDL.PixelFormat.RGBA8888, SDL.TextureAccess.Target, width, height);
        ErisEngine.Renderer.TextureManager.AddTextureHandle(handle);
        return new(handle);
    }
    public static ErisTexture GetColoredTexture(int width, int height, ErisColor color)
    {
        if(ErisEngine.Renderer is null) throw new Exception("Renderer not initialized");
        nint surface = SDL.CreateSurface(width, height, SDL.PixelFormat.RGBA8888);
        SDL.Rect rect = new()
        {
            X = 0,
            Y = 0,
            W = width,
            H = height,
        };
        uint c = SDL.MapSurfaceRGBA(surface, color.R, color.G, color.B, color.A);
        SDL.FillSurfaceRect(surface, rect, c);
        nint handle = SDL.CreateTextureFromSurface(ErisEngine.Renderer.Handle, surface);
        ErisEngine.Renderer.TextureManager.AddTextureHandle(handle);
        SDL.DestroySurface(surface);
        return new(handle);
    }
    public static bool TryFromPath(string filepath, out ErisTexture texture)
    {
        texture = default!;
        if(ErisEngine.Renderer is null) return false;
        if(!ErisEngine.Renderer.TextureManager.TryGetTexture(filepath, out nint handle)) return false;
        texture = new(handle);
        return true;
    }
    public static bool TryFromPath(string filepath, out ErisTexture texture, out nint surfaceHandle)
    {
        texture = default!;
        surfaceHandle = default;
        if(ErisEngine.Renderer is null) return false;
        if(!ErisEngine.Renderer.TextureManager.TryGetTexture(filepath, out nint textureHandle, out surfaceHandle)) return false;
        texture = new(textureHandle);
        return true;
    }
    public static bool TryFromPath(string filepath, nint palletHandle, out ErisTexture texture)
    {
        texture = default!;
        if(ErisEngine.Renderer is null) return false;
        if(!ErisEngine.Renderer.TextureManager.TryGetTextureWithPallet(filepath, palletHandle, out nint handle)) return false;
        texture = new(handle);
        return true;
    }
    public void Draw(ErisVec2 position,
        ErisVec2? size = null,
        ErisRect2? sourceRect = null,
        ErisVec2? origin = null,
        double angle = 0,
        bool hFlip = false,
        bool vFlip = false)
    {
        size ??= Size;
        ErisRect2 destRect = new(position, size.Value);
        sourceRect ??= destRect;
        if(origin is null) origin = ErisVec2.Zero;
        else origin *= ErisEngine.Renderer.ViewportTransform.Size;
        destRect = destRect.TranslateAndScale(ErisEngine.Renderer.ViewportTransform).Translate(-origin.Value);
        SDL.FlipMode flipMode = SDL.FlipMode.None;
        if(hFlip) flipMode |= SDL.FlipMode.Horizontal;
        if(vFlip) flipMode |= SDL.FlipMode.Vertical;
        SDL.RenderTextureRotated(ErisEngine.Renderer.Handle, 
            Handle, 
            sourceRect.Value.ToSdlRect(), 
            destRect.ToSdlRect(),
            ErisMath.RadToDeg(angle),
            origin.Value.ToSdlPoint(),
            flipMode);
    }
    public void Draw(double x, double y,
        ErisVec2? size = null,
        ErisRect2? sourceRect = null,
        ErisVec2? origin = null,
        double angle = 0,
        bool hFlip = false,
        bool vFlip = false)
    {
        size ??= Size;
        ErisRect2 destRect = new(new(x,y), size.Value);
        sourceRect ??= destRect;
        if(origin is null) origin = ErisVec2.Zero;
        else origin *= ErisEngine.Renderer.ViewportTransform.Size;
        destRect = destRect.TranslateAndScale(ErisEngine.Renderer.ViewportTransform).Translate(-origin.Value);
        SDL.FlipMode flipMode = SDL.FlipMode.None;
        if(hFlip) flipMode |= SDL.FlipMode.Horizontal;
        if(vFlip) flipMode |= SDL.FlipMode.Vertical;
        SDL.RenderTextureRotated(ErisEngine.Renderer.Handle, 
            Handle, 
            sourceRect.Value.ToSdlRect(), 
            destRect.ToSdlRect(),
            ErisMath.RadToDeg(angle),
            origin.Value.ToSdlPoint(),
            flipMode);
    }
    // public void Draw(double x, 
    //     double y,
    //     double? width = null,
    //     double? height = null,
    //     double sx = 0,
    //     double sy = 0,
    //     double? sw = null,
    //     double? sh = null,
    //     double ox = 0,
    //     double oy = 0,
    //     double angle = 0,
    //     bool hFlip = false,
    //     bool vFlip = false)
    // {
    //     // throw new NotImplementedException();
    //     width ??= Size.X;
    //     height ??= Size.Y;
    //     sw ??= width;
    //     sh ??= height;
    //     angle = ErisMath.RadToDeg(angle);
    //     var rect = ErisEngine.Renderer.ViewportTransform;
    //     x -= ox + rect.Position.X;
    //     y -= oy + rect.Position.Y;
    //     SDL.FRect sourceRect = new()
    //     {
    //         X = (float)sx,
    //         Y = (float)sy,
    //         W = (float)sw,
    //         H = (float)sh,
    //     };
    //     SDL.FRect displayRect = new()
    //     {
    //         X = (float)x,
    //         Y = (float)y,
    //         W = (float)width,
    //         H = (float)height,
    //     };
    //     SDL.FPoint origin = new()
    //     {
    //         X = (float) ox,
    //         Y = (float) oy,
    //     };
    //     SDL.FlipMode flipMode = SDL.FlipMode.None;
    //     if(hFlip) flipMode |= SDL.FlipMode.Horizontal;
    //     if(vFlip) flipMode |= SDL.FlipMode.Vertical;
    //     SDL.RenderTextureRotated(ErisEngine.Renderer.Handle, 
    //         Handle,
    //         sourceRect,
    //         displayRect,
    //         angle,
    //         origin,
    //         flipMode);
    // }
}