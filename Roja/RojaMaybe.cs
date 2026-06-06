namespace Roja;

public abstract class RojaMaybe<T>
{
    private RojaMaybe()
    {
    }
 
    public sealed class Some(T value) : RojaMaybe<T>
    {
        public T Value { get; } = value;
    }
 
    public sealed class None : RojaMaybe<T>
    {
    }
}
