using Eris.Data;
using Eris.Logging;
using Eris.MathE;

namespace Eris.Input;

public class ErisInputBuffer
{
    public enum BufferMode
    {
        None = 0,
        Read = 1,
        Write = 2,
        ReadWrite = 3,
    }
    private readonly ErisDataBuffer DataBuffer;
    public BufferMode Mode;
    private ErisInputBuffer(ErisDataBuffer dataBuffer)
    {
        DataBuffer = dataBuffer;
    }
    private void SetMode(BufferMode mode){Mode = mode;}
    private static void ReadError()
    {
        ErisEngine.LogError("Tried to read from input buffer while in write mode");
    }
    private static void WriteError()
    {
        ErisEngine.LogError("Tried to write to input buffer while in read mode");
    }
    public bool CanRead()
    {
        return (Mode & BufferMode.Read) == BufferMode.Read;
    }
    public bool CanWrite()
    {
        return (Mode & BufferMode.Read) == BufferMode.Read;
    }
    public nint BytesRemaining()
    {
        return DataBuffer.BytesRemaining();
    }
    public bool TryPeekByte(out byte value)
    {
        if(!CanRead()){value = default; ReadError(); return false;}
        return DataBuffer.TryPeekByte(out value);
    }
    public bool TryReadByte(out byte value)
    {
        if(!CanRead()){value = default; ReadError(); return false;}
        return DataBuffer.TryReadByte(out value);
    }
    public bool TryReadI32(out int value)
    {
        if(!CanRead()){value = default; ReadError(); return false;}
        return DataBuffer.TryReadI32(out value);
    }
    public bool TryReadI64(out long value)
    {
        if(!CanRead()){value = default; ReadError(); return false;}
        return DataBuffer.TryReadI64(out value);
    }
    public bool TryReadF32(out float value)
    {
        if(!CanRead()){value = default; ReadError(); return false;}
        return DataBuffer.TryReadF32(out value);
    }
    public bool TryReadF64(out double value)
    {
        if(!CanRead()){value = default; ReadError(); return false;}
        return DataBuffer.TryReadF64(out value);
    }
    public bool TryReadF64s(int length, out double[] value)
    {
        if(!CanRead()){value = default!; ReadError(); return false;}
        return DataBuffer.TryReadF64s(length, out value);
    }
    public bool TryReadVec2(out ErisVec2 value)
    {
        if(!CanRead()){value = default; ReadError(); return false;}
        return DataBuffer.TryReadVec2(out value);
    }
    public bool TryReadVec2s(int length, out ErisVec2[] value)
    {
        if(!CanRead()){value = default!; ReadError(); return false;}
        return DataBuffer.TryReadVec2s(length, out value);
    }
    public bool TryReadRect2(out ErisRect2 value)
    {
        if(!CanRead()){value = default; ReadError(); return false;}
        return DataBuffer.TryReadRect2(out value);
    }
    public bool TryReadRect2s(int length, out ErisRect2[] value)
    {
        if(!CanRead()){value = default!; ReadError(); return false;}
        return DataBuffer.TryReadRect2s(length, out value);
    }
    public void Write(byte value)
    {
        if(!CanWrite()){WriteError(); return;}
        DataBuffer.WriteByte(value);
    }
    public void Write(byte[] value)
    {
        if(!CanWrite()){WriteError(); return;}
        DataBuffer.WriteBytes(value);
    }
    public void Write(int value)
    {
        if(!CanWrite()){WriteError(); return;}
        DataBuffer.WriteI32(value);
    }
    public void Write(int[] value)
    {
        if(!CanWrite()){WriteError(); return;}
        DataBuffer.WriteI32s(value);
    }
    public void Write(long[] value)
    {
        if(!CanWrite()){WriteError(); return;}
        DataBuffer.WriteI64s(value);
    }
    public void Write(float[] value)
    {
        if(!CanWrite()){WriteError(); return;}
        DataBuffer.WriteF32s(value);
    }
    public void Write(double[] value)
    {
        if(!CanWrite()){WriteError(); return;}
        DataBuffer.WriteF64s(value);
    }
    public void Write(ErisVec2 value)
    {
        if(!CanWrite()){WriteError(); return;}
        DataBuffer.WriteVec2(value);
    }
    public void Write(ErisVec2[] value)
    {
        if(!CanWrite()){WriteError(); return;}
        DataBuffer.WriteVec2s(value);
    }
    public void Write(ErisRect2 value)
    {
        if(!CanWrite()){WriteError(); return;}
        DataBuffer.WriteRect2(value);
    }
    public void Write(ErisRect2[] value)
    {
        if(!CanWrite()){WriteError(); return;}
        DataBuffer.WriteRect2s(value);
    }
    public static ErisInputBuffer New(ErisDataBuffer dataBuffer, out Action<BufferMode> setMode)
    {
        ErisInputBuffer res = new(dataBuffer);
        setMode = res.SetMode;
        return res;
    }
}