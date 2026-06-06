using Eris;
using Eris.Data;
using Eris.Renderer;
using SpoonWitch.Game.Camera;
using SpoonWitch.Game.Entity;
using SpoonWitch.Game.GameUI.Hud;

namespace SpoonWitch.Game;

public class SwGame
{
    private static readonly List<SwEntityBinding> Bindings = [];
    public static void AddBinding(SwEntityBinding binding){Bindings.Add(binding);}
    public static readonly SwHud Hud = new();
    public static readonly SwCamera Camera = new();
    public ErisDataBuffer LastGameState{get; private set;} = new();
    public ErisDataBuffer NextGameState{get; private set;} = new();
    public void Update()
    {
        (LastGameState, NextGameState) = (NextGameState, LastGameState);
        LastGameState.Reset();
        NextGameState.Clear();
        while(LastGameState.BytesRemaining() > 0)
        {
            int start = LastGameState.Head;
            if (!LastGameState.TryReadI32(out int idx))
            {
                ErisEngine.LogError("oops");
                return;
            }
            NextGameState.WriteI32(idx);
            NextGameState.WriteI32(start);
            Bindings[idx].Update(LastGameState, NextGameState);
            if(ErisEngine.HasError) return;
        }
    }
    public void Draw()
    {
        Camera.Begin();
        LastGameState.Reset();
        NextGameState.Reset();
        while(LastGameState.BytesRemaining() > 0)
        {
            if (!LastGameState.TryReadI32(out int idx))
            {
                ErisEngine.LogError("oops");
                return;
            }
            Bindings[idx].Draw(LastGameState, NextGameState);
        }
        Camera.End();
        Hud.Draw();
    }
}