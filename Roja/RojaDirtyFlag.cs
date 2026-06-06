namespace Roja;

public class RojaDirtyFlag
{
    private ulong LastCount = ulong.MaxValue;
    private readonly RojaNode Data = RojaNode.NewDict();
    public RojaDirtyFlag(){}
    public RojaDirtyFlag(RojaNode data){Data = data;}
    public bool IsDirty(){return LastCount != Data.WriteCount;}
    public RojaNode GetData(bool clearFlag = true)
    {
        if(clearFlag) MarkClean();
        return Data;
    }
    public void SetData(RojaNode data)
    {
        Data.SetData(data);
    }
    public void SetDirty(){LastCount = ulong.MaxValue;}
    public void MarkClean(){LastCount = Data.WriteCount;}
}
