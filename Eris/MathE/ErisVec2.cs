using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using SDL3;

namespace Eris.MathE;

public readonly struct ErisVec2
{
    public double X{get; init;}
    public double Y{get; init;}
    public ErisVec2(){}
    public ErisVec2(double x, double y){X = x; Y = y;}
    public static readonly ErisVec2 Zero = new(0, 0);
    public static readonly ErisVec2 One = new(1, 1);
    public static readonly ErisVec2 Left = new(-1, 0);
    public static readonly ErisVec2 Right = new(1, 0);
    public static readonly ErisVec2 Up = new(0, -1);
    public static readonly ErisVec2 Down = new(0, 1);
    public static ErisVec2 operator -(ErisVec2 value)=>new(-value.X,-value.Y);
    public static ErisVec2 operator +(ErisVec2 left, ErisVec2 right)=>new(left.X + right.X, left.Y + right.Y);
    public static ErisVec2 operator -(ErisVec2 left, ErisVec2 right)=>new(left.X - right.X, left.Y - right.Y);
    public static ErisVec2 operator *(ErisVec2 left, ErisVec2 right)=>new(left.X * right.X, left.Y * right.Y);
    public static ErisVec2 operator /(ErisVec2 left, ErisVec2 right)=>new(left.X / right.X, left.Y / right.Y);
    public static ErisVec2 operator *(ErisVec2 left, double right)=>new(left.X * right, left.Y * right);
    public static ErisVec2 operator /(ErisVec2 left, double right)=>new(left.X / right, left.Y / right);
    public static bool operator == (ErisVec2 left, ErisVec2 right)=>left.X == right.X && left.Y == right.Y;
    public static bool operator != (ErisVec2 left, ErisVec2 right)=>left.X != right.X || left.Y != right.Y;
    public static implicit operator ErisVec2(ErisVec2I value) => new(value.X, value.Y);
    public static ErisVec2 FromAngle(double angle)
    {
        double y = Math.Sin(angle);
        double x = Math.Cos(angle);
        return new(x,y);
    }
    public double GetLengthSquared()
    {
        return X * X + Y * Y;
    }
    public double GetLength()
    {
        return Math.Sqrt(GetLengthSquared());
    }
    public double GetAngle()
    {
        return ErisMath.Atan2(Y, X);
    }
    public bool IsNonzero()
    {
        return GetLengthSquared() > ErisMath.EPSILON;
    }
    public ErisVec2 Normalized()
    {
        double lenSq = GetLengthSquared();
        if(lenSq > ErisMath.EPSILON) return this / Math.Sqrt(lenSq);
        else return Zero;
    }
    public ErisVec2I FloorToInt()
    {
        double x = Math.Floor(X);
        double y = Math.Floor(Y);
        return new((int)x,(int)y);
    }
    public ErisVec2I CeilToInt()
    {
        double x = Math.Ceiling(X);
        double y = Math.Ceiling(Y);
        return new((int)x,(int)y);
    }
    public SDL.FPoint ToSdlPoint()
    {
        return new(){X = (float)X, Y = (float)Y};
    }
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