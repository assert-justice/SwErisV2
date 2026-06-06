namespace Eris.Logging;

public class ErisLogger: IErisLogger
{
    public string Separator{get; set;} = " ";
    public string EndLine{get; set;} = "\n";
    private static void Write(object? arg, int indent = 0)
    {
        for (int idx = 0; idx < indent; idx++)
        {
            Console.Write('\t');
        }
        if(arg is null) Console.Write("null");
        // Todo: pretty printing
        // if(arg is IDictionary dict)
        // else if(arg is IEnumerable)
        else Console.Write(arg.ToString());
    }
    public void Log(params object?[] args)
    {
        if(args.Length == 0) return;
        Write(args[0]);
        for (int idx = 1; idx < args.Length; idx++)
        {
            Console.Write(Separator);
            Write(args[idx]);
        }
        Console.Write(EndLine);
    }
    public void LogWarning(params object?[] args)
    {
        Console.Write("WARNING:");
        foreach (var arg in args)
        {
            Console.Write(Separator);
            Write(arg);
        }
        Console.Write(EndLine);
    }
    public void LogError(params object?[] args)
    {
        Console.Write("ERROR:");
        foreach (var arg in args)
        {
            Console.Write(Separator);
            Write(arg);
        }
        Console.Write(EndLine);
    }
}