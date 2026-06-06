using Eris.App;
using Eris.Input;
using Eris.Logging;
using Eris.Renderer;
using SDL3;

namespace Eris;

public static class ErisEngine
{
    public static bool HasError{get; private set;}
    private static ErisLogger Logger = new();
    public static void SetLogger(ErisLogger logger){Logger = logger;}
    public static void Log(params object?[] objects){Logger.Log(objects);}
    public static void LogWarning(params object?[] objects){Logger.LogWarning(objects);}
    public static void LogError(params object?[] objects)
    {
        HasError = true;
        Logger.LogError(objects);
        Quit();
    }
    private static readonly Stack<Action> CleanupStack = new();
    public static ErisInput Input{get; private set;} = null!;
    public static int Tickrate{get; private set;} = 60;
    public static ErisRenderer Renderer{get; private set;} = new ErisRenderer();
    public static void SetRenderer(ErisRenderer renderer){
        if(!IsRunning) Renderer = renderer;
        else LogError("Cannot change renderer while engine is running");
    }
    public static bool IsRunning{get; private set;}
    public static double DeltaTime{get; private set;}
    public static double FrameTime{get; private set;}
    public static double FrameTimeRemaining{get; private set;}
    private static bool Init(IErisApp app)
    {
        List<Action> initList = [
            Renderer.Init,
            ()=>CleanupStack.Push(Renderer.Cleanup),
            ()=>Input = ErisInput.New(out _),
            app.Init,
            ()=>CleanupStack.Push(app.Cleanup),
        ];
        foreach (var action in initList)
        {
            action();
            if (HasError)
            {
                Cleanup();
                return false;
            }
        }
        return true;
    }
    private static void Cleanup()
    {
        while(CleanupStack.TryPop(out Action? result)) result();
    }
    public static double GetCurrentTime()
    {
        return SDL.GetPerformanceCounter() / (double)SDL.GetPerformanceFrequency();
    }
    public static void Run(IErisApp app)
    {
        IsRunning = true;
        if(!Init(app)) return;
        double CurrentTime = GetCurrentTime();
        DeltaTime = 1 / (double)Tickrate;
        while (IsRunning)
        {
            Input.Poll();
            double newTime = GetCurrentTime();
            FrameTime = newTime - CurrentTime;
            CurrentTime = newTime;
            FrameTimeRemaining += FrameTime;
            while(FrameTimeRemaining >= DeltaTime)
            {
                app.Update();
                FrameTimeRemaining -= DeltaTime;
            }
            Renderer.BeginRender();
            app.Draw();
            Renderer.EndRender();
        }
        Cleanup();
    }
    public static void Quit(){IsRunning = false;}
}
