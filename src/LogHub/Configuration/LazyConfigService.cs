namespace LogHub;

public sealed class LazyConfigService : ConfigService
{
    private static readonly Lazy<LazyConfigService> Holder = new(
        () => new LazyConfigService(), LazyThreadSafetyMode.ExecutionAndPublication);

    private LazyConfigService() { }
    public static LazyConfigService Instance() => Holder.Value;
}
