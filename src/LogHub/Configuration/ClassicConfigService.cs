namespace LogHub;

public sealed class ClassicConfigService : ConfigService
{
    private static readonly object Gate = new();
    private static ClassicConfigService? instance;
    private ClassicConfigService() { }

    public static ClassicConfigService Instance()
    {
        lock (Gate)
        {
            return instance ??= new ClassicConfigService();
        }
    }
}
