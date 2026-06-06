namespace Eris.Logging;

public interface IErisLogger
{
    public void Log(params object?[] args);
    public void LogWarning(params object?[] args);
    public void LogError(params object?[] args);
}