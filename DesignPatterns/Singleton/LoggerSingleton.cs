namespace DesignPatterns.Singleton;

public class LoggerSingleton
{
    private static LoggerSingleton? _instance;

    public static LoggerSingleton Instance
    {
        get
        {
            _instance ??= new LoggerSingleton();
            return _instance;
        }
    }

    public TextWriter Logger => Console.Out;
}
