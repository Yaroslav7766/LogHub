using System.Reflection;

namespace LogHub;

[AttributeUsage(AttributeTargets.Class)]
public sealed class SinkAttribute(string name) : Attribute
{
    public string Name { get; } = name;
}

public sealed record SinkContext(TextWriter Output, string Connection);

public sealed class SinkRegistry
{
    private readonly Dictionary<string, Type> types = typeof(SinkRegistry).Assembly.GetTypes()
        .Where(t => !t.IsAbstract && typeof(ILogSink).IsAssignableFrom(t) && t.IsDefined(typeof(SinkAttribute)))
        .ToDictionary(t => t.GetCustomAttribute<SinkAttribute>()!.Name, StringComparer.Ordinal);

    public ILogSink Open(string name, SinkContext context)
    {
        if (!types.TryGetValue(name, out var type))
            throw new NotSupportedException($"Приёмник '{name}' не поддерживается");
        return (ILogSink)Activator.CreateInstance(type, context)!;
    }
}
