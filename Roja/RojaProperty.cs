using System;

namespace Roja;

public class RojaProperty<T>
{
    public readonly string Name;
    private readonly RojaClass Parent;
    private RojaMaybe<T> Value_ = new RojaMaybe<T>.None();
    public T Value
    {
        get => GetValue();
        set
        {
            Value_ = new RojaMaybe<T>.Some(value);
            Data.SetData(ToRoja(value));
        }
    }
    private T GetValue()
    {
        if(Value_ is RojaMaybe<T>.Some some) return some.Value;
        var value = Data.Kind != RojaNode.ValueKind.Null ? ToValue(Data) : GetDefault();
        Value = value;
        return value;
    }
    private readonly RojaNode Data = new();
    private readonly RojaDirtyFlag DirtyFlag;
    private readonly Func<T> GetDefault;
    private readonly Func<T, RojaNode> ToRoja;
    private readonly Func<RojaNode, T> ToValue;
    public RojaProperty(RojaClass parent, string name, Func<T> getDefault, Func<T, RojaNode> toRoja, Func<RojaNode, T> toValue)
    {
        Parent = parent;
        Name = name;
        GetDefault = getDefault;
        ToRoja = toRoja;
        ToValue = toValue;
        if(Parent.Data.GetField(name) is RojaNode rojaNode) Value = ToValue(rojaNode);
        else Value = ToValue(new());
        DirtyFlag = new(Data);
    }
    public static RojaProperty<U> NewClass<U>(RojaClass parent, string name) where U : IRojaSerializable<U>, new()
    {
        static U toValue(RojaNode rojaNode)
        {
            if(U.TryToValue(rojaNode, out var value)) return value;
            return new();
        }
        return new(parent, name, ()=>new U(), value => value.ToRoja(), toValue);
    }
    public bool IsDirty(){return DirtyFlag.IsDirty();}
    public void MarkClean(){DirtyFlag.MarkClean();}
}
