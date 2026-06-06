namespace Roja;

public abstract class RojaClass
{
    public readonly RojaNode Data;
    private readonly RojaDirtyFlag DirtyFlag;
    public RojaClass(RojaNode? data)
    {
        Data = data ?? RojaNode.NewDict();
        DirtyFlag = new(Data);
    }
    public bool HasProperty(string propertyName)
    {
        return Data.GetField(propertyName) is not null;
    }
    public bool IsDirty(){return DirtyFlag.IsDirty();}
    public void MarkClean(){DirtyFlag.MarkClean();}

    public RojaNode ToRoja()
    {
        return Data;
    }
}
