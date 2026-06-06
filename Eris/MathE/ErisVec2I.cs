using System.Diagnostics.CodeAnalysis;

namespace Eris.MathE;

public readonly struct ErisVec2I
{
    public int X{get; init;}
    public int Y{get; init;}
    public ErisVec2I(){}
    public ErisVec2I(int x, int y){X = x; Y = y;}
    public static readonly ErisVec2I Zero = new(0, 0);
    public static readonly ErisVec2I One = new(1, 1);
    public static readonly ErisVec2I Left = new(-1, 0);
    public static readonly ErisVec2I Right = new(1, 0);
    public static readonly ErisVec2I Up = new(0, -1);
    public static readonly ErisVec2I Down = new(0, 1);
    public static ErisVec2I operator +(ErisVec2I left, ErisVec2I right)=>new(left.X + right.X, left.Y + right.Y);
    public static ErisVec2I operator -(ErisVec2I left, ErisVec2I right)=>new(left.X - right.X, left.Y - right.Y);
    public static ErisVec2I operator *(ErisVec2I left, ErisVec2I right)=>new(left.X * right.X, left.Y * right.Y);
    public static ErisVec2I operator /(ErisVec2I left, ErisVec2I right)=>new(left.X / right.X, left.Y / right.Y);
    public static ErisVec2I operator *(ErisVec2I left, int right)=>new(left.X * right, left.Y * right);
    public static ErisVec2I operator /(ErisVec2I left, int right)=>new(left.X / right, left.Y / right);
    public static bool operator == (ErisVec2I left, ErisVec2I right)=>left.X == right.X && left.Y == right.Y;
    public static bool operator != (ErisVec2I left, ErisVec2I right)=>left.X != right.X || left.Y != right.Y;
    public static explicit operator ErisVec2I(ErisVec2 value) => new((int)value.X, (int)value.Y);
    public override bool Equals([NotNullWhen(true)] object? obj)
    {
        return obj is ErisVec2I vec && X == vec.X && Y == vec.Y;
    }
    public override string ToString()
    {
        return $"({X},{Y})";
    }
    public override int GetHashCode()
    {
        return ToString().GetHashCode();
    }
}