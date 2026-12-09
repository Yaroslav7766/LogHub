namespace LogHub;

public sealed class LogFormatter(IConfigService config)
{
    public string Render(Record record) => Format(record, config.GetValue("format")!);

    public static string Format(Record record, string format) => format switch
    {
        "plain" => $"{record.Date:yyyy-MM-dd HH:mm:ss} [{record.Severity}] {record.Message}",
        "csv" => $"{record.Date:O};{record.Severity};{record.Message}",
        "json" => "{\"date\":\"" + record.Date.ToString("O") + "\",\"level\":\"" +
            record.Severity.ToLowerInvariant() + "\",\"message\":\"" + record.Message.Replace("\"", "\\\"") + "\"}",
        _ => record.Message
    };
}

public interface ILogSink
{
    void Write(Record record, string text);
}

public readonly record struct Counts(int Written, int Skipped)
{
    public override string ToString() => $"Записано: {Written}, пропущено: {Skipped}";
}

public sealed class Processor(FileSource source, LogInput parser, SeverityFilter filter, LogFormatter formatter, ILogSink output)
{
    public Counts Run()
    {
        using var reader = source.Open();
        return Route(parser.Read(reader), filter.Includes, formatter.Render, output);
    }

    public static Counts Run(IEnumerable<Record?> input, string minimum, string format, ILogSink sink) =>
        Route(input, r => SeverityFilter.Accepts(r.Severity, minimum), r => LogFormatter.Format(r, format), sink);

    private static Counts Route(IEnumerable<Record?> input, Func<Record, bool> accepts, Func<Record, string> render, ILogSink sink)
    {
        int written = 0, skipped = 0;
        foreach (var record in input)
        {
            if (record is null || !accepts(record))
            {
                skipped++;
                continue;
            }
            sink.Write(record, render(record));
            written++;
        }
        return new Counts(written, skipped);
    }
}
