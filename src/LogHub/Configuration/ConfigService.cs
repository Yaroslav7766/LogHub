using System.Collections.Concurrent;

namespace LogHub;

public class ConfigService : IConfigService
{
    private readonly ConcurrentDictionary<string, string> values = new(StringComparer.Ordinal);

    public string? GetValue(string key) => values.GetValueOrDefault(key);
    public void SetValue(string key, string value) => values[key] = value;
}
