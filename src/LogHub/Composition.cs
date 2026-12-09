using Microsoft.Extensions.DependencyInjection;

namespace LogHub;

public static class Composition
{
    public static ServiceCollection Register(IConfigService config, TextWriter output)
    {
        var services = new ServiceCollection();
        services.AddSingleton(config);
        services.AddSingleton<FileSource>();
        var importers = new Dictionary<string, Type>(StringComparer.Ordinal)
        {
            ["csv"] = typeof(CsvLogImporter),
            ["json"] = typeof(JsonLogImporter),
            ["memory"] = typeof(InMemoryLogImporter),
            ["legacy"] = typeof(LegacyLogImporter)
        };
        var input = config.GetValue("input") ?? "legacy";
        if (!importers.TryGetValue(input, out var importer))
            throw new InvalidDataException($"Неизвестный формат входа: {input}");
        services.AddTransient(typeof(ILogImporter), importer);
        services.AddSingleton<IEnumerable<Record?>>([
            new Record(new DateTime(2026, 12, 9, 10, 0, 0), "Info", "Сервис запущен"),
            null
        ]);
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
