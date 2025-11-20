using System.Diagnostics.Metrics;

namespace LazyPoc;

public class ClassWithLazy
{
    private static readonly Lazy<string> LazyString = new (InitString);
    
    public static int Counter { get;private set; }
    public string GetString => LazyString.Value;
    public static string GetStringStatic => LazyString.Value;
    private static string InitString()
    {
        Counter++;
        return "Initialized";
    }
}