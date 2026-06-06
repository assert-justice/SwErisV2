using SDL3;

namespace Eris.MathE;

public readonly struct ErisRect2
{
    public ErisVec2 Position{get; init;}
    public ErisVec2 Size{get; init;}
    public double Left{get => Position.X;}
    public double Right{get => Position.X + Size.X;}
    public double Top{get => Position.Y;}
    public double Bottom{get => Position.Y + Size.Y;}
    public ErisVec2 Center{get => Position + Size * 0.5;}
    public ErisRect2(double x, double y, double w, double h)
    {
        Position = new(x,y);
        Size = new(w,h);
    }
    public ErisRect2(ErisVec2 position, ErisVec2 size)
    {
        Position = position;
        Size = size;
    }
    public bool Contains(ErisVec2 point)
    {
        if(point.X < Position.X || point.X > Position.X + Size.X) return false;
        if(point.Y < Position.Y || point.Y > Position.Y + Size.Y) return false;
        return true;
    }
    public bool Contains(ErisRect2 rect)
    {
        return Contains(rect.Position) && Contains(rect.Position + rect.Size);
    }
    public bool Overlaps(ErisRect2 rect)
    {
        if(rect.Left > Right) return false;
        if(rect.Right < Left) return false;
        if(rect.Top > Bottom) return false;
        if(rect.Bottom < Top) return false;
        return true;
    }
    // Todo: implement this
    // public bool OverlapsCircle(ErisVec2 point, double radius)
    // {
    //     // circle equation: x*x + y*y = r*r
    //     // x =  +/-sqrt(r*r - y*y)
    //     // if r*r - y*y < 0 there are no solutions
    //     var rect = Translate(point * -1);
    //     double rsq = radius * radius;
    //     if(rsq - Top * Top >= 0)
    //     {
    //         if()
    //     }
    // }
    public ErisRect2 Translate(ErisVec2 vector)
    {
        return new(Position + vector, Size);
    }
    public ErisRect2 TranslateAndScale(ErisRect2 rect)
    {
        return new(Position + rect.Position, Size * rect.Size);
    }
    public ErisRect2 TranslateAndScale(ErisVec2 position, ErisVec2 scale)
    {
        return new(Position + position, Size * scale);
    }
    public ErisRect2 Centered(ErisVec2 center)
    {
        return Centered(center, Size);
        // return new(center - rect.Size * 0.5, rect.Size);
    }
    public SDL.FRect ToSdlRect()
    {
        return new()
        {
            X = (float)Position.X,
            Y = (float)Position.Y,
            W = (float)Size.X,
            H = (float)Size.Y,
        };
    }
    public static ErisRect2 Centered(ErisVec2 center, ErisVec2 size)
    {
        return new(center - size * 0.5, size);
    }
    public static ErisRect2 FromEdges(double left, double right, double top, double bottom)
    {
        double width = right - left;
        double height = bottom - top;
        return new(left, top, width, height);
    }
    // public ErisRe
    public override string ToString()
    {
        return $"({Position},{Size})";
    }
}