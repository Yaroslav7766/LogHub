namespace LogHub;

public static class LogFormatter
{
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

public static class Processor
{
    public static Counts Run(IEnumerable<Record?> input, string minimum, string format, ILogSink sink)
    {
        int written = 0, skipped = 0;
        foreach (var record in input)
        {
            if (record is null || !SeverityFilter.Accepts(record.Severity, minimum))
            {
                skipped++;
                continue;
            }
            sink.Write(record, LogFormatter.Format(record, format));
            written++;
        }
        return new Counts(written, skipped);
    }
}
