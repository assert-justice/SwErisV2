using Eris.Data;

namespace SpoonWitch.Game.Entity;

public abstract class SwEntityBinding
{
    public class TypedBinding<T>(Action<T, T> drawAction) : SwEntityBinding where T: ISwEntityData, new()
    {
        private readonly T LastData = new();
        private readonly T NextData = new();
        private readonly Action<T,T> DrawAction = drawAction;

        public override void Update(ErisDataBuffer lastBuffer, ErisDataBuffer nextBuffer)
        {
            LastData.Read(lastBuffer);
            LastData.Update();
            LastData.Write(nextBuffer);
        }
        public override void Draw(ErisDataBuffer lastBuffer, ErisDataBuffer nextBuffer)
        {
            // Todo: check for deasync
            LastData.Read(lastBuffer);
            NextData.Read(nextBuffer);
            // Todo: check for deasync again
            DrawAction(LastData, NextData);
        }
    }
    public abstract void Update(ErisDataBuffer lastBuffer, ErisDataBuffer nextBuffer);
    public abstract void Draw(ErisDataBuffer lastBuffer, ErisDataBuffer nextBuffer);
}