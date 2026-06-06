using Eris.MathE;
using SDL3;

namespace Eris.Renderer;

public readonly struct ErisColor
{
    public byte R{get; init;}
    public byte G{get; init;}
    public byte B{get; init;}
    public byte A{get; init;}
    public ErisColor(byte r, byte g, byte b, byte a = 255)
    {
        R = r; G = g; B = b; A = a;
    }
    public SDL.Color ToSdlColor()
    {
        return new(){R=R,G=G,B=B,A=A};
    }
    public int ToInt()
    {
        int res = 0;
        res |= A;
        res |= B << 8;
        res |= G << 16;
        res |= R << 24;
        return res;
    }
    public static ErisColor FromDoubles(double r, double g, double b, double a = 1)
    {
        return new()
        {
            R = (byte)ErisMath.RoundToInt(r * 255),
            G = (byte)ErisMath.RoundToInt(g * 255),
            B = (byte)ErisMath.RoundToInt(b * 255),
            A = (byte)ErisMath.RoundToInt(a * 255),
        };
    }
    public static int SdlColorToInt(SDL.Color color)
    {
        int res = 0;
        res |= color.A;
        res |= color.B << 8;
        res |= color.G << 16;
        res |= color.R << 24;
        return res;
    }
    public static ErisColor Black{get => new(0, 0, 0);}
    public static ErisColor White{get => new(255, 255, 255);}
    public static ErisColor Red{get => new(255, 0, 0);}
    public static ErisColor Green{get => new(0, 255, 0);}
    public static ErisColor Blue{get => new(0, 0, 255);}
}