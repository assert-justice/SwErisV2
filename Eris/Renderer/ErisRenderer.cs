using Eris.MathE;
using SDL3;

namespace Eris.Renderer;

public class ErisRenderer
{
    public ErisTextureManager TextureManager{get; private set;} = null!;
    // private ErisDrawBuffer DrawBuffer = null!;
    private nint Window;
    public string WindowName{get; private set;} = "Eris Engine";
    public ErisVec2I WindowSize{get; private set;} = new(800, 600);
    public SDL.WindowFlags WindowFlags{get; private set;}
    public bool IsFullscreen{get; private set;}
    public nint Handle{get; private set;}
    public ErisRect2 ViewportTransform{get; private set;}
    public void SetViewport(ErisRect2 rect){ViewportTransform = rect;}
    public void ResetViewport(){ViewportTransform = new(ErisVec2.Zero, WindowSize);}
    private readonly Stack<Action> CleanupStack = new();
    // public ErisDrawApi GetDrawApi()
    // {
    //     return new(DrawBuffer);
    // }
    public void Init()
    {
        if (!SDL.Init(SDL.InitFlags.Video | SDL.InitFlags.Gamepad))
        {
            ErisEngine.LogError($"SDL could not initialize: {SDL.GetError()}");
            return;
        }
        CleanupStack.Push(SDL.Quit);
        if (!SDL.CreateWindowAndRenderer(WindowName, WindowSize.X, WindowSize.Y, 0, out Window, out var renderer))
        {
            ErisEngine.LogError($"Error creating window and rendering: {SDL.GetError()}");
            return;
        }
        CleanupStack.Push(()=>SDL.DestroyWindow(Window));
        CleanupStack.Push(()=>SDL.DestroyRenderer(Handle));
        if (!TTF.Init())
        {
            ErisEngine.LogError($"Error initializing font renderer: {SDL.GetError()}");
            return;
        }
        CleanupStack.Push(TTF.Quit);
        Handle = renderer;
        SDL.SetRenderVSync(Handle, 1);
        SDL.SetDefaultTextureScaleMode(Handle, SDL.ScaleMode.Nearest);
        TextureManager = new(Handle);
        CleanupStack.Push(TextureManager.Cleanup);
        // DrawBuffer = new();
    }
    // public void InitHeadless()
    // {
    //     if (!SDL.Init(0))
    //     {
    //         ErisEngine.LogError($"SDL could not initialize: {SDL.GetError()}");
    //         return;
    //     }
    //     CleanupStack.Push(SDL.Quit);
    //     if (!SDL.CreateWindowAndRenderer(WindowName, WindowSize.X, WindowSize.Y, SDL.WindowFlags.Hidden, out Window, out var renderer))
    //     {
    //         ErisEngine.LogError($"Error creating window and rendering: {SDL.GetError()}");
    //         return;
    //     }
    //     Handle = renderer;
    //     CleanupStack.Push(()=>SDL.DestroyWindow(Window));
    //     CleanupStack.Push(()=>SDL.DestroyRenderer(Handle));
    //     SDL.SetRenderVSync(Handle, 1);
    //     SDL.SetDefaultTextureScaleMode(Handle, SDL.ScaleMode.Nearest);
    //     TextureManager = new(Handle);
    //     CleanupStack.Push(TextureManager.Cleanup);
    //     DrawBuffer = new();
    // }
    public void Cleanup()
    {
        while(CleanupStack.TryPop(out Action? result)) result();
    }
    public void SetWindow(string? name = null, ErisVec2I? size = null, SDL.WindowFlags windowFlags = 0)
    {
        if(Window == 0)
        {
            if(name is not null) WindowName = name;
            if(size is not null) WindowSize = size.Value;
            WindowFlags = windowFlags;
            return;
        }
        ErisEngine.LogError("Setting the size of the window is not yet implemented");
    }
    public void BeginRender()
    {
        SDL.RenderClear(Handle);
        // SDL.RenderPresent(Handle);
    }
    public void EndRender()
    {
        // DrawBuffer.Draw();
        SDL.RenderPresent(Handle);
    }
    public void Clear()
    {
        SDL.RenderClear(Handle);
    }
    public void SetTarget(ErisTexture? texture = null)
    {
        SDL.SetRenderTarget(Handle, texture?.Handle ?? 0);
    }
    public void SetDrawColor(ErisColor color)
    {
        SDL.SetRenderDrawColor(Handle, color.R, color.G, color.B, color.A);
    }
}