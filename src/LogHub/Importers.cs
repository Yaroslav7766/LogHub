using System.Text.Json;

namespace LogHub;

public interface ILogImporter
{
    IEnumerable<Record?> Import();
}

public abstract class LogImporterBase<TSource, TRaw> : ILogImporter where TSource : IDisposable
{
    public IEnumerable<Record?> Import()
    {
        using var source = Open();
        foreach (var raw in Read(source))
        {
            var record = Parse(raw);
            yield return Validate(record) ? record : null;
        }
    }

    protected abstract TSource Open();
    protected abstract IEnumerable<TRaw> Read(TSource source);
    protected abstract Record? Parse(TRaw raw);
    protected virtual bool Validate(Record? record) => record is not null;
}

public sealed class CsvLogImporter(FileSource source, IConfigService config) : LogImporterBase<TextReader, string[]?>
{
    protected override TextReader Open() => source.Open();
    protected override IEnumerable<string[]?> Read(TextReader input) => LogInput.CsvFields(input, config.GetValue("delimiter")!);
    protected override Record? Parse(string[]? raw) => raw is null ? null : LogInput.Parse(raw);
}

public sealed class JsonLogImporter(FileSource source) : LogImporterBase<TextReader, JsonElement>
{
    protected override TextReader Open() => source.Open();

    protected override IEnumerable<JsonElement> Read(TextReader input)
    {
        using var document = JsonDocument.Parse(input.ReadToEnd());
        if (document.RootElement.ValueKind != JsonValueKind.Array)
            throw new InvalidDataException("Ожидается массив записей JSON.");
        foreach (var item in document.RootElement.EnumerateArray())
            yield return item;
    }

    protected override Record? Parse(JsonElement raw)
    {
        if (raw.ValueKind != JsonValueKind.Object)
            return null;
        return LogInput.Parse([Field(raw, "date"), Field(raw, "severity"), Field(raw, "message")]);
    }

    private static string Field(JsonElement raw, string key) =>
        raw.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString()! : "";

    protected override bool Validate(Record? record) => record is { Message.Length: > 0,
        Severity: "Debug" or "Info" or "Warning" or "Error" or "Critical" };
}

public sealed class InMemoryLogImporter(IEnumerable<Record?> records)
    : LogImporterBase<IEnumerator<Record?>, Record?>
{
    protected override IEnumerator<Record?> Open() => records.GetEnumerator();
    protected override IEnumerable<Record?> Read(IEnumerator<Record?> source)
    {
        while (source.MoveNext())
            yield return source.Current;
    }

    protected override Record? Parse(Record? raw) => raw;
}

internal sealed class LegacyLogImporter(FileSource source) : LogImporterBase<TextReader, string>
{
    protected override TextReader Open() => source.Open();
    protected override IEnumerable<string> Read(TextReader input)
    {
        while (input.ReadLine() is { } line)
            yield return line;
    }

    protected override Record? Parse(string raw) => LogInput.Parse(raw.Split('|', 3));
}
