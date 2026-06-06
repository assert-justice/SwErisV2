namespace Eris.MathE;

public static class ErisMath
{
    public const double EPSILON = 0.001;
    public const double PI = Math.PI;
    public const double TAU = Math.PI * 2;
    public const double HALF_PI = Math.PI / 2;
    public static double DegToRad(double degrees)
    {
        return degrees / 360 * TAU;
    }
    public static double RadToDeg(double radians)
    {
        return radians / TAU * 360;
    }
    public static double Atan2(double y, double x)
    {
        return Math.Atan2(y, x);
    }
    public static int Mod(int x, int m) {
        return (x%m + m)%m;
    }
    public static int FloorToInt(double value){return (int)Math.Floor(value);}
    public static int CeilToInt(double value){return (int)Math.Ceiling(value);}
    public static int RoundToInt(double value){return (int)Math.Round(value);}
    public static double RoundAngle(double angle, int segments, double offset = 0)
    {
        double mul = segments / TAU;
        return Math.Round((angle + offset) * mul) * mul;
    }
    public static int RoundAngleToInt(double angle, int segments, double offset = 0)
    {
        double mul = segments / TAU;
        return Mod(RoundToInt((angle + offset) * mul), segments);
    }
    public static double Lerp(double start, double end, double weight)
    {
        return start + (end - start) * weight;
    }
    public static ErisVec2 Lerp(ErisVec2 start, ErisVec2 end, double weight)
    {
        return start + (end - start) * weight;
    }
    public static ErisRect2 Lerp(ErisRect2 start, ErisRect2 end, double weight)
    {
        var sPos = start.Position;
        var ePos = end.Position;
        var sSize = start.Size;
        var eSize = end.Size;
        return new(Lerp(sPos, ePos, weight), Lerp(sSize, eSize, weight));
    }
    // public static double AbsAverage(IEnumerable<double> values)
    // {
    //     double max = double.MinValue;
    //     double min = double.MaxValue;
    //     foreach (var value in values)
    //     {
    //         if(value > max){max = value;}
    //         if(value < min){min = value;}
    //     }
    //     double maxAbs = Math.Abs(max);
    //     double minAbs = Math.Abs(min);
    //     double totalAbs = maxAbs - minAbs;
    // }
}