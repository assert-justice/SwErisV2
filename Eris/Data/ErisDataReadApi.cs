using Eris.MathE;

namespace Eris.Data;

public class ErisDataReadApi
{
    private readonly Func<ErisDataBuffer> GetBuffer;
    public ErisDataReadApi(Func<ErisDataBuffer> getBuffer)
    {
        GetBuffer = getBuffer;
    }
    public nint BytesRemaining()
    {
        return GetBuffer().BytesRemaining();
    }
    public bool TryPeekByte(out byte value)
    {
        return GetBuffer().TryPeekByte(out value);
    }
    public bool TryReadByte(out byte value)
    {
        return GetBuffer().TryReadByte(out value);
    }
    public bool TryReadI32(out int value)
    {
        return GetBuffer().TryReadI32(out value);
    }
    public bool TryReadI64(out long value)
    {
        return GetBuffer().TryReadI64(out value);
    }
    public bool TryReadF32(out float value)
    {
        return GetBuffer().TryReadF32(out value);
    }
    public bool TryReadF64(out double value)
    {
        return GetBuffer().TryReadF64(out value);
    }
    public bool TryReadF64s(int length, out double[] value)
    {
        return GetBuffer().TryReadF64s(length, out value);
    }
    public bool TryReadVec2(out ErisVec2 value)
    {
        return GetBuffer().TryReadVec2(out value);
    }
    public bool TryReadVec2s(int length, out ErisVec2[] value)
    {
        return GetBuffer().TryReadVec2s(length, out value);
    }
    public bool TryReadRect2(out ErisRect2 value)
    {
        return GetBuffer().TryReadRect2(out value);
    }
    public bool TryReadRect2s(int length, out ErisRect2[] value)
    {
        return GetBuffer().TryReadRect2s(length, out value);
    }
}