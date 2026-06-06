namespace Eris.MathE;

public readonly struct ErisRect2I
{
    public ErisVec2I Position{get; init;}
    public ErisVec2I Size{get; init;}
    public int Left{get => Position.X;}
    public int Right{get => Position.X + Size.X;}
    public int Top{get => Position.Y;}
    public int Bottom{get => Position.Y + Size.Y;}
    public ErisRect2I(int x, int y, int w, int h)
    {
        Position = new(x,y);
        Size = new(w,h);
    }
    public ErisRect2I(ErisVec2I position, ErisVec2I size)
    {
        Position = position;
        Size = size;
    }
    public static ErisRect2I operator +(ErisRect2I left, ErisRect2I right)=>new(left.Position + right.Position, left.Size + right.Size);
    public static ErisRect2I operator -(ErisRect2I left, ErisRect2I right)=>new(left.Position - right.Position, left.Size - right.Size);
    public static ErisRect2I operator *(ErisRect2I left, ErisRect2I right)=>new(left.Position * right.Position, left.Size * right.Size);
    public static ErisRect2I operator /(ErisRect2I left, ErisRect2I right)=>new(left.Position / right.Position, left.Size / right.Size);
    public static ErisRect2I operator *(ErisRect2I left, int right)=>new(left.Position * right, left.Size * right);
    public static ErisRect2I operator /(ErisRect2I left, int right)=>new(left.Position / right, left.Size / right);
    public static ErisRect2I operator *(ErisRect2I left, ErisVec2I right)=>new(left.Position * right, left.Size * right);
    public static ErisRect2I operator /(ErisRect2I left, ErisVec2I right)=>new(left.Position / right, left.Size / right);
    public static implicit operator ErisRect2(ErisRect2I value) => new(value.Position, value.Size);
    public ErisRect2 Scale(double scale)
    {
        return new((ErisVec2)Position*scale, (ErisVec2)Size*scale);
    }
    public override string ToString()
    {
        return $"({Position},{Size})";
    }
}