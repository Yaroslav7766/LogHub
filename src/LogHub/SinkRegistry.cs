using System.Reflection;

namespace LogHub;

[AttributeUsage(AttributeTargets.Class)]
public sealed class SinkAttribute(string name) : Attribute
{
    public string Name { get; } = name;
}

public sealed record SinkContext(TextWriter Output, string Connection, string? FilePath = null);

public sealed class SinkRegistry
{
    private static readonly Dictionary<string, Type> types = typeof(SinkRegistry).Assembly.GetTypes()
        .Where(t => !t.IsAbstract && typeof(ILogSink).IsAssignableFrom(t) && t.IsDefined(typeof(SinkAttribute)))
        .ToDictionary(t => t.GetCustomAttribute<SinkAttribute>()!.Name, StringComparer.Ordinal);

    public static Type Find(string name)
    {
        if (!types.TryGetValue(name, out var type))
            throw new NotSupportedException($"Приёмник '{name}' не поддерживается");
        return type;
    }
}
