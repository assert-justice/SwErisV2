using System.Runtime.InteropServices;
using Eris.MathE;

namespace Eris.Data;

public class ErisDataBuffer
{
    // public enum BufferMode
    // {
    //     None = 0,
    //     Read = 1,
    //     Write = 2,
    //     ReadWrite = 3,
    // }
    private readonly List<byte> Data = [];
    public int Head{get; private set;}
    public void SetHead(int head){Head = head;}
    // public BufferMode Mode = BufferMode.ReadWrite;
    // private void SetMode(BufferMode mode){Mode = mode;}
    private bool TryGetSpan(int size, out ReadOnlySpan<byte> bytes)
    {
        bytes = default;
        if(BytesRemaining() < size) return false;
        bytes = CollectionsMarshal.AsSpan(Data[Head..(Head+size)]);
        Head += size;
        return true;
    }
    private void Reserve(int size)
    {
        if(Data.Capacity < Head + size) Data.Capacity = Head + size;
    }
    private void WriteBytesUnchecked(byte[] bytes)
    {
        for (int idx = 0; idx < bytes.Length; idx++)
        {
            Data[idx + Head] = bytes[idx]; 
        }
        Head += bytes.Length;
    }
    // public bool CanRead()
    // {
    //     return (Mode & BufferMode.Read) == BufferMode.Read;
    // }
    // public bool CanWrite()
    // {
    //     return (Mode & BufferMode.Read) == BufferMode.Read;
    // }
    public void Reset()
    {
        Head = 0;
    }
    public void Clear()
    {
        Data.Clear();
        Reset();
    }
    public void Trim()
    {
        Data.Capacity = Head;
    }
    public nint BytesRemaining()
    {
        return Data.Count - Head;
    }
    public void WriteByte(byte value)
    {
        Reserve(1);
        Data[Head] = value;
        Head++;
    }
    public void WriteBytes(byte[] values)
    {
        Reserve(values.Length);
        WriteBytesUnchecked(values);
    }
    public bool TryPeekByte(out byte value)
    {
        value = default;
        if(BytesRemaining() < 1) return false;
        value = Data[Head];
        return true;
    }
    public bool TryReadByte(out byte value)
    {
        if(!TryPeekByte(out value)) return false;
        Head++;
        return true;
    }
    public void WriteI32(int value)
    {
        WriteBytes(BitConverter.GetBytes(value));
    }
    public void WriteI32s(int[] value)
    {
        Reserve(value.Length * 4);
        foreach (var item in value)
        {
            WriteBytesUnchecked(BitConverter.GetBytes(item));
        }
    }
    public bool TryReadI32(out int value)
    {
        value = default;
        if(!TryGetSpan(4, out var bytes)) return false;
        value = BitConverter.ToInt32(bytes);
        return true;
    }
    public void WriteI64(long value)
    {
        WriteBytes(BitConverter.GetBytes(value));
    }
    public void WriteI64s(long[] value)
    {
        Reserve(value.Length * 8);
        foreach (var item in value)
        {
            WriteBytesUnchecked(BitConverter.GetBytes(item));
        }
    }
    public bool TryReadI64(out long value)
    {
        value = default;
        if(!TryGetSpan(8, out var bytes)) return false;
        value = BitConverter.ToInt64(bytes);
        return true;
    }
    public void WriteF32(float value)
    {
        WriteBytes(BitConverter.GetBytes(value));
    }
    public void WriteF32s(float[] value)
    {
        Reserve(value.Length * 4);
        foreach (var item in value)
        {
            WriteBytesUnchecked(BitConverter.GetBytes(item));
        }
    }
    public bool TryReadF32(out float value)
    {
        value = default;
        if(!TryGetSpan(4, out var bytes)) return false;
        value = BitConverter.ToSingle(bytes);
        return true;
    }
    public void WriteF64(double value)
    {
        WriteBytes(BitConverter.GetBytes(value));
    }
    public void WriteF64s(double[] values)
    {
        Reserve(values.Length * 8);
        foreach (var value in values)
        {
            WriteBytesUnchecked(BitConverter.GetBytes(value));
        }
    }
    public bool TryReadF64(out double value)
    {
        value = default;
        if(!TryGetSpan(8, out var bytes)) return false;
        value = BitConverter.ToDouble(bytes);
        return true;
    }
    public bool TryReadF64s(int length, out double[] value)
    {
        value = [];
        if(BytesRemaining() < length * 8) return false;
        value = new double[length];
        for (int idx = 0; idx < length; idx++)
        {
            var bytes = CollectionsMarshal.AsSpan(Data[(Head+8*idx)..(Head+8*idx+8)]);
            value[idx] = BitConverter.ToDouble(bytes);
        }
        return true;
    }
    public bool TryReadTwoF64(out double a, out double b)
    {
        a = default;
        b = default;
        if(BytesRemaining() < 16) return false;
        var bytes = CollectionsMarshal.AsSpan(Data[Head..(Head+8)]);
        a = BitConverter.ToDouble(bytes);
        bytes = CollectionsMarshal.AsSpan(Data[(Head+8)..(Head+16)]);
        b = BitConverter.ToDouble(bytes);
        Head+=16;
        return true;
    }
    public void WriteVec2(ErisVec2 value)
    {
        Reserve(16);
        WriteBytesUnchecked(BitConverter.GetBytes(value.X));
        WriteBytesUnchecked(BitConverter.GetBytes(value.Y));
    }
    public void WriteVec2s(ErisVec2[] value)
    {
        Reserve(value.Length * 16);
        foreach (var item in value)
        {
            WriteBytesUnchecked(BitConverter.GetBytes(item.X));
            WriteBytesUnchecked(BitConverter.GetBytes(item.Y));
        }
    }
    public bool TryReadVec2(out ErisVec2 value)
    {
        value = default;
        if(!TryReadTwoF64(out double x, out double y)) return false;
        value = new(x,y);
        return true;
    }
    public bool TryReadVec2s(int length, out ErisVec2[] value)
    {
        value = [];
        if(BytesRemaining() < length * 16) return false;
        value = new ErisVec2[length];
        if(!TryReadF64s(length * 2, out var doubles)) return false;
        for (int idx = 0; idx < length; idx++)
        {
            value[idx] = new(doubles[idx*2], doubles[idx*2+1]);
        }
        return true;
    }
    public bool TryReadTwoVec2(out ErisVec2 a, out ErisVec2 b)
    {
        a = default;
        b = default;
        if(!TryReadF64s(4, out var value)) return false;
        a = new(value[0],value[1]);
        b = new(value[2],value[3]);
        return true;
    }
    public void WriteRect2(ErisRect2 value)
    {
        Reserve(32);
        WriteBytesUnchecked(BitConverter.GetBytes(value.Position.X));
        WriteBytesUnchecked(BitConverter.GetBytes(value.Position.Y));
        WriteBytesUnchecked(BitConverter.GetBytes(value.Size.X));
        WriteBytesUnchecked(BitConverter.GetBytes(value.Size.Y));
    }
    public void WriteRect2s(ErisRect2[] value)
    {
        Reserve(value.Length * 32);
        foreach (var item in value)
        {
            WriteBytesUnchecked(BitConverter.GetBytes(item.Position.X));
            WriteBytesUnchecked(BitConverter.GetBytes(item.Position.Y));
            WriteBytesUnchecked(BitConverter.GetBytes(item.Size.X));
            WriteBytesUnchecked(BitConverter.GetBytes(item.Size.Y));
        }
    }
    public bool TryReadRect2(out ErisRect2 value)
    {
        value = default;
        if(!TryReadTwoVec2(out var pos, out var size)) return false;
        value = new(pos, size);
        return true;
    }
    public bool TryReadRect2s(int length, out ErisRect2[] value)
    {
        value = [];
        if(BytesRemaining() < length * 32) return false;
        value = new ErisRect2[length];
        if(!TryReadF64s(length * 4, out var doubles)) return false;
        for (int idx = 0; idx < length; idx++)
        {
            value[idx] = new(doubles[idx*2], doubles[idx*2+1],  doubles[idx*2+2],  doubles[idx*2+3]);
        }
        return true;
    }
    public bool TryReadTwoRect2(out ErisRect2 a, out ErisRect2 b)
    {
        a = default;
        b = default;
        if(!TryReadF64s(8, out var value)) return false;
        a = new(value[0],value[1],value[2],value[3]);
        b = new(value[4],value[5],value[6],value[7]);
        return true;
    }
    // public static ErisDataBuffer NewBuffer(out Action<BufferMode> setMode)
    // {
    //     ErisDataBuffer buffer = new();
    //     setMode = buffer.SetMode;
    //     return buffer;
    // }
}