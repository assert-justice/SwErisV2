using Eris.MathE;

namespace Eris.Data;

public class ErisDataWriteApi
{
    private readonly Func<ErisDataBuffer> GetBuffer;
    public ErisDataWriteApi(Func<ErisDataBuffer> getBuffer)
    {
        GetBuffer = getBuffer;
    }
    public void Write(byte value)
    {
        GetBuffer().WriteByte(value);
    }
    public void Write(byte[] value)
    {
        GetBuffer().WriteBytes(value);
    }
    public void Write(int value)
    {
        GetBuffer().WriteI32(value);
    }
    public void Write(int[] value)
    {
        GetBuffer().WriteI32s(value);
    }
    public void Write(long[] value)
    {
        GetBuffer().WriteI64s(value);
    }
    public void Write(float[] value)
    {
        GetBuffer().WriteF32s(value);
    }
    public void Write(double[] value)
    {
        GetBuffer().WriteF64s(value);
    }
    public void Write(ErisVec2 value)
    {
        GetBuffer().WriteVec2(value);
    }
    public void Write(ErisVec2[] value)
    {
        GetBuffer().WriteVec2s(value);
    }
    public void Write(ErisRect2 value)
    {
        GetBuffer().WriteRect2(value);
    }
    public void Write(ErisRect2[] value)
    {
        GetBuffer().WriteRect2s(value);
    }
}