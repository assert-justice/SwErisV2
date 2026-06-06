using Eris.Data;

namespace SpoonWitch.Game.Entity;

public interface ISwEntityData
{
    public int Id{get;}
    public int LastPtr{get;}
    public void Read(ErisDataBuffer buffer);
    public void Write(ErisDataBuffer buffer);
    public void Update();
    // public void Draw();
}