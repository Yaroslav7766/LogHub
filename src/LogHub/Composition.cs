using Microsoft.Extensions.DependencyInjection;

namespace LogHub;

public static class Composition
{
    public static ServiceCollection Register(IConfigService config, TextWriter output)
    {
        var services = new ServiceCollection();
        services.AddSingleton(config);
        services.AddSingleton<FileSource>();
        services.AddSingleton<LogInput>();
        services.AddSingleton<SeverityFilter>();
        services.AddSingleton<LogFormatter>();

        var sinkName = config.GetValue("sink") ?? throw new InvalidDataException("Не задан приёмник.");
        var sinkType = SinkRegistry.Find(sinkName);
        services.AddSingleton(new SinkContext(output,
            config.GetValue("connection") ?? (sinkName == "sqlite" ? "loghub.sqlite" : "local"),
            config.GetValue("filePath")));
        services.AddTransient(typeof(ILogSink), sinkType);
        services.AddTransient<Processor>();
        return services;
    }
}
